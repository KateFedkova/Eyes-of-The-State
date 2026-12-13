using EyesOfTheState.Interaction;
using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// Turns a <see cref="PushableBox"/>'s hard impacts (falling, slamming into a wall) into an ObjectImpact noise.
    /// Put it next to PushableBox. A cooldown stops one bouncing landing from making a burst of noises.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PushableBox))]
    public sealed class ImpactNoise : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private StealthConfig _config;

        [Header("Debug")]
        [Tooltip("Flash each noise's circle in the Scene view (and the Game view with Gizmos on).")]
        [SerializeField] private bool _drawNoise;

        private PushableBox _box;
        private float _lastNoiseTime = float.NegativeInfinity;

        private void Awake()
        {
            _box = GetComponent<PushableBox>();

            if (_config == null)
            {
                Debug.LogError($"{nameof(ImpactNoise)} on '{name}': Stealth Config not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_box != null) _box.Impacted += OnImpacted;
        }

        private void OnDisable()
        {
            if (_box != null) _box.Impacted -= OnImpacted;
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: StealthConfig not assigned on ImpactNoise.", this);
        }

        private void OnDrawGizmosSelected()
        {
            if (_config == null) return;

            Gizmos.color = new Color(1f, 0.2f, 0.2f, 0.5f);
            Gizmos.DrawWireSphere(transform.position, _config.ImpactNoiseRadius);
        }

        private void OnImpacted(float speed)
        {
            if (!enabled) return;
            if (Time.time - _lastNoiseTime < _config.ImpactNoiseCooldown) return;

            _lastNoiseTime = Time.time;
            var noise = new NoiseEvent(transform.position, _config.ImpactNoiseRadius, NoiseType.ObjectImpact, gameObject);
            NoiseEmitter.Emit(noise, _config.ListenerLayers, _drawNoise);
        }
    }
}
