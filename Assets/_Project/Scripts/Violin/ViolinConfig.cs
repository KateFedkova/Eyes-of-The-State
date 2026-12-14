using UnityEngine;

namespace EyesOfTheState.Violin
{
    /// <summary>
    /// Tunable violin values: how far the music carries and how often it pulses, plus the warm glow, the loop audio
    /// and the noise ring the player sees.
    /// </summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Violin Config", fileName = "ViolinConfig")]
    public sealed class ViolinConfig : ScriptableObject
    {
        [Header("Noise")]
        [Tooltip("How far the violin carries, in units. Guards inside this circle (times their hearing sensitivity) " +
                 "walk over to investigate.")]
        [SerializeField, Min(0f)] private float _noiseRadius = 9f;

        [Tooltip("Seconds between noise pulses while Karl keeps playing. Each pulse moves an investigating guard's " +
                 "target back to Karl.")]
        [SerializeField, Min(0.1f)] private float _pulseInterval = 1.2f;

        [Tooltip("Seconds from starting to play until the first pulse. A very short tap makes no noise at all.")]
        [SerializeField, Min(0f)] private float _firstPulseDelay = 0.4f;

        [Tooltip("Seconds after stopping before Karl can play again.")]
        [SerializeField, Min(0f)] private float _cooldown = 0.5f;

        [Header("Glow (Light2D)")]
        [Tooltip("Intensity of the warm Light2D at full strength.")]
        [SerializeField, Min(0f)] private float _glowIntensity = 1.2f;

        [Tooltip("Seconds for the glow to fade in or out.")]
        [SerializeField, Min(0f)] private float _glowFadeTime = 0.4f;

        [Header("Audio")]
        [Tooltip("Volume of the violin loop at full strength.")]
        [SerializeField, Range(0f, 1f)] private float _volume = 0.8f;

        [Tooltip("Seconds for the loop to fade in or out.")]
        [SerializeField, Min(0f)] private float _audioFadeTime = 0.3f;

        [Header("Noise ring (what the player sees)")]
        [Tooltip("Seconds the ring takes to grow to the noise radius and fade away.")]
        [SerializeField, Min(0.05f)] private float _ringDuration = 0.8f;

        [Tooltip("Line width of the ring, in units.")]
        [SerializeField, Min(0.005f)] private float _ringWidth = 0.06f;

        [Tooltip("Ring colour. Alpha is the starting opacity; it fades to 0 as the ring grows.")]
        [SerializeField] private Color _ringColor = new Color(1f, 0.8f, 0.45f, 0.6f);

        public float NoiseRadius => _noiseRadius;
        public float PulseInterval => _pulseInterval;
        public float FirstPulseDelay => _firstPulseDelay;
        public float Cooldown => _cooldown;
        public float GlowIntensity => _glowIntensity;
        public float GlowFadeTime => _glowFadeTime;
        public float Volume => _volume;
        public float AudioFadeTime => _audioFadeTime;
        public float RingDuration => _ringDuration;
        public float RingWidth => _ringWidth;
        public Color RingColor => _ringColor;
    }
}
