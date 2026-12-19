using UnityEngine;

namespace EyesOfTheState.Audio
{
    /// <summary>
    /// Tunable music values shared by <see cref="SceneMusic"/> (menu and map) and, later, the level's
    /// MusicController. Overall loudness is balanced in the Audio Mixer's Music group; this is the track's own level.
    /// </summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Music Config", fileName = "MusicConfig")]
    public sealed class MusicConfig : ScriptableObject
    {
        [Header("Scene music")]
        [Tooltip("Volume of a scene's track once it has faded in.")]
        [SerializeField, Range(0f, 1f)] private float _volume = 0.7f;

        [Tooltip("Seconds for a scene's track to fade in from silence when the scene opens.")]
        [SerializeField, Min(0f)] private float _fadeInTime = 1.5f;

        [Header("Alert layers (level music)")]
        [Tooltip("Seconds to crossfade between the Calm, Suspicious and Alert layers.")]
        [SerializeField, Min(0f)] private float _crossfadeTime = 1f;

        public float Volume => _volume;
        public float FadeInTime => _fadeInTime;
        public float CrossfadeTime => _crossfadeTime;
    }
}
