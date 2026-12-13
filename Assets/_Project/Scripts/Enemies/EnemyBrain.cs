using System;
using EyesOfTheState.Enemies.States;
using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// The guard's state machine. Owns the state objects, ticks the current one every frame and is the only place
    /// that switches states (<see cref="ChangeState"/>). Only Patrol exists for now; Chase/Search/Return come in
    /// Task 11, Investigate in Task 12.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EnemyMotor))]
    public sealed class EnemyBrain : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private EnemyConfig _config;

        [Tooltip("Scene object whose children are the waypoints. Assign on the guard in the scene, not in the prefab.")]
        [SerializeField] private PatrolRoute _patrolRoute;

        [Header("Debug")]
        [Tooltip("Log state changes and patrol decisions to the Console.")]
        [SerializeField] private bool _debugLog;

        private PatrolState _patrolState;

        public event Action<IEnemyState> StateChanged;

        public EnemyMotor Motor { get; private set; }
        public EnemyConfig Config => _config;
        public PatrolRoute PatrolRoute => _patrolRoute;
        public IEnemyState CurrentState { get; private set; }
        public bool DebugLog => _debugLog;

        private void Awake()
        {
            Motor = GetComponent<EnemyMotor>();

            if (_config == null || _patrolRoute == null)
            {
                Debug.LogError($"{nameof(EnemyBrain)} on '{name}': Config or Patrol Route not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _patrolState = new PatrolState(this);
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

            ChangeState(_patrolState);
        }

        private void Update()
        {
            CurrentState?.Tick(Time.deltaTime);
        }

        private void OnDisable()
        {
            if (Motor != null) Motor.Stop();
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: EnemyConfig not assigned on EnemyBrain.", this);
        }

        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying || CurrentState != _patrolState || _patrolState == null) return;

            // Line to the waypoint the guard is heading for.
            Gizmos.color = Color.yellow;
            Gizmos.DrawLine(transform.position, _patrolState.TargetPoint);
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
    }
}
