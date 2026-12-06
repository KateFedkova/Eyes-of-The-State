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

        [Header("Input")]
        [Tooltip("Stick values smaller than this count as no input, so a resting gamepad stick doesn't creep.")]
        [SerializeField, Range(0f, 0.9f)] private float _inputDeadZone = 0.2f;

        public float WalkSpeed => _walkSpeed;
        public float RunSpeed => _runSpeed;
        public float GroundAcceleration => _groundAcceleration;
        public float GroundDeceleration => _groundDeceleration;
        public float AirAcceleration => _airAcceleration;
        public float AirDeceleration => _airDeceleration;
        public float InputDeadZone => _inputDeadZone;

        private void OnValidate()
        {
            if (_runSpeed < _walkSpeed) _runSpeed = _walkSpeed;
        }
    }
}
