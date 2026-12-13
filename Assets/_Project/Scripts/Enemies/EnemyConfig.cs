using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// Tunable values for a guard: movement, patrol, vision, suspicion, chase, search, hearing and investigating.
    /// Create a second asset for a different guard type (e.g. a slow, sleepy sentry).
    /// </summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Enemy Config", fileName = "EnemyConfig")]
    public sealed class EnemyConfig : ScriptableObject
    {
        [Header("Movement")]
        [Tooltip("Units per second while patrolling. Karl walks at 3.5, so keep this lower.")]
        [SerializeField, Min(0.1f)] private float _walkSpeed = 1.8f;

        [Tooltip("Units per second² to speed up and slow down. High = snappy starts and stops.")]
        [SerializeField, Min(0.1f)] private float _acceleration = 20f;

        [Tooltip("Units per second while chasing. Karl walks at 3.5 and runs at 6.5: between them, so running escapes.")]
        [SerializeField, Min(0.1f)] private float _chaseSpeed = 4.5f;

        [Header("Patrol")]
        [Tooltip("Seconds the guard stands at each waypoint before turning to the next.")]
        [SerializeField, Min(0f)] private float _waypointWaitTime = 1.5f;

        [Tooltip("Horizontal distance to a waypoint that counts as arrived, in units.")]
        [SerializeField, Min(0.01f)] private float _arriveDistance = 0.1f;

        [Header("Vision")]
        [Tooltip("How far the guard sees from his eye, in units. The screen is about 15 units wide.")]
        [SerializeField, Min(0.5f)] private float _viewDistance = 6f;

        [Tooltip("Full width of the view cone in degrees, centred on the facing direction.")]
        [SerializeField, Range(1f, 180f)] private float _viewAngle = 70f;

        [Tooltip("Max height difference between Karl's feet and the guard's feet, in units. Karl on another platform " +
                 "level (higher or lower than this) is never seen. Keep below the height of one floor.")]
        [SerializeField, Min(0f)] private float _verticalTolerance = 1.2f;

        [Header("Suspicion (meter goes from 0 to 1)")]
        [Tooltip("Meter filled per second while Karl is seen right next to the guard.")]
        [SerializeField, Min(0.01f)] private float _nearFillRate = 2f;

        [Tooltip("Meter filled per second while Karl is seen at the edge of the view distance.")]
        [SerializeField, Min(0.01f)] private float _farFillRate = 0.4f;

        [Tooltip("Meter drained per second while Karl is not seen.")]
        [SerializeField, Min(0.01f)] private float _drainRate = 0.25f;

        [Tooltip("Meter value where the guard becomes Suspicious (\"?\"): stops and looks towards Karl.")]
        [SerializeField, Range(0.01f, 0.99f)] private float _suspiciousThreshold = 0.25f;

        [Tooltip("A full meter makes the guard Alerted (\"!\"). He stays Alerted until the meter drains below this.")]
        [SerializeField, Range(0.01f, 0.99f)] private float _alertedExitThreshold = 0.6f;

        [Header("Chase and search")]
        [Tooltip("Seconds Karl may be out of sight before a chasing guard gives up and starts searching.")]
        [SerializeField, Min(0f)] private float _loseSightTime = 0.5f;

        [Tooltip("Seconds the guard looks around at the last place he saw Karl before going back to his route.")]
        [SerializeField, Min(0f)] private float _searchDuration = 4f;

        [Tooltip("Seconds between turns while looking around during a search.")]
        [SerializeField, Min(0.1f)] private float _lookAroundInterval = 1f;

        [Header("Hearing and investigating")]
        [Tooltip("1 = hears noises across their full radius, 0.5 = only within half of it, 0 = deaf.")]
        [SerializeField, Range(0f, 1f)] private float _hearingSensitivity = 1f;

        [Tooltip("Seconds the guard looks around at a noise before going back to his route.")]
        [SerializeField, Min(0f)] private float _investigateDuration = 3f;

        [Header("Ledge and wall checks")]
        [Tooltip("How far in front of the collider's edge the ledge ray starts, in units.")]
        [SerializeField, Min(0f)] private float _ledgeCheckAhead = 0.25f;

        [Tooltip("How far down the ledge ray looks for ground. Drops deeper than this count as a ledge.")]
        [SerializeField, Min(0.05f)] private float _ledgeCheckDepth = 0.6f;

        [Tooltip("How far in front of the collider the wall ray looks, in units.")]
        [SerializeField, Min(0.01f)] private float _wallCheckDistance = 0.2f;

        public float WalkSpeed => _walkSpeed;
        public float Acceleration => _acceleration;
        public float ChaseSpeed => _chaseSpeed;
        public float WaypointWaitTime => _waypointWaitTime;
        public float ArriveDistance => _arriveDistance;
        public float ViewDistance => _viewDistance;
        public float ViewAngle => _viewAngle;
        public float VerticalTolerance => _verticalTolerance;
        public float NearFillRate => _nearFillRate;
        public float FarFillRate => _farFillRate;
        public float DrainRate => _drainRate;
        public float SuspiciousThreshold => _suspiciousThreshold;
        public float AlertedExitThreshold => _alertedExitThreshold;
        public float LoseSightTime => _loseSightTime;
        public float SearchDuration => _searchDuration;
        public float LookAroundInterval => _lookAroundInterval;
        public float HearingSensitivity => _hearingSensitivity;
        public float InvestigateDuration => _investigateDuration;
        public float LedgeCheckAhead => _ledgeCheckAhead;
        public float LedgeCheckDepth => _ledgeCheckDepth;
        public float WallCheckDistance => _wallCheckDistance;
    }
}
