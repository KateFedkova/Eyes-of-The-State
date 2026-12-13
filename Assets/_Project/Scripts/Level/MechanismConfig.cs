using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>Tunable values for plates, doors, platforms and machines. Create a second asset for a mechanism that
    /// needs different speeds (e.g. a slow heavy gate).</summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Mechanism Config", fileName = "MechanismConfig")]
    public sealed class MechanismConfig : ScriptableObject
    {
        [Header("Pressure plate")]
        [Tooltip("Seconds the plate stays pressed after the last weight leaves it. Hides one-frame flickers " +
                 "when Karl hops or a box shifts.")]
        [SerializeField, Range(0f, 1f)] private float _plateReleaseDelay = 0.15f;

        [Header("Door")]
        [Tooltip("Units per second a door slides while opening or closing.")]
        [SerializeField, Min(0.1f)] private float _doorSpeed = 4f;

        [Header("Moving platform")]
        [Tooltip("Units per second a moving platform travels between waypoints.")]
        [SerializeField, Min(0.1f)] private float _platformSpeed = 2f;

        [Tooltip("Seconds a moving platform waits at each waypoint.")]
        [SerializeField, Min(0f)] private float _platformWaitTime = 1f;

        [Header("Activatable platform")]
        [Tooltip("Sprite alpha while the platform is NOT solid, so the player can still see where it will appear.")]
        [SerializeField, Range(0f, 1f)] private float _inactivePlatformAlpha = 0.25f;

        [Header("Remote machine")]
        [Tooltip("Units per second a crane or lift travels between its two points.")]
        [SerializeField, Min(0.1f)] private float _machineSpeed = 2f;

        public float PlateReleaseDelay => _plateReleaseDelay;
        public float DoorSpeed => _doorSpeed;
        public float PlatformSpeed => _platformSpeed;
        public float PlatformWaitTime => _platformWaitTime;
        public float InactivePlatformAlpha => _inactivePlatformAlpha;
        public float MachineSpeed => _machineSpeed;
    }
}
