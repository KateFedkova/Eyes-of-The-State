using EyesOfTheState.Input;
using UnityEngine;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// Esc pauses: time stops, input switches Gameplay → UI, the pause panel opens (Resume, Restart, Controls,
    /// Quit to Menu). Esc again resumes, or goes back from the controls panel. Only listens to the
    /// <see cref="PlayerInputReader"/>; gameplay code knows nothing about this menu.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PauseMenu : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SceneFlowConfig _flow;

        [Tooltip("Karl's PlayerInputReader (on the Karl object in the scene).")]
        [SerializeField] private PlayerInputReader _input;

        [Header("Panels")]
        [Tooltip("Pause panel with Resume / Restart / Controls / Quit to Menu. Starts hidden.")]
        [SerializeField] private GameObject _pausePanel;

        [Tooltip("Controls hint panel with a Back button. Starts hidden.")]
        [SerializeField] private GameObject _controlsPanel;

        [Header("Keyboard focus")]
        [Tooltip("Button selected when the pause panel opens (Resume).")]
        [SerializeField] private GameObject _pauseFirstSelected;

        [Tooltip("Button selected when the controls panel opens (Back).")]
        [SerializeField] private GameObject _controlsFirstSelected;

        public bool IsPaused { get; private set; }

        private void Awake()
        {
            if (_flow == null || _input == null || _pausePanel == null || _controlsPanel == null)
            {
                Debug.LogError($"{nameof(PauseMenu)} on '{name}': a reference or panel is not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _pausePanel.SetActive(false);
            _controlsPanel.SetActive(false);
        }

        private void OnEnable()
        {
            if (_input == null) return;
            _input.PausePressed += Pause;
            _input.CancelPressed += OnCancelPressed;
        }

        private void Update()
        {
            if (!IsPaused) return;
            MenuSelection.KeepSelected(_controlsPanel.activeSelf ? _controlsFirstSelected : _pauseFirstSelected);
        }

        private void OnDisable()
        {
            if (_input != null)
            {
                _input.PausePressed -= Pause;
                _input.CancelPressed -= OnCancelPressed;
            }

            // Never leave the game frozen if this menu goes away while open.
            if (IsPaused) SetTimeFrozen(false);
            IsPaused = false;
        }

        public void Pause()
        {
            if (!enabled || IsPaused) return;

            IsPaused = true;
            SetTimeFrozen(true);
            _input.DisableGameplay();
            ShowPausePanel();
        }

        public void Resume()
        {
            if (!IsPaused) return;

            IsPaused = false;
            _pausePanel.SetActive(false);
            _controlsPanel.SetActive(false);
            SetTimeFrozen(false);
            _input.EnableGameplay();
        }

        public void Restart() => _flow.ReloadCurrentScene();

        public void QuitToMenu() => _flow.LoadMainMenu();

        public void ShowControls()
        {
            _pausePanel.SetActive(false);
            _controlsPanel.SetActive(true);
            MenuSelection.Select(_controlsFirstSelected);
        }

        /// <summary>Back button on the controls panel.</summary>
        public void ShowPausePanel()
        {
            _controlsPanel.SetActive(false);
            _pausePanel.SetActive(true);
            MenuSelection.Select(_pauseFirstSelected);
        }

        private void OnCancelPressed()
        {
            // Cancel also fires on the end screen (UI map is on there too); only react while we are open.
            if (!IsPaused) return;

            if (_controlsPanel.activeSelf) ShowPausePanel();
            else Resume();
        }

        private static void SetTimeFrozen(bool isFrozen)
        {
            Time.timeScale = isFrozen ? 0f : 1f;
            AudioListener.pause = isFrozen;
        }

        private void OnValidate()
        {
            if (_flow == null) Debug.LogWarning($"{name}: SceneFlowConfig not assigned.", this);
            if (_input == null) Debug.LogWarning($"{name}: PlayerInputReader not assigned.", this);
        }
    }
}
