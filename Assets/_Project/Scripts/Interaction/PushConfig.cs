using UnityEngine;

namespace EyesOfTheState.Interaction
{
    /// <summary>Tunable values for grabbing, pushing and pulling boxes. Shared by Karl's PlayerPusher and every box.</summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Push Config", fileName = "BoxPushConfig")]
    public sealed class PushConfig : ScriptableObject
    {
        [Header("Movement")]
        [Tooltip("Karl's walk speed is multiplied by this while holding a box. Running is not allowed while pushing.")]
        [SerializeField, Range(0.1f, 1f)] private float _pushSpeedMultiplier = 0.5f;

        [Header("Grabbing")]
        [Tooltip("Largest gap between Karl's collider and the box's collider at which he can grab it, in units.")]
        [SerializeField, Min(0f)] private float _maxGrabGap = 0.3f;

        [Tooltip("Karl's feet and the bottom of the box must be within this height of each other, in units. " +
                 "Stops Karl grabbing a box he is standing on or one on a different floor level.")]
        [SerializeField, Min(0f)] private float _maxGrabHeightDifference = 0.2f;

        [Header("Auto release")]
        [Tooltip("If the gap grows beyond this while holding (box snagged while pulling), Karl lets go, in units.")]
        [SerializeField, Min(0f)] private float _releaseGap = 0.6f;

        [Tooltip("Seconds Karl or the box may be off the ground before Karl lets go. A small value ignores " +
                 "one-frame flickers on bumpy ground.")]
        [SerializeField, Range(0f, 0.5f)] private float _ungroundedReleaseDelay = 0.1f;

        [Header("Impact")]
        [Tooltip("Collisions faster than this (units per second) count as an impact and will make noise (Task 12).")]
        [SerializeField, Min(0f)] private float _impactSpeed = 4f;

        public float PushSpeedMultiplier => _pushSpeedMultiplier;
        public float MaxGrabGap => _maxGrabGap;
        public float MaxGrabHeightDifference => _maxGrabHeightDifference;
        public float ReleaseGap => _releaseGap;
        public float UngroundedReleaseDelay => _ungroundedReleaseDelay;
        public float ImpactSpeed => _impactSpeed;

        private void OnValidate()
        {
            if (_releaseGap < _maxGrabGap) _releaseGap = _maxGrabGap;
        }
    }
}
