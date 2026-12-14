using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>Timing of the respawn sequence. Shared by <see cref="PlayerRespawner"/> and the UI ScreenFader so the
    /// fade and the teleport always line up.</summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Respawn Config", fileName = "RespawnConfig")]
    public sealed class RespawnConfig : ScriptableObject
    {
        [Tooltip("Seconds to fade to black after Karl is caught or falls. He is moved once the screen is black.")]
        [SerializeField, Min(0.01f)] private float _fadeOutDuration = 0.4f;

        [Tooltip("Seconds the screen stays black after the world has been reset (lets the camera settle).")]
        [SerializeField, Min(0f)] private float _blackHoldDuration = 0.3f;

        [Tooltip("Seconds to fade back in. Karl can move again as soon as the fade in starts.")]
        [SerializeField, Min(0.01f)] private float _fadeInDuration = 0.5f;

        public float FadeOutDuration => _fadeOutDuration;
        public float BlackHoldDuration => _blackHoldDuration;
        public float FadeInDuration => _fadeInDuration;
    }
}
