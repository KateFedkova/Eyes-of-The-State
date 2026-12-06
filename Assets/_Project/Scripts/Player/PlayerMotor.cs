using EyesOfTheState.Input;
using UnityEngine;

namespace EyesOfTheState.Player
{
    /// <summary>
    /// Moves Karl horizontally: walk/run speed with acceleration and deceleration from
    /// <see cref="PlayerMovementConfig"/>. Only the x velocity is written, so gravity is untouched.
    /// Jumping is added in Task 5. Visuals live in PlayerAnimator (Task 6).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D), typeof(GroundSensor), typeof(PlayerController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        private const float StoppedThreshold = 0.01f;

        [Header("References")]
        [SerializeField] private PlayerMovementConfig _config;
        [SerializeField] private PlayerInputReader _input;

        [Header("Debug")]
        [Tooltip("Log input, target speed and velocity every physics step while there is input. Turn off before committing.")]
        [SerializeField] private bool _debugLog;

        private Rigidbody2D _rigidbody;
        private GroundSensor _groundSensor;
        private PlayerController _controller;

        private float _moveInput;
        private bool _runHeld;

        public Vector2 Velocity => _rigidbody.linearVelocity;

        /// <summary>Scales top speed. Pushing, fatigue and slippery surfaces will set this later.</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        /// <summary>True while Run is held and Karl is actually moving. Used for noise later.</summary>
        public bool IsRunning => _runHeld && Mathf.Abs(_rigidbody.linearVelocityX) > StoppedThreshold;

        /// <summary>1 = facing right, -1 = facing left. Keeps the last direction when there is no input.</summary>
        public int FacingDirection { get; private set; } = 1;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();
            _groundSensor = GetComponent<GroundSensor>();
            _controller = GetComponent<PlayerController>();

            if (_config == null || _input == null)
            {
                Debug.LogError($"{nameof(PlayerMotor)} on '{name}': Config or Input not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            if (!_controller.CanMove)
            {
                _moveInput = 0f;
                _runHeld = false;
                return;
            }

            float x = _input.Move.x;
            _moveInput = Mathf.Abs(x) < _config.InputDeadZone ? 0f : Mathf.Clamp(x, -1f, 1f);
            _runHeld = _input.RunHeld;

            if (_moveInput != 0f) FacingDirection = _moveInput > 0f ? 1 : -1;
        }

        private void FixedUpdate()
        {
            float topSpeed = (_runHeld ? _config.RunSpeed : _config.WalkSpeed) * SpeedMultiplier;
            float targetX = _moveInput * topSpeed;
            float currentX = _rigidbody.linearVelocityX;

            float rate = GetRate(currentX, targetX, _groundSensor.IsGrounded);
            _rigidbody.linearVelocityX = Mathf.MoveTowards(currentX, targetX, rate * Time.fixedDeltaTime);

            if (_debugLog && _moveInput != 0f)
            {
                Debug.Log($"[PlayerMotor] input {_moveInput:F2}  target {targetX:F2}  velX before {currentX:F2}  " +
                          $"after {_rigidbody.linearVelocityX:F2}  grounded {_groundSensor.IsGrounded}  " +
                          $"mode {_controller.CurrentMode}  bodyType {_rigidbody.bodyType}  " +
                          $"constraints {_rigidbody.constraints}  simulated {_rigidbody.simulated}", this);
            }
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: PlayerMovementConfig not assigned.", this);
            if (_input == null) _input = GetComponent<PlayerInputReader>();
        }

        private float GetRate(float currentX, float targetX, bool grounded)
        {
            // Speeding up in the same direction uses acceleration; stopping or turning around uses deceleration,
            // so releasing the key or reversing feels crisp instead of slidey.
            bool speedingUp = Mathf.Abs(targetX) > StoppedThreshold
                              && (Mathf.Abs(currentX) < StoppedThreshold || Mathf.Sign(targetX) == Mathf.Sign(currentX))
                              && Mathf.Abs(targetX) >= Mathf.Abs(currentX);

            if (grounded) return speedingUp ? _config.GroundAcceleration : _config.GroundDeceleration;
            return speedingUp ? _config.AirAcceleration : _config.AirDeceleration;
        }
    }
}
