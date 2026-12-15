using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EyesOfTheState.Input
{
    /// <summary>
    /// The only class that talks to the generated <see cref="GameControls"/>. Other player components read
    /// held values (Move, RunHeld, ...) and subscribe to press events from here, so input bindings can change
    /// without touching gameplay code.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInputReader : MonoBehaviour
    {
        [Header("Debug")]
        [Tooltip("Log every Gameplay action (started / performed / canceled) to the Console. Turn off before committing.")]
        [SerializeField] private bool _debugLog;

        private GameControls _controls;

        /// <summary>Jump button went down. Buffer it; consume in FixedUpdate.</summary>
        public event Action JumpPressed;

        /// <summary>Jump button released (used for variable jump height).</summary>
        public event Action JumpReleased;

        public event Action InteractPressed;
        public event Action PausePressed;

        /// <summary>UI map Cancel (Esc). Only fires while Gameplay is disabled (pause menu, end screen).</summary>
        public event Action CancelPressed;

        /// <summary>Horizontal movement in x (-1..1). Zero while Gameplay is disabled.</summary>
        public Vector2 Move => _controls.Gameplay.Move.ReadValue<Vector2>();

        public bool RunHeld => _controls.Gameplay.Run.IsPressed();
        public bool CrouchHeld => _controls.Gameplay.Crouch.IsPressed();
        public bool ViolinHeld => _controls.Gameplay.Violin.IsPressed();

        public bool IsGameplayEnabled => _controls.Gameplay.enabled;

        private void Awake()
        {
            _controls = new GameControls();
        }

        private void OnEnable()
        {
            _controls.Gameplay.Jump.performed += OnJumpPerformed;
            _controls.Gameplay.Jump.canceled += OnJumpCanceled;
            _controls.Gameplay.Interact.performed += OnInteractPerformed;
            _controls.Gameplay.Pause.performed += OnPausePerformed;
            _controls.UI.Cancel.performed += OnCancelPerformed;
            _controls.Gameplay.Get().actionTriggered += OnGameplayActionTriggered;

            EnableGameplay();
        }

        private void OnDisable()
        {
            _controls.Gameplay.Jump.performed -= OnJumpPerformed;
            _controls.Gameplay.Jump.canceled -= OnJumpCanceled;
            _controls.Gameplay.Interact.performed -= OnInteractPerformed;
            _controls.Gameplay.Pause.performed -= OnPausePerformed;
            _controls.UI.Cancel.performed -= OnCancelPerformed;
            _controls.Gameplay.Get().actionTriggered -= OnGameplayActionTriggered;

            _controls.Disable();
        }

        private void OnDestroy()
        {
            _controls.Dispose();
        }

        /// <summary>Gameplay map on, UI map off. Call when play resumes (unpause, respawn finished).</summary>
        public void EnableGameplay()
        {
            _controls.UI.Disable();
            _controls.Gameplay.Enable();
        }

        /// <summary>Gameplay map off, UI map on. Held values read as zero/false while disabled.</summary>
        public void DisableGameplay()
        {
            _controls.Gameplay.Disable();
            _controls.UI.Enable();
        }

        private void OnJumpPerformed(InputAction.CallbackContext context) => JumpPressed?.Invoke();
        private void OnJumpCanceled(InputAction.CallbackContext context) => JumpReleased?.Invoke();
        private void OnInteractPerformed(InputAction.CallbackContext context) => InteractPressed?.Invoke();
        private void OnPausePerformed(InputAction.CallbackContext context) => PausePressed?.Invoke();
        private void OnCancelPerformed(InputAction.CallbackContext context) => CancelPressed?.Invoke();

        private void OnGameplayActionTriggered(InputAction.CallbackContext context)
        {
            if (!_debugLog) return;

            // ReadValueAsObject boxes, which is fine for a debug-only path.
            Debug.Log($"[Input] {context.action.name} {context.phase}: {context.ReadValueAsObject()}", this);
        }
    }
}
