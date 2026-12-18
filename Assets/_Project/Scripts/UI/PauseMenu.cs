using System.Collections;
using EyesOfTheState.Core.Events;
using EyesOfTheState.Input;
using EyesOfTheState.Level;
using UnityEngine;
using UnityEngine.UI;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// Esc pauses: time stops, input switches Gameplay → UI, the pause panel opens (Continue, Restart Level,
    /// Return To Last Checkpoint, Controls, Return to Map) with a progress bar showing how far Karl has got.
    /// Esc again resumes, or goes back from the controls panel. Gameplay code knows nothing about this menu: the
    /// checkpoint button only raises the <c>RespawnRequested</c> event.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PauseMenu : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SceneFlowConfig _flow;

        [Tooltip("Karl's PlayerInputReader (on the Karl object in the scene).")]
        [SerializeField] private PlayerInputReader _input;

        [Tooltip("Optional. LevelProgress in the scene; fills the progress bar. Empty = bar hidden.")]
        [SerializeField] private LevelProgress _levelProgress;

        [Tooltip("Optional. Non-interactable Slider (0..1) used as the progress bar.")]
        [SerializeField] private Slider _progressBar;

        [Tooltip("Optional. Full-screen blurred picture of the game behind the menu. Empty = no blur.")]
        [SerializeField] private PauseBackgroundBlur _backgroundBlur;

        [Header("Events: raises")]
        [Tooltip("Optional. Asset: ScriptableObjects/Events/RespawnRequested. Empty = checkpoint button does nothing.")]
        [SerializeField] private VoidEventChannel _respawnRequested;

        [Header("Panels")]
        [Tooltip("Pause panel with the menu buttons and the progress bar. Starts hidden.")]
        [SerializeField] private GameObject _pausePanel;

        [Tooltip("Controls hint panel with a Back button. Starts hidden.")]
        [SerializeField] private GameObject _controlsPanel;

        [Header("Keyboard focus")]
        [Tooltip("Button selected when the pause panel opens (Continue).")]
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
            StopAllCoroutines();
            if (_backgroundBlur != null) _backgroundBlur.Hide();
        }

        public void Pause()
        {
            if (!enabled || IsPaused) return;

            IsPaused = true;
            SetTimeFrozen(true);
            _input.DisableGameplay();

            if (_backgroundBlur != null) StartCoroutine(OpenAfterBlur());
            else ShowPausePanel();
        }

        public void Resume()
        {
            if (!IsPaused) return;

            IsPaused = false;
            StopAllCoroutines();
            if (_backgroundBlur != null) _backgroundBlur.Hide();
            _pausePanel.SetActive(false);
            _controlsPanel.SetActive(false);
            SetTimeFrozen(false);
            _input.EnableGameplay();
        }

        public void Restart() => _flow.ReloadCurrentScene();

        /// <summary>Closes the menu and sends Karl back to the last checkpoint (same as being caught).</summary>
        public void ReturnToCheckpoint()
        {
            if (_respawnRequested == null) return;

            Resume(); // the respawn waits in scaled time, so time must run again first
            _respawnRequested.Raise();
        }

        public void QuitToMenu() => _flow.LoadMainMenu();

        public void ReturnToMap() => _flow.LoadMap();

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
            RefreshProgressBar();
            MenuSelection.Select(_pauseFirstSelected);
        }

        private void OnCancelPressed()
        {
            // Cancel also fires on the end screen (UI map is on there too); only react while we are open.
            if (!IsPaused) return;

            if (_controlsPanel.activeSelf) ShowPausePanel();
            else Resume();
        }

        /// <summary>The screenshot must be taken before the menu is drawn, so the menu opens one frame later.</summary>
        private IEnumerator OpenAfterBlur()
        {
            yield return _backgroundBlur.CaptureAndShow();
            if (IsPaused) ShowPausePanel();
        }

        private void RefreshProgressBar()
        {
            if (_progressBar == null) return;

            bool hasProgress = _levelProgress != null && _levelProgress.enabled;
            _progressBar.gameObject.SetActive(hasProgress);
            if (hasProgress) _progressBar.SetValueWithoutNotify(_levelProgress.Progress01);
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
            if (_progressBar != null && _progressBar.interactable)
                Debug.LogWarning($"{name}: Progress Bar slider should have Interactable unticked.", this);
        }
    }
}
