using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// A solid door that slides by <see cref="_openOffset"/> when activated and back when deactivated.
    /// Kinematic Rigidbody2D moved by velocity, so it pushes boxes and Karl instead of teleporting through them.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-100)] // move before Karl's GroundSensor/PlayerMotor read velocities
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Door : Activatable
    {
        [Header("References")]
        [SerializeField] private MechanismConfig _config;

        [Header("Door")]
        [Tooltip("How far the door moves when opening, in world units (e.g. 0, 3 = slides up 3 units).")]
        [SerializeField] private Vector2 _openOffset = new(0f, 3f);

        private Rigidbody2D _rigidbody;
        private Vector2 _closedPosition;
        private bool _isMoving;

        public override bool IsBusy => _isMoving;

        private Vector2 TargetPosition => IsActivated ? _closedPosition + _openOffset : _closedPosition;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _closedPosition = _rigidbody.position;

            if (_config == null)
            {
                Debug.LogError($"{nameof(Door)} on '{name}': Config not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void FixedUpdate()
        {
            if (!_isMoving) return;

            bool arrived = KinematicMotion.StepTowards(_rigidbody, TargetPosition, _config.DoorSpeed,
                Time.fixedDeltaTime);
            if (arrived) _isMoving = false;
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: MechanismConfig not assigned.", this);
        }

        private void OnDrawGizmosSelected()
        {
            // Outline of where the door ends up when open.
            Collider2D body = GetComponent<Collider2D>();
            if (body == null) return;

            Vector2 closed = Application.isPlaying ? _closedPosition : (Vector2)transform.position;
            Vector3 shift = closed + _openOffset - (Vector2)transform.position;

            Gizmos.color = Color.cyan;
            Gizmos.DrawWireCube(body.bounds.center + shift, body.bounds.size);
        }

        protected override void OnActivatedChanged(bool on, bool instant)
        {
            if (_rigidbody == null) return;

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
