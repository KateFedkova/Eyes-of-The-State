using EyesOfTheState.Core;
using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Travels from its start position through the waypoints while activated, waiting at each one, and stops where
    /// it is when deactivated. Kinematic Rigidbody2D moved by velocity; Karl rides it through
    /// <c>GroundSensor.GroundVelocity</c>. On respawn it returns to where it was (and which leg it was on) at the last
    /// checkpoint; whether it is running is restored by its source.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-100)] // move before Karl's GroundSensor/PlayerMotor read velocities
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class MovingPlatform : Activatable, IResettable
    {
        [Header("References")]
        [SerializeField] private MechanismConfig _config;

        [Header("Path")]
        [Tooltip("Points to visit after the start position. Can be children: positions are read once at start.")]
        [SerializeField] private Transform[] _waypoints;

        [Tooltip("On: start → A → B → start → A ... Off: start → A → B → A → start (back and forth).")]
        [SerializeField] private bool _loop;

        [Tooltip("Move from the start even if no source activates it.")]
        [SerializeField] private bool _activeOnStart;

        private Rigidbody2D _rigidbody;
        private Vector2[] _points;
        private int _targetIndex = 1;
        private int _direction = 1;
        private float _waitTimer;

        private Vector2 _savedPosition;
        private int _savedTargetIndex;
        private int _savedDirection;
        private float _savedWaitTimer;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();

            if (_config == null || _waypoints == null || _waypoints.Length == 0)
            {
                Debug.LogError($"{nameof(MovingPlatform)} on '{name}': Config or Waypoints not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            // Index 0 is where the platform was placed; children move with the platform, so cache positions now.
            _points = new Vector2[_waypoints.Length + 1];
            _points[0] = _rigidbody.position;
            for (int i = 0; i < _waypoints.Length; i++)
            {
                _points[i + 1] = _waypoints[i] != null ? (Vector2)_waypoints[i].position : _points[0];
            }

            if (_activeOnStart) SetActivated(true);
        }

        private void OnEnable()
        {
            ResettableRegistry.Register(this);
        }

        private void Start()
        {
            SaveState(); // first snapshot for a respawn before any checkpoint
        }

        private void OnDisable()
        {
            ResettableRegistry.Unregister(this);
        }

        private void FixedUpdate()
        {
            if (!IsActivated)
            {
                _rigidbody.linearVelocity = Vector2.zero;
                return;
            }

            if (_waitTimer > 0f)
            {
                _waitTimer -= Time.fixedDeltaTime;
                _rigidbody.linearVelocity = Vector2.zero;
                return;
            }

            bool arrived = KinematicMotion.StepTowards(_rigidbody, _points[_targetIndex], _config.PlatformSpeed,
                Time.fixedDeltaTime);
            if (!arrived) return;

            _waitTimer = _config.PlatformWaitTime;
            AdvanceTarget();
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: MechanismConfig not assigned.", this);
        }

        private void OnDrawGizmos()
        {
            if (_waypoints == null) return;

            Gizmos.color = Color.cyan;
            Vector3 previous = Application.isPlaying && _points != null ? (Vector3)_points[0] : transform.position;

            foreach (Transform waypoint in _waypoints)
            {
                if (waypoint == null) continue;
                Gizmos.DrawLine(previous, waypoint.position);
                Gizmos.DrawWireSphere(waypoint.position, 0.15f);
                previous = waypoint.position;
            }
        }

        public void SaveState()
        {
            _savedPosition = _rigidbody.position;
            _savedTargetIndex = _targetIndex;
            _savedDirection = _direction;
            _savedWaitTimer = _waitTimer;
        }

        public void ResetState()
        {
            KinematicMotion.Snap(_rigidbody, _savedPosition);
            _targetIndex = _savedTargetIndex;
            _direction = _savedDirection;
            _waitTimer = _savedWaitTimer;
        }

        protected override void OnActivatedChanged(bool on, bool instant)
        {
            // Stopping keeps the current target, so it resumes the same leg when switched on again.
            if (!on && _rigidbody != null) _rigidbody.linearVelocity = Vector2.zero;
        }

        private void AdvanceTarget()
        {
            int last = _points.Length - 1;

            if (_loop)
            {
                _targetIndex = (_targetIndex + 1) % _points.Length;
                return;
            }

            if (_targetIndex + _direction > last || _targetIndex + _direction < 0) _direction = -_direction;
            _targetIndex += _direction;
        }
    }
}
