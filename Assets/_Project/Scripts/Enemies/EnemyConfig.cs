using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// Tunable values for a guard. Vision, suspicion and hearing values are added in later tasks.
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

        [Header("Patrol")]
        [Tooltip("Seconds the guard stands at each waypoint before turning to the next.")]
        [SerializeField, Min(0f)] private float _waypointWaitTime = 1.5f;

        [Tooltip("Horizontal distance to a waypoint that counts as arrived, in units.")]
        [SerializeField, Min(0.01f)] private float _arriveDistance = 0.1f;

        [Header("Ledge and wall checks")]
        [Tooltip("How far in front of the collider's edge the ledge ray starts, in units.")]
        [SerializeField, Min(0f)] private float _ledgeCheckAhead = 0.25f;

        [Tooltip("How far down the ledge ray looks for ground. Drops deeper than this count as a ledge.")]
        [SerializeField, Min(0.05f)] private float _ledgeCheckDepth = 0.6f;

        [Tooltip("How far in front of the collider the wall ray looks, in units.")]
        [SerializeField, Min(0.01f)] private float _wallCheckDistance = 0.2f;

        public float WalkSpeed => _walkSpeed;
        public float Acceleration => _acceleration;
        public float WaypointWaitTime => _waypointWaitTime;
        public float ArriveDistance => _arriveDistance;
        public float LedgeCheckAhead => _ledgeCheckAhead;
        public float LedgeCheckDepth => _ledgeCheckDepth;
        public float WallCheckDistance => _wallCheckDistance;
    }
}
