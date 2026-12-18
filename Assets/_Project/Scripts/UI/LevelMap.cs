using UnityEngine;
using UnityEngine.InputSystem;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// Level map screen, opened by the main menu's Start button and by every "Return to Map" button. Shows the map
    /// with one <see cref="LevelMapButton"/> marker per level. Back button and Esc return to the main menu.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LevelMap : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SceneFlowConfig _flow;

        [Header("Keyboard focus")]
        [Tooltip("Marker selected when the map opens (the first playable level).")]
        [SerializeField] private GameObject _firstSelected;

        [Header("Input")]
        [Tooltip("Optional. UI / Cancel from Settings/Input/GameControls (Esc). Goes back to the main menu.")]
        [SerializeField] private InputActionReference _cancel;

        private void Awake()
        {
            if (_flow == null)
            {
                Debug.LogError($"{nameof(LevelMap)} on '{name}': Flow is not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            // Safety net in case the map was opened from a paused or finished level.
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }

        private void OnEnable()
        {
            if (_cancel == null) return;

            _cancel.action.performed += OnCancelPerformed;
            _cancel.action.Enable();
        }

        private void OnDisable()
        {
            if (_cancel == null) return;

            _cancel.action.performed -= OnCancelPerformed;
            _cancel.action.Disable();
        }

        private void Start()
        {
            if (enabled) MenuSelection.Select(_firstSelected);
        }

        private void Update()
        {
            MenuSelection.KeepSelected(_firstSelected);
        }

        /// <summary>Called by a <see cref="LevelMapButton"/>.</summary>
        public void OpenLevel(string sceneName) => _flow.LoadLevel(sceneName);

        public void BackToMenu() => _flow.LoadMainMenu();

        private void OnCancelPerformed(InputAction.CallbackContext context) => BackToMenu();

        private void OnValidate()
        {
            if (_flow == null) Debug.LogWarning($"{name}: SceneFlowConfig not assigned.", this);
        }
    }
}
