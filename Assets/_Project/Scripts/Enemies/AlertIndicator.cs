using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// Visual only: shows "?" while the guard is Suspicious, "!" while Alerted, nothing while Unaware.
    /// Lives on its own child above the guard's head with a SpriteRenderer.
    /// Placeholder until the icons exist: use any square sprite and the tint colours (yellow = ?, red = !).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class AlertIndicator : MonoBehaviour
    {
        [Header("References (on the Guard root)")]
        [SerializeField] private EnemyBrain _brain;

        [Header("Suspicious (?)")]
        [Tooltip("The \"?\" icon. Leave empty to keep the SpriteRenderer's own sprite (placeholder).")]
        [SerializeField] private Sprite _suspiciousSprite;
        [SerializeField] private Color _suspiciousTint = new Color(1f, 0.85f, 0.1f);

        [Header("Alerted (!)")]
        [Tooltip("The \"!\" icon. Leave empty to keep the SpriteRenderer's own sprite (placeholder).")]
        [SerializeField] private Sprite _alertedSprite;
        [SerializeField] private Color _alertedTint = new Color(0.95f, 0.15f, 0.1f);

        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();

            if (_brain == null)
            {
                Debug.LogError($"{nameof(AlertIndicator)} on '{name}': Brain not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            Show(AlertLevel.Unaware);
        }

        private void OnEnable()
        {
            if (_brain != null) _brain.AlertLevelChanged += Show;
        }

        private void OnDisable()
        {
            if (_brain != null) _brain.AlertLevelChanged -= Show;
        }

        private void OnValidate()
        {
            if (_brain == null) _brain = GetComponentInParent<EnemyBrain>();
        }

        private void Show(AlertLevel level)
        {
            switch (level)
            {
                case AlertLevel.Suspicious:
                    Apply(_suspiciousSprite, _suspiciousTint);
                    break;
                case AlertLevel.Alerted:
                    Apply(_alertedSprite, _alertedTint);
                    break;
                default:
                    _spriteRenderer.enabled = false;
                    break;
            }
        }

        private void Apply(Sprite sprite, Color tint)
        {
            if (sprite != null) _spriteRenderer.sprite = sprite;
            _spriteRenderer.color = tint;
            _spriteRenderer.enabled = true;
        }
    }
}
