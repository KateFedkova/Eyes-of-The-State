using UnityEngine;

namespace EyesOfTheState.Interaction
{
    /// <summary>
    /// Test interactable for sandbox scenes: logs a message and briefly tints its sprite when used.
    /// Put it on an object with a trigger collider on the Interactable layer.
    /// </summary>
    public sealed class DebugInteractable : MonoBehaviour, IInteractable
    {
        [Tooltip("Verb shown in the prompt.")]
        [SerializeField] private string _promptText = "Inspect";

        [Tooltip("Logged to the Console on interaction.")]
        [SerializeField] private string _message = "Karl inspected the object.";

        [Tooltip("Untick to test that the prompt disappears for unusable objects.")]
        [SerializeField] private bool _isUsable = true;

        [Tooltip("Optional. Turns this colour for a moment on interaction so it's visible without the Console.")]
        [SerializeField] private SpriteRenderer _feedbackRenderer;

        [SerializeField] private Color _feedbackColor = Color.yellow;
        [SerializeField, Min(0f)] private float _feedbackDuration = 0.2f;

        private Color _originalColor;
        private float _feedbackTimer;
        private int _useCount;

        public string PromptText => _promptText;

        private void Awake()
        {
            if (_feedbackRenderer != null) _originalColor = _feedbackRenderer.color;
        }

        private void Update()
        {
            if (_feedbackTimer <= 0f) return;

            _feedbackTimer -= Time.deltaTime;
            if (_feedbackTimer <= 0f && _feedbackRenderer != null) _feedbackRenderer.color = _originalColor;
        }

        public bool CanInteract(PlayerInteractor interactor) => _isUsable;

        public void Interact(PlayerInteractor interactor)
        {
            _useCount++;
            Debug.Log($"[DebugInteractable] {name} (#{_useCount}): {_message}", this);

            if (_feedbackRenderer == null) return;

            _feedbackRenderer.color = _feedbackColor;
            _feedbackTimer = _feedbackDuration;
        }
    }
}
