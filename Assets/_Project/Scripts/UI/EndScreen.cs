using EyesOfTheState.Core.Events;
using EyesOfTheState.Input;
using UnityEngine;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// "You escaped" screen. Opens on <c>LevelCompleted</c> (raised by a LevelExit): time stops so no guard can
    /// catch Karl afterwards, input switches Gameplay → UI. Buttons: Play Again, Main Menu.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class EndScreen : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SceneFlowConfig _flow;

        [Tooltip("Karl's PlayerInputReader (on the Karl object in the scene).")]
        [SerializeField] private PlayerInputReader _input;

        [Tooltip("Panel with the end text and buttons. Starts hidden.")]
        [SerializeField] private GameObject _panel;

        [Tooltip("Button selected when the screen opens (Main Menu).")]
        [SerializeField] private GameObject _firstSelected;

        [Header("Events")]
        [Tooltip("Asset: ScriptableObjects/Events/LevelCompleted.")]
        [SerializeField] private VoidEventChannel _levelCompleted;

        public bool IsShown { get; private set; }

        private void Awake()
        {
            if (_flow == null || _input == null || _panel == null || _levelCompleted == null)
            {
                Debug.LogError($"{nameof(EndScreen)} on '{name}': a reference or event is not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (_levelCompleted != null) _levelCompleted.OnRaised += Show;
        }

        private void Update()
        {
            if (IsShown) MenuSelection.KeepSelected(_firstSelected);
        }

        private void OnDisable()
        {
            if (_levelCompleted != null) _levelCompleted.OnRaised -= Show;

            if (IsShown)
            {
                Time.timeScale = 1f;
                AudioListener.pause = false;
            }
        }

        public void PlayAgain() => _flow.ReloadCurrentScene();

        public void BackToMenu() => _flow.LoadMainMenu();

        private void Show()
        {
            if (!enabled || IsShown) return;

            IsShown = true;
            Time.timeScale = 0f;
            AudioListener.pause = true;
            _input.DisableGameplay();
            _panel.SetActive(true);
            MenuSelection.Select(_firstSelected);
        }

        private void OnValidate()
        {
            if (_flow == null) Debug.LogWarning($"{name}: SceneFlowConfig not assigned.", this);
        }
    }
}
