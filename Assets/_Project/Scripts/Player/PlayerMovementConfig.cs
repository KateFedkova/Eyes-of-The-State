using UnityEngine;

namespace EyesOfTheState.Player
{
    /// <summary>
    /// All tunable movement values for Karl. Edit the asset in Play Mode to tune feel live
    /// (changes made to a ScriptableObject in Play Mode are kept after stopping).
    /// </summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Player Movement Config", fileName = "KarlMovementConfig")]
    public sealed class PlayerMovementConfig : ScriptableObject
    {
        [Header("Speed")]
        [Tooltip("Top horizontal speed while walking, in units per second.")]
        [SerializeField, Min(0f)] private float _walkSpeed = 3.5f;

        [Tooltip("Top horizontal speed while Run is held, in units per second.")]
        [SerializeField, Min(0f)] private float _runSpeed = 6.5f;

        [Header("Crouch")]
        [Tooltip("Top horizontal speed while crouching (Left Ctrl held), in units per second. Guards walk at 1.8.")]
        [SerializeField, Min(0f)] private float _crouchSpeed = 1.6f;

        [Tooltip("Height of Karl's collider while crouching, in units (standing is 1.8). His head must drop below " +
                 "the top of cover for it to hide him: keep this below the height of a box (1).")]
        [SerializeField, Min(0.2f)] private float _crouchHeight = 0.9f;

        [Header("Ground")]
        [Tooltip("How fast Karl speeds up on the ground (units per second, per second). Higher = snappier start.")]
        [SerializeField, Min(0f)] private float _groundAcceleration = 50f;

        [Tooltip("How fast Karl slows down on the ground when there is no input or he turns around. " +
                 "Higher = less sliding.")]
        [SerializeField, Min(0f)] private float _groundDeceleration = 70f;

        [Header("Air")]
        [Tooltip("Speed-up while airborne (walking off a ledge now, jumping from Task 5). Lower = less air control.")]
        [SerializeField, Min(0f)] private float _airAcceleration = 30f;

        [Tooltip("Slow-down while airborne with no input. Low values keep momentum through a fall.")]
        [SerializeField, Min(0f)] private float _airDeceleration = 15f;

        [Header("Jump")]
        [Tooltip("Peak height of a full jump (Space held), in units. Karl is 1.8 units tall. " +
                 "The take-off speed is calculated from this and the rising gravity.")]
        [SerializeField, Min(0.1f)] private float _jumpHeight = 2.2f;

        [Tooltip("Seconds after walking off a ledge during which a jump is still allowed (coyote time).")]
        [SerializeField, Range(0f, 0.3f)] private float _coyoteTime = 0.1f;

        [Tooltip("Seconds a Jump press is remembered before landing, so pressing slightly too early still jumps.")]
        [SerializeField, Range(0f, 0.3f)] private float _jumpBufferTime = 0.12f;

        [Tooltip("When Space is released while rising, upward speed is multiplied by this. " +
                 "Lower = shorter tap jumps. 1 = no variable jump height.")]
        [SerializeField, Range(0f, 1f)] private float _jumpCutMultiplier = 0.45f;

        [Header("Gravity")]
        [Tooltip("Rigidbody2D gravity scale while rising or standing. Overrides the value on the Rigidbody2D.")]
        [SerializeField, Min(0.1f)] private float _gravityScale = 3f;

        [Tooltip("Gravity is multiplied by this while falling, so jumps feel weighty instead of floaty.")]
        [SerializeField, Min(1f)] private float _fallGravityMultiplier = 1.7f;

        [Tooltip("Fastest Karl can fall, in units per second.")]
        [SerializeField, Min(1f)] private float _maxFallSpeed = 20f;

        [Header("Landing")]
        [Tooltip("Landing faster than this (units per second, downward) counts as a hard landing (makes noise later). " +
                 "A full jump on flat ground lands at about 15; falls from about 3 units or higher are hard.")]
        [SerializeField, Min(0f)] private float _hardLandingSpeed = 17f;

        [Header("Input")]
        [Tooltip("Stick values smaller than this count as no input, so a resting gamepad stick doesn't creep.")]
        [SerializeField, Range(0f, 0.9f)] private float _inputDeadZone = 0.2f;

        public float WalkSpeed => _walkSpeed;
        public float RunSpeed => _runSpeed;
        public float CrouchSpeed => _crouchSpeed;
        public float CrouchHeight => _crouchHeight;
        public float GroundAcceleration => _groundAcceleration;
        public float GroundDeceleration => _groundDeceleration;
        public float AirAcceleration => _airAcceleration;
        public float AirDeceleration => _airDeceleration;
        public float JumpHeight => _jumpHeight;
        public float CoyoteTime => _coyoteTime;
        public float JumpBufferTime => _jumpBufferTime;
        public float JumpCutMultiplier => _jumpCutMultiplier;
        public float GravityScale => _gravityScale;
        public float FallGravityMultiplier => _fallGravityMultiplier;
        public float MaxFallSpeed => _maxFallSpeed;
        public float HardLandingSpeed => _hardLandingSpeed;
        public float InputDeadZone => _inputDeadZone;

        private void OnValidate()
        {
            if (_runSpeed < _walkSpeed) _runSpeed = _walkSpeed;
        }
    }
}
