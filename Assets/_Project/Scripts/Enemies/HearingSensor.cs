using EyesOfTheState.Stealth;
using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// The guard's ears. <see cref="NoiseEmitter"/> calls <see cref="HearNoise"/> when a noise reaches the guard's
    /// collider; if it is close enough for the config's hearing sensitivity, the brain goes to investigate.
    /// Lives on the Guard root (the object on the Enemy layer), next to EnemyBrain.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EnemyBrain))]
    public sealed class HearingSensor : MonoBehaviour, INoiseListener
    {
        [Header("Debug")]
        [Tooltip("Log every noise the guard hears or ignores.")]
        [SerializeField] private bool _debugLog;

        private EnemyBrain _brain;
        private Vector2 _lastHeardPosition;
        private float _lastHeardTime = float.NegativeInfinity;

        private void Awake()
        {
            _brain = GetComponent<EnemyBrain>();
        }

        private void OnDrawGizmos()
        {
            // A short-lived line to the last noise heard, so you can see what made the guard turn.
            if (!Application.isPlaying || Time.time - _lastHeardTime > 1f) return;

            Gizmos.color = new Color(1f, 0.6f, 0.1f);
            Gizmos.DrawLine(transform.position, _lastHeardPosition);
            Gizmos.DrawWireSphere(_lastHeardPosition, 0.25f);
        }

        public void HearNoise(NoiseEvent noise)
        {
            if (!enabled || !_brain.enabled || noise.Source == gameObject) return;

            float distance = Vector2.Distance(transform.position, noise.Position);
            float hearingRange = noise.Radius * _brain.Config.HearingSensitivity;
            if (distance > hearingRange)
            {
                if (_debugLog) Debug.Log($"{name}: too far to hear {noise.Type} ({distance:F1} > {hearingRange:F1}).", this);
                return;
            }

            string state = _brain.CurrentState != null ? _brain.CurrentState.GetType().Name : "no state";
            bool reacted = _brain.HearNoise(noise.Position);
            if (_debugLog)
            {
                Debug.Log($"{name}: heard {noise.Type} at {distance:F1} units while in {state}" +
                          $"{(reacted ? " → investigating" : " (busy, ignored)")}.", this);
            }
            if (!reacted) return;

            _lastHeardPosition = noise.Position;
            _lastHeardTime = Time.time;
        }
    }
}
