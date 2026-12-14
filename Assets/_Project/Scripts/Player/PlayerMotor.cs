using System;
using EyesOfTheState.Input;
using UnityEngine;

namespace EyesOfTheState.Player
{
    /// <summary>
    /// Moves Karl: walk/run with acceleration and deceleration, jumping (buffer, coyote time, variable height),
    /// heavier gravity while falling and a capped fall speed. All numbers come from <see cref="PlayerMovementConfig"/>.
    /// Visuals live in PlayerAnimator (Task 6).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D), typeof(GroundSensor), typeof(PlayerController))]
    public sealed class PlayerMotor : MonoBehaviour
    {
        private const float StoppedThreshold = 0.01f;

        // Upward speed above which Karl never counts as grounded. Stops the ground sensor from "landing" him on a
        // one-way platform he is jumping up through, which would otherwise allow a second jump.
        private const float RisingThreshold = 0.01f;

        [Header("References")]
        [SerializeField] private PlayerMovementConfig _config;
        [SerializeField] private PlayerInputReader _input;

        [Header("Debug")]
        [Tooltip("Log jumps, landings and (while there is input) horizontal velocity. Turn off before committing.")]
        [SerializeField] private bool _debugLog;

        [Tooltip("Show a text label above Karl in the Scene view with grounded / coyote / buffer / velocity.")]
        [SerializeField] private bool _showDebugLabel = true;

        private Rigidbody2D _rigidbody;
        private GroundSensor _groundSensor;
        private PlayerController _controller;

        private float _moveInput;
        private bool _runHeld;

        private bool _jumpHeld;
        private float _jumpBufferTimer;
        private float _coyoteTimer;
        private bool _isJumping;
        private bool _jumpWasCut;

        private bool _wasGrounded = true;
        private float _lastAirborneVelocityY;

        // Velocity of the moving platform Karl stands on (zero on static ground or in the air).
        private Vector2 _groundVelocity;

        /// <summary>Raised on the physics step Karl leaves the ground by jumping.</summary>
        public event Action Jumped;

        /// <summary>Raised when Karl touches ground after being airborne, with the downward impact speed (≥ 0).</summary>
        public event Action<float> Landed;

        /// <summary>Raised together with <see cref="Landed"/> when the impact speed reaches the hard-landing threshold.
        /// Hard landings will emit noise in Task 12.</summary>
        public event Action HardLanded;

        public Vector2 Velocity => _rigidbody.linearVelocity;

        /// <summary>Velocity relative to the ground Karl stands on: zero while he stands still on a moving platform.
        /// Use this for animation and footstep noise.</summary>
        public Vector2 LocalVelocity => _rigidbody.linearVelocity - _groundVelocity;

        /// <summary>Standing on ground (sensor hit and not moving upward).</summary>
        public bool IsGrounded { get; private set; } = true;

        /// <summary>Scales top speed. Pushing, fatigue and slippery surfaces will set this later.</summary>
        public float SpeedMultiplier { get; set; } = 1f;

        /// <summary>True while Run is held and Karl is actually moving. Used for noise later.</summary>
        public bool IsRunning => _runHeld && Mathf.Abs(LocalVelocity.x) > StoppedThreshold;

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

        private void OnEnable()
        {
            if (_input == null) return;
            _input.JumpPressed += OnJumpPressed;
            _input.JumpReleased += OnJumpReleased;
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
            _runHeld = _input.RunHeld && _controller.CanRun;

            if (_moveInput != 0f && _controller.CanTurn) FacingDirection = _moveInput > 0f ? 1 : -1;
        }

        private void FixedUpdate()
        {
            UpdateGrounded();
            UpdateJump();
            FollowGroundDown();
            UpdateGravity();
            UpdateHorizontal();
        }

        private void OnDisable()
        {
            if (_input == null) return;
            _input.JumpPressed -= OnJumpPressed;
            _input.JumpReleased -= OnJumpReleased;
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: PlayerMovementConfig not assigned.", this);
            if (_input == null) _input = GetComponent<PlayerInputReader>();
        }

        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            if (!_showDebugLabel || !Application.isPlaying || _rigidbody == null) return;

            string label = $"grounded {IsGrounded}\n" +
                           $"coyote {_coyoteTimer:F2}  buffer {_jumpBufferTimer:F2}\n" +
                           $"vel {_rigidbody.linearVelocity.x:F1}, {_rigidbody.linearVelocity.y:F1}";
            UnityEditor.Handles.Label(transform.position + Vector3.up * 2.4f, label);
#endif
        }

        /// <summary>Turns Karl to face a world X position, e.g. the box he just grabbed.</summary>
        public void FaceTowards(float worldX)
        {
            float deltaX = worldX - transform.position.x;
            if (Mathf.Abs(deltaX) > StoppedThreshold) FacingDirection = deltaX > 0f ? 1 : -1;
        }

        /// <summary>
        /// Moves Karl instantly (respawn) and clears the jump and landing state, so the fall that ended in a pit
        /// doesn't count as a hard landing at the checkpoint.
        /// </summary>
        public void Teleport(Vector2 position)
        {
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.position = position;
            transform.position = new Vector3(position.x, position.y, transform.position.z);

            _groundVelocity = Vector2.zero;
            _lastAirborneVelocityY = 0f;
            _jumpBufferTimer = 0f;
            _coyoteTimer = 0f;
            _isJumping = false;
            _jumpWasCut = false;
        }

