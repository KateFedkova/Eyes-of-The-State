using System.Collections.Generic;
using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Pressed while Karl or a box stands on it. Checks its own trigger collider each physics step against the
    /// activator layers (solid colliders only, so Karl's or a box's interaction trigger never counts).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PressurePlate : ActivationSource
    {
        private const int MaxResults = 4;

        [Header("References")]
        [SerializeField] private MechanismConfig _config;

        [Tooltip("The trigger BoxCollider2D on this object that defines the pressable area.")]
        [SerializeField] private Collider2D _trigger;

        [Header("Detection")]
        [Tooltip("What can press the plate. Normally Player and Pushable.")]
        [SerializeField] private LayerMask _activatorLayers;

        [Tooltip("Once pressed, stay pressed forever (one-time switch).")]
        [SerializeField] private bool _staysPressed;

        [Header("Visuals")]
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Sprite _upSprite;
        [SerializeField] private Sprite _downSprite;

        private readonly List<Collider2D> _results = new(MaxResults);
        private ContactFilter2D _filter;
        private float _releaseTimer;

        private void Awake()
        {
            if (_config == null || _trigger == null)
            {
                Debug.LogError($"{nameof(PressurePlate)} on '{name}': Config or Trigger not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _filter = new ContactFilter2D { useTriggers = false };
            _filter.SetLayerMask(_activatorLayers);
        }

        private void FixedUpdate()
        {
            bool hasWeight = _trigger.Overlap(_filter, _results) > 0;

            if (hasWeight)
            {
                _releaseTimer = _config.PlateReleaseDelay;
                SetOn(true);
                return;
            }

            if (!IsOn || _staysPressed) return;

            _releaseTimer -= Time.fixedDeltaTime;
            if (_releaseTimer <= 0f) SetOn(false);
        }

        protected override void OnValidate()
        {
            base.OnValidate();
            if (_config == null) Debug.LogWarning($"{name}: MechanismConfig not assigned.", this);
            if (_trigger == null) _trigger = GetComponent<Collider2D>();
            if (_renderer == null) _renderer = GetComponent<SpriteRenderer>();
            if (_activatorLayers.value == 0) Debug.LogWarning($"{name}: Activator Layers is empty.", this);
        }

        protected override void OnStateChanged(bool on)
        {
            if (_renderer == null) return;

            Sprite sprite = on ? _downSprite : _upSprite;
            if (sprite != null) _renderer.sprite = sprite;
        }
    }
}
