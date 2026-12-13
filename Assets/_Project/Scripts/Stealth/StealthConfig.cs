using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// Tunable stealth values for Karl: how visible he is while crouching. Shadows and noise are added in later
    /// steps of Task 12.
    /// </summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Stealth Config", fileName = "StealthConfig")]
    public sealed class StealthConfig : ScriptableObject
    {
        [Header("Visibility (1 = fully visible, 0 = invisible)")]
        [Tooltip("Visibility while crouching. A guard's suspicion fills this much slower (0.5 = half as fast).")]
        [SerializeField, Range(0.05f, 1f)] private float _crouchVisibility = 0.5f;

        [Header("Being seen")]
        [Tooltip("Karl counts as 'seen' for this many seconds after a guard last saw him. Stops hiding while an " +
                 "alerted guard watches him; a small value only bridges single frames.")]
        [SerializeField, Min(0.01f)] private float _seenMemory = 0.2f;

        public float CrouchVisibility => _crouchVisibility;
        public float SeenMemory => _seenMemory;
    }
}
