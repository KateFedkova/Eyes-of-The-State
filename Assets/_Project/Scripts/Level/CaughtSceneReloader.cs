using EyesOfTheState.Core.Events;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// TEMPORARY (Task 11): reloads the current scene when Karl is caught. Replaced by PlayerRespawner and
    /// checkpoints in Task 14 — delete this component and its scene object then.
    /// In the Editor it reloads by path, so the sandbox scene does not need to be in the build profile's scene list.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CaughtSceneReloader : MonoBehaviour
    {
        [Tooltip("Asset: ScriptableObjects/Events/PlayerCaught.")]
        [SerializeField] private VoidEventChannel _playerCaught;

        private void Awake()
        {
            if (_playerCaught == null)
            {
                Debug.LogError($"{nameof(CaughtSceneReloader)} on '{name}': Player Caught not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_playerCaught != null) _playerCaught.OnRaised += ReloadScene;
        }

        private void OnDisable()
        {
            if (_playerCaught != null) _playerCaught.OnRaised -= ReloadScene;
        }

        private static void ReloadScene()
        {
            Scene scene = SceneManager.GetActiveScene();
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.LoadSceneInPlayMode(scene.path,
                new LoadSceneParameters(LoadSceneMode.Single));
#else
            SceneManager.LoadScene(scene.buildIndex);
#endif
        }
    }
}
