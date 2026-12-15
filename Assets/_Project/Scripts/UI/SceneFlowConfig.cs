using UnityEngine;
using UnityEngine.SceneManagement;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// Scene names for the game flow (Main Menu → level → End screen → Main Menu) and the scene-loading calls the
    /// menus share. Every load first restores normal time, so a scene never starts frozen after a pause or the end
    /// screen. All scenes named here must be in the Build Profile's scene list.
    /// </summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Scene Flow Config", fileName = "SceneFlowConfig")]
    public sealed class SceneFlowConfig : ScriptableObject
    {
        [Tooltip("Scene loaded by 'Quit to Menu' and 'Main Menu'. Exact scene file name, without .unity.")]
        [SerializeField] private string _mainMenuScene = "MainMenu";

        [Tooltip("Scene loaded by the main menu's Start button. Switch to Prototype_Escape in Task 16.")]
        [SerializeField] private string _firstLevelScene = "Sandbox_Stealth";

        public void LoadMainMenu() => Load(_mainMenuScene);

        public void LoadFirstLevel() => Load(_firstLevelScene);

        /// <summary>Restart: loads the active scene again from scratch.</summary>
        public void ReloadCurrentScene() => Load(SceneManager.GetActiveScene().name);

        /// <summary>Closes the game. In the Editor it stops Play Mode instead.</summary>
        public void QuitGame()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }

        private void Load(string sceneName)
        {
            if (string.IsNullOrEmpty(sceneName))
            {
                Debug.LogError($"{name}: a scene name is empty.", this);
                return;
            }

            Time.timeScale = 1f;
            AudioListener.pause = false;
            SceneManager.LoadScene(sceneName);
        }

        private void OnValidate()
        {
            if (string.IsNullOrWhiteSpace(_mainMenuScene)) Debug.LogWarning($"{name}: Main Menu Scene is empty.", this);
            if (string.IsNullOrWhiteSpace(_firstLevelScene)) Debug.LogWarning($"{name}: First Level Scene is empty.", this);
        }
    }
}
