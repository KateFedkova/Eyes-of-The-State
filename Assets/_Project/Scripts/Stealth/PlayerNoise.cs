using EyesOfTheState.Player;
using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// Karl's noises: a footstep every few tenths of a second while he runs on the ground, and a thud on a hard
    /// landing. Walking and crouching are silent. Guards within the radius go to investigate.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerMotor))]
    public sealed class PlayerNoise : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private StealthConfig _config;

        [Header("Debug")]
        [Tooltip("Flash each noise's circle in the Scene view (and the Game view with Gizmos on).")]
        [SerializeField] private bool _drawNoise;

        [Tooltip("Log every noise Karl makes and how many guards it reached.")]
        [SerializeField] private bool _debugLog;

        private PlayerMotor _motor;
        private float _footstepTimer;

        private void Awake()
        {
            _motor = GetComponent<PlayerMotor>();

            if (_config == null)
            {
                Debug.LogError($"{nameof(PlayerNoise)} on '{name}': Stealth Config not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_motor != null) _motor.HardLanded += OnHardLanded;
        }

        private void OnDisable()
        {
            if (_motor != null) _motor.HardLanded -= OnHardLanded;
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: StealthConfig not assigned on PlayerNoise.", this);
        }

        private void OnDrawGizmosSelected()
        {
            if (_config == null) return;

            Gizmos.color = new Color(1f, 0.9f, 0.3f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, _config.RunNoiseRadius);
            Gizmos.color = new Color(1f, 0.5f, 0.1f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, _config.LandingNoiseRadius);
        }

        private void Update()
        {
            if (!_motor.IsRunning || !_motor.IsGrounded)
            {
                // The first step after starting to run makes noise straight away.
                _footstepTimer = 0f;
                return;
            }

            _footstepTimer -= Time.deltaTime;
            if (_footstepTimer > 0f) return;

            _footstepTimer = _config.FootstepInterval;
            Emit(NoiseType.Footstep, _config.RunNoiseRadius);
        }

        private void OnHardLanded()
        {
            Emit(NoiseType.Landing, _config.LandingNoiseRadius);
        }

        private void Emit(NoiseType type, float radius)
        {
            var noise = new NoiseEvent(transform.position, radius, type, gameObject);
            int heard = NoiseEmitter.Emit(noise, _config.ListenerLayers, _drawNoise);
            if (_debugLog) Debug.Log($"[PlayerNoise] {type}, radius {radius:F1}, reached {heard} guard(s).", this);
        }
    }
}
