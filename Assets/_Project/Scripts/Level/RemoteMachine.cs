using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// A crane or lift that travels between where it was placed (deactivated) and <see cref="_endPoint"/>
    /// (activated). Usually driven by a <see cref="ControlPanel"/>. Kinematic Rigidbody2D moved by velocity, so
    /// Karl can ride it like a moving platform.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-100)] // move before Karl's GroundSensor/PlayerMotor read velocities
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class RemoteMachine : Activatable
    {
        [Header("References")]
        [SerializeField] private MechanismConfig _config;

        [Tooltip("Where the machine goes when activated. Can be a child: its position is read once at start.")]
        [SerializeField] private Transform _endPoint;

        private Rigidbody2D _rigidbody;
        private Vector2 _startPosition;
        private Vector2 _endPosition;
        private bool _isMoving;

        public override bool IsBusy => _isMoving;

        private Vector2 TargetPosition => IsActivated ? _endPosition : _startPosition;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();

            if (_config == null || _endPoint == null)
            {
                Debug.LogError($"{nameof(RemoteMachine)} on '{name}': Config or End Point not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _startPosition = _rigidbody.position;
            _endPosition = _endPoint.position;
        }

        private void FixedUpdate()
        {
            if (!_isMoving) return;

            bool arrived = KinematicMotion.StepTowards(_rigidbody, TargetPosition, _config.MachineSpeed,
                Time.fixedDeltaTime);
            if (arrived) _isMoving = false;
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: MechanismConfig not assigned.", this);
        }

        private void OnDrawGizmos()
        {
            if (_endPoint == null) return;

            Vector3 start = Application.isPlaying ? (Vector3)_startPosition : transform.position;
            Vector3 end = Application.isPlaying ? (Vector3)_endPosition : _endPoint.position;

            Gizmos.color = Color.magenta;
            Gizmos.DrawLine(start, end);
            Gizmos.DrawWireSphere(end, 0.2f);
        }

        protected override void OnActivatedChanged(bool on, bool instant)
        {
            if (_rigidbody == null || !enabled) return;

            if (instant)
            {
                KinematicMotion.Snap(_rigidbody, TargetPosition);
                _isMoving = false;
                return;
            }

            _isMoving = true;
        }
    }
}
