using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// Tunable stealth values for Karl: how visible he is while crouching or standing in shadow. Noise is added in a
    /// later step of Task 12.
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

        public float CrouchVisibility => _crouchVisibility;
        public float ShadowVisibility => _shadowVisibility;
        public float SeenMemory => _seenMemory;
    }
}