        private void OnJumpPressed()
        {
            _jumpHeld = true;
            _jumpBufferTimer = _config.JumpBufferTime;
        }

        private void OnJumpReleased()
        {
            _jumpHeld = false;
        }

        private void UpdateGrounded()
        {
            float velocityY = _rigidbody.linearVelocityY;
            Vector2 groundVelocity = _groundSensor.IsGrounded ? _groundSensor.GroundVelocity : Vector2.zero;

            // Compare against the ground's own vertical speed, so Karl still counts as grounded on a rising lift.
            IsGrounded = _groundSensor.IsGrounded && velocityY - groundVelocity.y <= RisingThreshold;
            _groundVelocity = IsGrounded ? groundVelocity : Vector2.zero;

            if (IsGrounded)
            {
                _coyoteTimer = _config.CoyoteTime;
                _isJumping = false;

                if (!_wasGrounded) Land();
            }
            else
            {
                _coyoteTimer = Mathf.Max(0f, _coyoteTimer - Time.fixedDeltaTime);
                // The collision zeroes velocity on the landing step, so remember the last airborne speed for impact.
                _lastAirborneVelocityY = velocityY;
            }

            _wasGrounded = IsGrounded;
        }

        private void Land()
        {
            float impactSpeed = Mathf.Max(0f, -_lastAirborneVelocityY);
            bool isHard = impactSpeed >= _config.HardLandingSpeed;

            if (_debugLog) Debug.Log($"[PlayerMotor] Landed at {impactSpeed:F1} u/s{(isHard ? " (HARD)" : "")}", this);

            Landed?.Invoke(impactSpeed);
            if (isHard) HardLanded?.Invoke();
        }

        private void UpdateJump()
        {
            if (!_controller.CanJump)
            {
                _jumpBufferTimer = 0f;
                return;
            }

            if (_jumpBufferTimer > 0f && _coyoteTimer > 0f)
            {
                // Jumping off a rising lift keeps its upward speed; a falling one doesn't drag the jump down.
                _rigidbody.linearVelocityY = GetJumpSpeed() + Mathf.Max(0f, _groundVelocity.y);
                _groundVelocity = Vector2.zero;
                _jumpBufferTimer = 0f;
                _coyoteTimer = 0f; // no second jump until grounded again
                _isJumping = true;
                _jumpWasCut = false;
                IsGrounded = false;
                _wasGrounded = false;

                if (_debugLog) Debug.Log($"[PlayerMotor] Jumped at {_rigidbody.linearVelocityY:F1} u/s", this);
                Jumped?.Invoke();
            }
            else
            {
                _jumpBufferTimer = Mathf.Max(0f, _jumpBufferTimer - Time.fixedDeltaTime);
            }

            // Variable jump height: letting go of Jump while still rising cuts the upward speed once.
            // Checked every step, so a quick tap that was released before the buffered jump fired is cut too.
            if (_isJumping && !_jumpWasCut && !_jumpHeld && _rigidbody.linearVelocityY > 0f)
            {
                _rigidbody.linearVelocityY *= _config.JumpCutMultiplier;
                _jumpWasCut = true;
            }
        }

        /// <summary>On a descending platform, sink with it instead of briefly falling (which would flicker grounded
        /// and trigger landings every few steps). Rising platforms push Karl up through the collision anyway.</summary>
        private void FollowGroundDown()
        {
            if (!IsGrounded || _groundVelocity.y >= 0f) return;

            if (_rigidbody.linearVelocityY > _groundVelocity.y) _rigidbody.linearVelocityY = _groundVelocity.y;
        }

        private void UpdateGravity()
        {
            bool falling = !IsGrounded && _rigidbody.linearVelocityY < 0f;
            _rigidbody.gravityScale = falling
                ? _config.GravityScale * _config.FallGravityMultiplier
                : _config.GravityScale;

            if (_rigidbody.linearVelocityY < -_config.MaxFallSpeed)
                _rigidbody.linearVelocityY = -_config.MaxFallSpeed;
        }

        private void UpdateHorizontal()
        {
            float baseSpeed = _controller.IsCrouching ? _config.CrouchSpeed
                : _runHeld ? _config.RunSpeed
                : _config.WalkSpeed;
            float topSpeed = baseSpeed * SpeedMultiplier;
            float targetX = _moveInput * topSpeed;

            // Work relative to the ground so a moving platform carries Karl and walking on it feels normal.
            float groundX = _groundVelocity.x;
            float currentX = _rigidbody.linearVelocityX - groundX;

            float rate = GetRate(currentX, targetX, IsGrounded);
            _rigidbody.linearVelocityX = groundX + Mathf.MoveTowards(currentX, targetX, rate * Time.fixedDeltaTime);

            if (_debugLog && _moveInput != 0f)
            {
                Debug.Log($"[PlayerMotor] input {_moveInput:F2}  target {targetX:F2}  velX before {currentX:F2}  " +
                          $"after {_rigidbody.linearVelocityX:F2}  grounded {IsGrounded}", this);
            }
        }

        /// <summary>Take-off speed that reaches <see cref="PlayerMovementConfig.JumpHeight"/> under rising gravity:
        /// v = sqrt(2 · g · h).</summary>
        private float GetJumpSpeed()
        {
            float gravity = Mathf.Abs(Physics2D.gravity.y) * _config.GravityScale;
            return Mathf.Sqrt(2f * gravity * _config.JumpHeight);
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
