using UnityEngine;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// Main menu: Start, Controls, Quit. The buttons call the public methods through their OnClick lists.
    /// Two panels under one canvas: the main buttons and the controls hint screen (with a Back button).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class MainMenu : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private SceneFlowConfig _flow;

        [Header("Panels")]
        [Tooltip("Panel with Start / Controls / Quit.")]
        [SerializeField] private GameObject _mainPanel;

        [Tooltip("Controls hint panel with a Back button.")]
        [SerializeField] private GameObject _controlsPanel;

        [Header("Keyboard focus")]
        [Tooltip("Button selected when the main panel opens (Start).")]
        [SerializeField] private GameObject _mainFirstSelected;

        [Tooltip("Button selected when the controls panel opens (Back).")]
        [SerializeField] private GameObject _controlsFirstSelected;

        private void Awake()
        {
            if (_flow == null || _mainPanel == null || _controlsPanel == null)
            {
                Debug.LogError($"{nameof(MainMenu)} on '{name}': Flow or a panel is not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            // Safety net in case the menu was opened from a paused or finished level.
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }

        private void Start()
        {
            if (enabled) HideControls();
        }

        private void Update()
        {
            MenuSelection.KeepSelected(_controlsPanel.activeSelf ? _controlsFirstSelected : _mainFirstSelected);
        }

        /// <summary>Start: opens the level map, where the player picks a level.</summary>
        public void StartGame() => _flow.LoadMap();

        public void ShowControls()
        {
            _mainPanel.SetActive(false);
            _controlsPanel.SetActive(true);
            MenuSelection.Select(_controlsFirstSelected);
        }

        public void HideControls()
        {
            _controlsPanel.SetActive(false);
            _mainPanel.SetActive(true);
            MenuSelection.Select(_mainFirstSelected);
        }

        public void QuitGame() => _flow.QuitGame();

        private void OnValidate()
        {
            if (_flow == null) Debug.LogWarning($"{name}: SceneFlowConfig not assigned.", this);
        }
    }
}
