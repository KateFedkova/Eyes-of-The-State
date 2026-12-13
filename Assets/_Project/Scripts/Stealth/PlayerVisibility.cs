using EyesOfTheState.Player;
using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// How easy Karl is to see right now. Guards' <c>VisionSensor</c>s read it: a hidden Karl is never seen, and a
    /// lower <see cref="VisibilityFactor"/> makes their suspicion fill slower. Guards also report back each frame they
    /// see him (<see cref="ReportSeen"/>), so hiding spots can refuse Karl while an alerted guard watches him.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerController))]
    public sealed class PlayerVisibility : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private StealthConfig _config;

        [Header("Debug")]
        [Tooltip("Show a label above Karl in the Scene view with hidden / crouching / visibility / seen.")]
        [SerializeField] private bool _showDebugLabel;

        private PlayerController _controller;
        private float _lastSeenTime = float.NegativeInfinity;
        private float _lastSeenByAlertedTime = float.NegativeInfinity;
        private int _shadowZoneCount;

        /// <summary>Inside a hiding spot: guards can't see him at all. Set by <see cref="PlayerHider"/>.</summary>
        public bool IsHidden { get; private set; }

        public bool IsCrouching => _controller.IsCrouching;

        /// <summary>True while Karl stands in at least one <see cref="ShadowZone"/>.</summary>
        public bool IsInShadow => _shadowZoneCount > 0;

        /// <summary>0 = hidden … 1 = fully visible. Multiplies how fast a guard's suspicion fills.
        /// Crouching and shadow multiply together.</summary>
        public float VisibilityFactor
        {
            get
            {
                if (IsHidden) return 0f;

                float factor = 1f;
                if (IsCrouching) factor *= _config.CrouchVisibility;
                if (IsInShadow) factor *= _config.ShadowVisibility;
                return factor;
            }
        }

        /// <summary>True while at least one guard can see Karl (within the config's seen memory).</summary>
        public bool IsSeen => Time.time - _lastSeenTime <= _config.SeenMemory;

        /// <summary>True while an Alerted guard ("!") can see Karl. Hiding is refused then; a merely suspicious
        /// guard ("?") doesn't stop it.</summary>
        public bool IsSeenByAlertedGuard => Time.time - _lastSeenByAlertedTime <= _config.SeenMemory;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();

            if (_config == null)
            {
                Debug.LogError($"{nameof(PlayerVisibility)} on '{name}': Stealth Config not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: StealthConfig not assigned on PlayerVisibility.", this);
        }

        private void OnDrawGizmos()
        {
#if UNITY_EDITOR
            if (!_showDebugLabel || !Application.isPlaying || _controller == null || _config == null) return;

            string label = $"hidden {IsHidden}  crouch {IsCrouching}  shadow {IsInShadow}\nvisibility {VisibilityFactor:F2}  seen {IsSeen}";
            UnityEditor.Handles.Label(transform.position + Vector3.up * 3.2f, label);
#endif
        }

        /// <summary>Called by a guard every frame he sees Karl, saying whether the guard is Alerted.</summary>
        public void ReportSeen(bool isAlertedGuard)
        {
            _lastSeenTime = Time.time;
            if (isAlertedGuard) _lastSeenByAlertedTime = Time.time;
        }

        /// <summary>Called by <see cref="PlayerHider"/> when Karl enters or leaves a hiding spot.</summary>
        public void SetHidden(bool isHidden)
        {
            IsHidden = isHidden;
        }

        /// <summary>Called by a <see cref="ShadowZone"/> when Karl walks in. Zones can overlap, so this counts.</summary>
        public void EnterShadow()
        {
            _shadowZoneCount++;
        }

        /// <summary>Called by a <see cref="ShadowZone"/> when Karl walks out.</summary>
        public void ExitShadow()
        {
            _shadowZoneCount = Mathf.Max(0, _shadowZoneCount - 1);
        }
    }
}
