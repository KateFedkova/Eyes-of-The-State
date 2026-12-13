using EyesOfTheState.Interaction;
using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Operates a remote machine (crane, lift): each use sends it to its other position. Unlike a lever, the panel
    /// can't be used again until the machine has arrived. Needs a trigger collider on the Interactable layer on
    /// this object or a child. (Camera focus on the machine is optional and left for the polish pass.)
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ControlPanel : ActivationSource, IInteractable
    {
        [Header("Panel")]
        [SerializeField] private string _prompt = "Operate";

        [Header("Visuals")]
        [Tooltip("Optional. Tinted while the machine is moving, so the player sees why the panel is locked.")]
        [SerializeField] private SpriteRenderer _renderer;

        [SerializeField] private Color _readyColor = Color.white;
        [SerializeField] private Color _busyColor = new(1f, 0.5f, 0.4f);

        public string PromptText => _prompt;

        private void Update()
        {
            if (_renderer != null) _renderer.color = IsAnyTargetBusy ? _busyColor : _readyColor;
        }

        protected override void OnValidate()
        {
            base.OnValidate();
            if (_renderer == null) _renderer = GetComponent<SpriteRenderer>();
        }

        public bool CanInteract(PlayerInteractor interactor) => enabled && !IsAnyTargetBusy;

        public void Interact(PlayerInteractor interactor) => SetOn(!IsOn);
    }
}
