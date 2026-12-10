using EyesOfTheState.Interaction;
using TMPro;
using UnityEngine;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// World-space "[E] Inspect" label that floats above the <see cref="PlayerInteractor"/>'s current target.
    /// Lives on its own scene object (not under Karl) because it follows the target, not the player.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class InteractionPromptUI : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerInteractor _interactor;

        [Tooltip("A TextMeshPro - Text (not the UI version) on a child object.")]
        [SerializeField] private TMP_Text _label;

        [Header("Layout")]
        [Tooltip("{0} is replaced by the interactable's prompt text.")]
        [SerializeField] private string _format = "[E] {0}";

        [Tooltip("Gap between the top of the target's collider and the label, in units.")]
        [SerializeField] private float _verticalOffset = 0.25f;

        private IInteractable _target;
        private string _shownPromptText;

        private void Awake() => _label.enabled = false;

        private void OnEnable() => _interactor.TargetChanged += OnTargetChanged;

        private void LateUpdate()
        {
            if (_target == null) return;

            // Prompt text may change while targeted (a lever switching between "Pull" and "Push").
            // Only reformat when it does, so there is no string allocation per frame.
            if (_target.PromptText != _shownPromptText) RefreshText();

            Collider2D targetCollider = _interactor.CurrentTargetCollider;
            if (targetCollider == null) return;

            Bounds bounds = targetCollider.bounds;
            transform.position = new Vector3(bounds.center.x, bounds.max.y + _verticalOffset, transform.position.z);
        }

        private void OnDisable()
        {
            _interactor.TargetChanged -= OnTargetChanged;
            OnTargetChanged(null);
        }

        private void OnValidate()
        {
            if (_interactor == null) Debug.LogWarning($"{name}: PlayerInteractor not assigned.", this);
            if (_label == null) Debug.LogWarning($"{name}: Label not assigned.", this);
        }

        private void OnTargetChanged(IInteractable target)
        {
            _target = target;
            _label.enabled = target != null;
            if (target != null) RefreshText();
        }

        private void RefreshText()
        {
            _shownPromptText = _target.PromptText;
            _label.text = string.Format(_format, _shownPromptText);
        }
    }
}
