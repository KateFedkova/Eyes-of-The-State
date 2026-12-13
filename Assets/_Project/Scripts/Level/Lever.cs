using EyesOfTheState.Interaction;
using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Toggles its targets each time Karl uses it. Needs a trigger collider on the Interactable layer on this
    /// object or a child.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class Lever : ActivationSource, IInteractable
    {
        [Header("Lever")]
        [Tooltip("Start in the ON position (targets start activated).")]
        [SerializeField] private bool _startsOn;

        [SerializeField] private string _prompt = "Pull";

        [Header("Visuals")]
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Sprite _offSprite;
        [SerializeField] private Sprite _onSprite;

        public string PromptText => _prompt;

        protected override bool StartsOn => _startsOn;

        protected override void OnValidate()
        {
            base.OnValidate();
            if (_renderer == null) _renderer = GetComponent<SpriteRenderer>();
        }

        public bool CanInteract(PlayerInteractor interactor) => enabled;

        public void Interact(PlayerInteractor interactor) => SetOn(!IsOn);

        protected override void OnStateChanged(bool on)
        {
            if (_renderer == null) return;

            Sprite sprite = on ? _onSprite : _offSprite;
            if (sprite != null) _renderer.sprite = sprite;
        }
    }
}
