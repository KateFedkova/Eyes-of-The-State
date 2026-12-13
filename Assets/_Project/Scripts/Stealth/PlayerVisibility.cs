using EyesOfTheState.Player;
using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// How easy Karl is to see right now. Guards' <c>VisionSensor</c>s read it: a hidden Karl is never seen, and a
    /// lower <see cref="VisibilityFactor"/> makes their suspicion fill slower. Guards also report back each frame they
    /// see him (<see cref="ReportSeen"/>), so hiding spots can refuse Karl while he is in view.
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

        /// <summary>Inside a hiding spot: guards can't see him at all. Set by HidingSpot (Task 12b).</summary>
        public bool IsHidden { get; private set; }

        public bool IsCrouching => _controller.IsCrouching;

        /// <summary>0 = hidden … 1 = fully visible. Multiplies how fast a guard's suspicion fills.</summary>
        public float VisibilityFactor
        {
            get
            {
                if (IsHidden) return 0f;
                return IsCrouching ? _config.CrouchVisibility : 1f;
            }
        }

        /// <summary>True while at least one guard can see Karl (within the config's seen memory).</summary>
        public bool IsSeen => Time.time - _lastSeenTime <= _config.SeenMemory;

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

            string label = $"hidden {IsHidden}  crouch {IsCrouching}\nvisibility {VisibilityFactor:F2}  seen {IsSeen}";
            UnityEditor.Handles.Label(transform.position + Vector3.up * 3.2f, label);
#endif
        }

        /// <summary>Called by a guard's vision every frame it sees Karl.</summary>
        public void ReportSeen()
        {
            _lastSeenTime = Time.time;
        }

        /// <summary>Called by a hiding spot when Karl enters or leaves it.</summary>
        public void SetHidden(bool isHidden)
        {
            IsHidden = isHidden;
        }
    }
}
