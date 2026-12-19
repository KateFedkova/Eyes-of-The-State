using UnityEngine;

namespace EyesOfTheState.Audio
{
    /// <summary>
    /// Karl's movement sounds: which sound banks to use and how footsteps change with walking, running and
    /// crouching. Steps are spaced by distance travelled, so they follow his real speed.
    /// </summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Player Audio Config", fileName = "PlayerAudioConfig")]
    public sealed class PlayerAudioConfig : ScriptableObject
    {
        [Header("Sound banks")]
        [Tooltip("Footsteps. Used for walking, running and crouching (with the settings below).")]
        [SerializeField] private SoundBank _footsteps;

        [Tooltip("Played when Karl takes off.")]
        [SerializeField] private SoundBank _jump;

        [Tooltip("Played on every landing. If empty, the Jump bank is used.")]
        [SerializeField] private SoundBank _land;

        [Tooltip("Played instead of Land on a hard landing (the one guards can hear). If empty, Land is used.")]
        [SerializeField] private SoundBank _hardLand;

        [Header("Walking")]
        [Tooltip("Units Karl moves between two steps while walking.")]
        [SerializeField, Min(0.1f)] private float _walkStepDistance = 1.1f;
        [SerializeField, Range(0f, 1f)] private float _walkVolume = 0.5f;

        [Header("Running")]
        [Tooltip("Units between steps while running. Longer strides, but they come faster because Karl is faster.")]
        [SerializeField, Min(0.1f)] private float _runStepDistance = 1.6f;
        [SerializeField, Range(0f, 1f)] private float _runVolume = 0.8f;
        [Tooltip("Pitch multiplier for running steps (higher = sharper, more urgent).")]
        [SerializeField, Range(0.5f, 2f)] private float _runPitch = 1.1f;

        [Header("Crouching")]
        [SerializeField, Min(0.1f)] private float _crouchStepDistance = 0.9f;
        [SerializeField, Range(0f, 1f)] private float _crouchVolume = 0.2f;

        [Header("Jump and landing")]
        [SerializeField, Range(0f, 1f)] private float _jumpVolume = 0.5f;
        [SerializeField, Range(0f, 1f)] private float _landVolume = 0.6f;
        [SerializeField, Range(0f, 1f)] private float _hardLandVolume = 1f;
        [Tooltip("Pitch multiplier for hard landings (lower = heavier).")]
        [SerializeField, Range(0.5f, 2f)] private float _hardLandPitch = 0.8f;

        [Tooltip("Ignore landings slower than this (u/s), e.g. stepping off a tiny ledge.")]
        [SerializeField, Min(0f)] private float _minLandSpeed = 2f;

        public SoundBank Footsteps => _footsteps;
        public SoundBank Jump => _jump;
        public SoundBank Land => _land != null ? _land : _jump;
        public SoundBank HardLand => _hardLand != null ? _hardLand : Land;
        public float WalkStepDistance => _walkStepDistance;
        public float WalkVolume => _walkVolume;
        public float RunStepDistance => _runStepDistance;
        public float RunVolume => _runVolume;
        public float RunPitch => _runPitch;
        public float CrouchStepDistance => _crouchStepDistance;
        public float CrouchVolume => _crouchVolume;
        public float JumpVolume => _jumpVolume;
        public float LandVolume => _landVolume;
        public float HardLandVolume => _hardLandVolume;
        public float HardLandPitch => _hardLandPitch;
        public float MinLandSpeed => _minLandSpeed;
    }
}
