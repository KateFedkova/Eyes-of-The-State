using UnityEngine;

namespace EyesOfTheState.Audio
{
    /// <summary>
    /// Plays one looping music track for the whole scene (main menu, level map) and fades it in when the scene opens.
    /// The fade uses unscaled time, so it still runs if the scene starts with the game frozen.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(AudioSource))]
    public sealed class SceneMusic : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private MusicConfig _config;

        [Tooltip("The track for this scene. Loops until the scene is left.")]
        [SerializeField] private AudioClip _track;

        private AudioSource _source;
        private float _fade;

        private void Awake()
        {
            _source = GetComponent<AudioSource>();

            if (_config == null || _track == null)
            {
                Debug.LogError($"{nameof(SceneMusic)} on '{name}': Config or Track is not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _source.clip = _track;
            _source.loop = true;
            _source.playOnAwake = false;
            _source.spatialBlend = 0f;
            _source.volume = 0f;
        }

        private void Start()
        {
            if (enabled) _source.Play();
        }

        private void Update()
        {
            if (_fade >= 1f) return;

            _fade = Mathf.MoveTowards(_fade, 1f, Time.unscaledDeltaTime / Mathf.Max(_config.FadeInTime, 0.01f));
            _source.volume = _fade * _config.Volume;
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: MusicConfig not assigned on SceneMusic.", this);
            if (_track == null) Debug.LogWarning($"{name}: Track not assigned on SceneMusic.", this);
        }
    }
}
