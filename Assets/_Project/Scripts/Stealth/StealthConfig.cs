using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// Tunable stealth values: how visible Karl is while crouching or in shadow, and how far his noises carry
    /// (running, hard landings, boxes hitting things).
    /// </summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Stealth Config", fileName = "StealthConfig")]
    public sealed class StealthConfig : ScriptableObject
    {
        [Header("Visibility (1 = fully visible, 0 = invisible)")]
        [Tooltip("Visibility while crouching. A guard's suspicion fills this much slower (0.5 = half as fast).")]
        [SerializeField, Range(0.05f, 1f)] private float _crouchVisibility = 0.5f;

        [Tooltip("Visibility inside a ShadowZone. Multiplies with crouching (0.4 × 0.5 = 0.2). Never 0: only " +
                 "hiding spots make Karl invisible.")]
        [SerializeField, Range(0.05f, 1f)] private float _shadowVisibility = 0.4f;

        [Header("Being seen")]
        [Tooltip("Karl counts as 'seen' for this many seconds after a guard last saw him. Stops hiding while an " +
                 "alerted guard watches him; a small value only bridges single frames.")]
        [SerializeField, Min(0.01f)] private float _seenMemory = 0.2f;

        [Header("Noise")]
        [Tooltip("Layers that can hear noises. Tick Enemy.")]
        [SerializeField] private LayerMask _listenerLayers;

        [Tooltip("How far a running footstep carries, in units. Walking and crouching make no noise.")]
        [SerializeField, Min(0f)] private float _runNoiseRadius = 5f;

        [Tooltip("Seconds between running footstep noises.")]
        [SerializeField, Min(0.05f)] private float _footstepInterval = 0.35f;

        [Tooltip("How far a hard landing carries, in units.")]
        [SerializeField, Min(0f)] private float _landingNoiseRadius = 7f;

        [Tooltip("How far a box hitting something hard carries, in units.")]
        [SerializeField, Min(0f)] private float _impactNoiseRadius = 8f;

        [Tooltip("A box makes at most one impact noise per this many seconds (stops rattling spam).")]
        [SerializeField, Min(0f)] private float _impactNoiseCooldown = 0.5f;

        public float CrouchVisibility => _crouchVisibility;
        public LayerMask ListenerLayers => _listenerLayers;
        public float RunNoiseRadius => _runNoiseRadius;
        public float FootstepInterval => _footstepInterval;
        public float LandingNoiseRadius => _landingNoiseRadius;
        public float ImpactNoiseRadius => _impactNoiseRadius;
        public float ImpactNoiseCooldown => _impactNoiseCooldown;
        public float ShadowVisibility => _shadowVisibility;
        public float SeenMemory => _seenMemory;
    }
}
