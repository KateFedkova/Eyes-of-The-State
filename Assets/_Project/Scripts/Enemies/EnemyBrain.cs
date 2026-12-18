using System;
using EyesOfTheState.Core;
using EyesOfTheState.Core.Events;
using EyesOfTheState.Enemies.States;
using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// The guard's state machine. Every frame: scan with the <see cref="VisionSensor"/>, feed the
    /// <see cref="SuspicionMeter"/>, then tick the current state. Owns the state objects and is the only place that
    /// switches states (<see cref="ChangeState"/>). States: Patrol, Investigate, Chase, Search, Return.
    /// Noises arrive through the <see cref="HearingSensor"/> and <see cref="HearNoise"/>.
    /// On respawn the guard always goes back to his start post, calm and patrolling (<see cref="IResettable"/>).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EnemyMotor), typeof(VisionSensor))]
    public sealed class EnemyBrain : MonoBehaviour, IResettable
    {
        [Header("References")]
        [SerializeField] private EnemyConfig _config;

        [Tooltip("Scene object whose children are the waypoints. Assign on the guard in the scene, not in the prefab.")]
        [SerializeField] private PatrolRoute _patrolRoute;

        [Header("Events (optional)")]
        [Tooltip("Raised when this guard's alert level changes (music, UI). Asset: ScriptableObjects/Events/AlertLevelChanged.")]
        [SerializeField] private AlertLevelEventChannel _alertLevelChanged;

        [Header("Debug")]
        [Tooltip("Log state changes, alert level changes and patrol decisions to the Console.")]
        [SerializeField] private bool _debugLog;

        private SuspicionMeter _suspicion;

        /// <summary>Local event for components on this guard (AlertIndicator). Cross-system listeners use the
        /// AlertLevelChanged event channel instead.</summary>
        public event Action<AlertLevel> AlertLevelChanged;

        public event Action<IEnemyState> StateChanged;

        public EnemyMotor Motor { get; private set; }
        public VisionSensor Vision { get; private set; }
        public EnemyConfig Config => _config;
        public PatrolRoute PatrolRoute => _patrolRoute;
        public IEnemyState CurrentState { get; private set; }
        public bool DebugLog => _debugLog;

        public PatrolState PatrolState { get; private set; }
        public InvestigateState InvestigateState { get; private set; }
        public ChaseState ChaseState { get; private set; }
        public SearchState SearchState { get; private set; }
        public ReturnState ReturnState { get; private set; }

        public AlertLevel AlertLevel => _suspicion != null ? _suspicion.Level : AlertLevel.Unaware;

        /// <summary>0..1, for debugging and UI.</summary>
        public float Suspicion => _suspicion != null ? _suspicion.Value : 0f;

        /// <summary>True when a state should switch to Chase: fully alerted and Karl is in sight right now.</summary>
        public bool ShouldChase => AlertLevel == AlertLevel.Alerted && Vision.CanSeePlayer;

        public bool IsChasing => CurrentState == ChaseState;

        /// <summary>True while standing and looking left and right at the end of a Search or Investigate (animation).</summary>
        public bool IsLookingAround =>
            (CurrentState == SearchState && SearchState.IsLookingAround) ||
            (CurrentState == InvestigateState && InvestigateState.IsLookingAround);

        private void Awake()
        {
            Motor = GetComponent<EnemyMotor>();
            Vision = GetComponent<VisionSensor>();

            if (_config == null || _patrolRoute == null)
            {
                Debug.LogError($"{nameof(EnemyBrain)} on '{name}': Config or Patrol Route not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _suspicion = new SuspicionMeter(_config);
            PatrolState = new PatrolState(this);
            InvestigateState = new InvestigateState(this);
            ChaseState = new ChaseState(this);
            SearchState = new SearchState(this);
            ReturnState = new ReturnState(this);
        }

        private void OnEnable()
        {
            if (_suspicion != null) _suspicion.LevelChanged += OnAlertLevelChanged;
            ResettableRegistry.Register(this);
        }

        private void Start()
        {
            // Start, not Awake: the PatrolRoute caches its waypoints in its own Awake.
            if (_patrolRoute.Count == 0)
            {
                Debug.LogError($"{nameof(EnemyBrain)} on '{name}': Patrol Route has no waypoints. Disabled.", this);
                enabled = false;
                return;
            }

            ChangeState(PatrolState);
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            Vision.Scan();
            _suspicion.Tick(deltaTime, Vision.CanSeePlayer, Vision.Closeness, Vision.Visibility);

            // Tell Karl he is being watched, and whether by an alerted guard (that stops him from hiding).
            if (Vision.SeenPlayer != null) Vision.SeenPlayer.ReportSeen(AlertLevel == AlertLevel.Alerted);
            CurrentState?.Tick(deltaTime);
        }

        private void OnDisable()
        {
            if (_suspicion != null) _suspicion.LevelChanged -= OnAlertLevelChanged;
            if (Motor != null) Motor.Stop();
            ResettableRegistry.Unregister(this);
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: EnemyConfig not assigned on EnemyBrain.", this);
        }

        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying || CurrentState == null) return;

            Vector3 position = transform.position;
            if (CurrentState == PatrolState)
            {
                Gizmos.color = Color.yellow;
                Gizmos.DrawLine(position, PatrolState.TargetPoint);
            }
            else if (CurrentState == InvestigateState)
            {
                Gizmos.color = new Color(1f, 0.85f, 0.1f);
                Gizmos.DrawLine(position, new Vector3(InvestigateState.TargetX, position.y, position.z));
            }
            else if (CurrentState == ChaseState)
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(position, Vision.LastSeenPosition);
            }
            else if (CurrentState == SearchState)
            {
                Gizmos.color = new Color(1f, 0.5f, 0f);
                Gizmos.DrawLine(position, new Vector3(SearchState.TargetX, position.y, position.z));
            }
            else if (CurrentState == ReturnState)
            {
                Gizmos.color = Color.cyan;
                Gizmos.DrawLine(position, new Vector3(ReturnState.TargetX, position.y, position.z));
            }
        }

        /// <summary>Exit the current state and enter <paramref name="next"/>. The only way to switch states.</summary>
        public void ChangeState(IEnemyState next)
        {
            if (next == null || next == CurrentState) return;

            CurrentState?.Exit();
            CurrentState = next;
            if (_debugLog) Debug.Log($"{name}: state → {next.GetType().Name}", this);
            CurrentState.Enter();
            StateChanged?.Invoke(CurrentState);
        }

        /// <summary>Guards don't remember anything at checkpoints: they always reset to their start.</summary>
        public void SaveState() { }

        public void ResetState()
        {
            if (!enabled || _suspicion == null) return;

            CurrentState?.Exit();
            CurrentState = null; // so ChangeState re-enters Patrol even if he was already patrolling
            Motor.ResetToStart();
            _suspicion.Reset();
            ChangeState(PatrolState);

            if (_debugLog) Debug.Log($"{name}: reset to start.", this);
        }

        /// <summary>
        /// A noise was heard at <paramref name="position"/>. Patrolling, returning or already investigating guards go
        /// to check it (a newer noise moves the target). Chasing or searching guards are busy and ignore it.
        /// Returns true if the guard reacted.
        /// </summary>
        public bool HearNoise(Vector2 position)
        {
            if (!enabled || CurrentState == null || CurrentState == ChaseState || CurrentState == SearchState) return false;

            InvestigateState.SetTarget(position);
            ChangeState(InvestigateState);
            return true;
        }

        private void OnAlertLevelChanged(AlertLevel level)
        {
            if (_debugLog) Debug.Log($"{name}: alert level → {level}", this);
            AlertLevelChanged?.Invoke(level);
            if (_alertLevelChanged != null) _alertLevelChanged.Raise(level);
        }
    }
}
