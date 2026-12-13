using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// A platform that appears (solid) or disappears (faded, no collision) when switched. Can also work the other way
    /// round, e.g. a bridge that collapses while a lever is on.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ActivatablePlatform : Activatable
    {
        [Header("References")]
        [SerializeField] private MechanismConfig _config;

        [Tooltip("The solid collider that Karl stands on.")]
        [SerializeField] private Collider2D _collider;

        [SerializeField] private SpriteRenderer _renderer;

        [Header("Platform")]
        [Tooltip("On: solid while activated. Off: solid while NOT activated.")]
        [SerializeField] private bool _solidWhenActivated = true;

        private Color _solidColor;

        private void Awake()
        {
            if (_config == null || _collider == null || _renderer == null)
            {
                Debug.LogError($"{nameof(ActivatablePlatform)} on '{name}': Config, Collider or Renderer not " +
                               "assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _solidColor = _renderer.color;
            ApplyState();
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: MechanismConfig not assigned.", this);
            if (_collider == null) _collider = GetComponent<Collider2D>();
            if (_renderer == null) _renderer = GetComponent<SpriteRenderer>();
        }

        protected override void OnActivatedChanged(bool on, bool instant) => ApplyState();

        private void ApplyState()
        {
            if (!enabled) return;

            bool isSolid = IsActivated == _solidWhenActivated;
            _collider.enabled = isSolid;

            Color color = _solidColor;
            if (!isSolid) color.a *= _config.InactivePlatformAlpha;
            _renderer.color = color;
        }
    }
}
