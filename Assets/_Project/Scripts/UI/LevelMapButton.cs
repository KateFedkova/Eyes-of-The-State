using UnityEngine;
using UnityEngine.UI;

namespace EyesOfTheState.UI
{
    /// <summary>
    /// One level marker on the level map. Clicking it loads its level. A "coming soon" marker is greyed out, can't
    /// be clicked or selected with the keyboard, and shows its Coming Soon label.
    /// Put it on a Button; the click is wired here, so the Button's OnClick list stays empty.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Button))]
    public sealed class LevelMapButton : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The LevelMap component in this scene.")]
        [SerializeField] private LevelMap _map;

        [Header("Level")]
        [Tooltip("Exact scene file name without .unity, e.g. Prototype_Escape. Must be in the Build Profile scene list.")]
        [SerializeField] private string _levelScene;

        [Tooltip("Locked marker for a level that isn't built yet.")]
        [SerializeField] private bool _comingSoon;

        [Tooltip("Optional. Child text such as 'Coming soon', shown only on a locked marker.")]
        [SerializeField] private GameObject _comingSoonLabel;

        private Button _button;

        private void Awake()
        {
            _button = GetComponent<Button>();
            _button.interactable = !_comingSoon;
            if (_comingSoonLabel != null) _comingSoonLabel.SetActive(_comingSoon);
        }

        private void OnEnable()
        {
            _button.onClick.AddListener(Open);
        }

        private void OnDisable()
        {
            _button.onClick.RemoveListener(Open);
        }

        private void Open()
        {
            if (_comingSoon || _map == null) return;

            _map.OpenLevel(_levelScene);
        }

        private void OnValidate()
        {
            if (_map == null) Debug.LogWarning($"{name}: LevelMap not assigned.", this);
            if (!_comingSoon && string.IsNullOrWhiteSpace(_levelScene))
                Debug.LogWarning($"{name}: Level Scene is empty on a playable marker.", this);
        }
    }
}
