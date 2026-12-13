using EyesOfTheState.Stealth;
using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// The guard's eyes. Karl is seen only if ALL of these pass: he is not hidden (<see cref="PlayerVisibility"/>);
    /// within view distance of the eye; inside the view cone around the facing direction; on the same platform level
    /// (feet height difference ≤ vertical tolerance); and a line from the eye to Karl's head or body centre is not
    /// blocked by Ground / VisionBlocker / Pushable colliders (one-way platforms don't block). Crouching shrinks
    /// Karl's collider, so his head drops behind low cover by itself.
    /// Finds Karl with an overlap query on the Player layer, so the prefab needs no scene reference.
    /// <see cref="EnemyBrain"/> calls <see cref="Scan"/> once per frame before ticking the suspicion meter.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(EnemyMotor))]
    public sealed class VisionSensor : MonoBehaviour
    {
        private const int GizmoArcSegments = 16;
        private const float HeadInset = 0.1f; // head check point sits this far below the top of Karl's collider

        [Header("References")]
        [SerializeField] private EnemyConfig _config;

        [Tooltip("Empty child at the guard's eye height. Sight lines start here.")]
        [SerializeField] private Transform _eye;

        [Tooltip("The guard's body collider (CapsuleCollider2D on the root). Its bottom is the guard's feet.")]
        [SerializeField] private Collider2D _bodyCollider;

        [Header("Layers")]
        [Tooltip("Layer of Karl's body (Player).")]
        [SerializeField] private LayerMask _playerLayers;

        [Tooltip("Layers that block sight (Ground, VisionBlocker; add Pushable so boxes are cover).")]
        [SerializeField] private LayerMask _blockerLayers;

        [Header("Debug")]
        [Tooltip("Log to the Console why Karl is or isn't seen, each time the reason changes.")]
        [SerializeField] private bool _debugLog;

        private readonly Collider2D[] _playerHits = new Collider2D[4];
        private readonly RaycastHit2D[] _blockerHits = new RaycastHit2D[4];
        private EnemyMotor _motor;
        private ContactFilter2D _playerFilter;
        private ContactFilter2D _blockerFilter;
        private Vector2 _lastCheckedTarget; // for gizmos
        private bool _hasCheckedTarget;
        private SightResult _lastResult = SightResult.Seen; // differs from the first real result, so it gets logged
        private Collider2D _lastBlocker;
        private Collider2D _blocker; // what blocked the last line of sight check
        private Collider2D _cachedPlayerCollider; // GetComponentInParent only when the collider changes
        private PlayerVisibility _cachedVisibility;

        private enum SightResult
        {
            NoPlayerInRange,
            Hidden,
            TooFar,
            OtherLevel,
            OutsideCone,
            Blocked,
            Seen
        }

        public bool CanSeePlayer { get; private set; }

        /// <summary>Centre of Karl's body the last time he was seen.</summary>
        public Vector2 LastSeenPosition { get; private set; }

        /// <summary>1 when Karl is right at the eye, 0 at the edge of the view distance. 0 while not seen.</summary>
        public float Closeness { get; private set; }

        /// <summary>Karl's <see cref="PlayerVisibility.VisibilityFactor"/> while seen (1 if he has no
        /// PlayerVisibility), 0 while not seen. Scales how fast suspicion fills.</summary>
        public float Visibility { get; private set; }

        /// <summary>Karl's PlayerVisibility while he is seen, null otherwise. <see cref="EnemyBrain"/> reports to it.</summary>
        public PlayerVisibility SeenPlayer { get; private set; }

        private void Awake()
        {
            _motor = GetComponent<EnemyMotor>();

            if (_config == null || _eye == null || _bodyCollider == null)
            {
                Debug.LogError($"{nameof(VisionSensor)} on '{name}': Config, Eye or Body Collider not assigned. Disabled.",
                    this);
                enabled = false;
                return;
            }

            // Only solid bodies: Karl's own trigger children (if any) must not count as "Karl".
            _playerFilter = new ContactFilter2D { useTriggers = false };
            _playerFilter.SetLayerMask(_playerLayers);
            _blockerFilter = new ContactFilter2D { useTriggers = false };
            _blockerFilter.SetLayerMask(_blockerLayers);
        }

        private void OnDisable()
        {
            CanSeePlayer = false;
            Closeness = 0f;
            Visibility = 0f;
            SeenPlayer = null;
        }

        private void OnValidate()
        {
            if (_bodyCollider == null) _bodyCollider = GetComponent<Collider2D>();
            if (_config == null) Debug.LogWarning($"{name}: EnemyConfig not assigned on VisionSensor.", this);
            if (_eye == null) Debug.LogWarning($"{name}: Eye not assigned on VisionSensor.", this);
        }

        private void OnDrawGizmosSelected()
        {
            if (_config == null || _eye == null) return;

            Vector2 eye = _eye.position;

            // In Edit Mode the facing is unknown (set by EnemyMotor in Play Mode), so draw both sides.
            if (Application.isPlaying)
            {
                Gizmos.color = CanSeePlayer ? Color.red : new Color(1f, 0.9f, 0f);
                DrawCone(eye, _motor.FacingDirection);
            }
            else
            {
                Gizmos.color = new Color(1f, 0.9f, 0f, 0.5f);
                DrawCone(eye, 1);
                DrawCone(eye, -1);
            }

            // Vertical tolerance band around the guard's feet: Karl's feet must be inside it to be seen.
            if (_bodyCollider != null)
            {
                float feetY = _bodyCollider.bounds.min.y;
                float tolerance = _config.VerticalTolerance;
                float halfWidth = _config.ViewDistance;
                Gizmos.color = new Color(0f, 0.8f, 1f, 0.6f);
                Gizmos.DrawLine(new Vector2(eye.x - halfWidth, feetY + tolerance), new Vector2(eye.x + halfWidth, feetY + tolerance));
                Gizmos.DrawLine(new Vector2(eye.x - halfWidth, feetY - tolerance), new Vector2(eye.x + halfWidth, feetY - tolerance));
            }

            // Sight line to Karl: red = seen, grey = checked but blocked / out of cone / other level.
            if (Application.isPlaying && _hasCheckedTarget)
            {
                Gizmos.color = CanSeePlayer ? Color.red : Color.grey;
                Gizmos.DrawLine(eye, _lastCheckedTarget);
            }
        }

        /// <summary>Look for Karl now. Updates <see cref="CanSeePlayer"/>, <see cref="LastSeenPosition"/> and
        /// <see cref="Closeness"/>.</summary>
        public void Scan()
        {
            CanSeePlayer = false;
            Closeness = 0f;
            Visibility = 0f;
            SeenPlayer = null;
            _hasCheckedTarget = false;
            if (!enabled) return;

            Vector2 eye = _eye.position;
            float viewDistance = _config.ViewDistance;
            int count = Physics2D.OverlapCircle(eye, viewDistance, _playerFilter, _playerHits);

            SightResult result = SightResult.NoPlayerInRange;
            for (int i = 0; i < count; i++)
            {
                result = CheckSight(_playerHits[i], eye, viewDistance, out Vector2 target, out float distance);
                if (result != SightResult.Seen) continue;

                CanSeePlayer = true;
                LastSeenPosition = target;
                Closeness = 1f - Mathf.Clamp01(distance / viewDistance);

                PlayerVisibility visibility = GetVisibility(_playerHits[i]);
                SeenPlayer = visibility;
                Visibility = visibility != null ? visibility.VisibilityFactor : 1f;

                break;
            }

            if (_debugLog) LogIfChanged(result);
        }

        private SightResult CheckSight(Collider2D playerCollider, Vector2 eye, float viewDistance, out Vector2 target,
            out float distance)
        {
            Bounds playerBounds = playerCollider.bounds;
            target = playerBounds.center;
            Vector2 toTarget = target - eye;
            distance = toTarget.magnitude;
            _lastCheckedTarget = target;
            _hasCheckedTarget = true;

            // 0. Inside a hiding spot: invisible, whatever else is true.
            PlayerVisibility visibility = GetVisibility(playerCollider);
            if (visibility != null && visibility.IsHidden) return SightResult.Hidden;

            // 1. Distance (overlap uses the collider's edge, so check the centre too).
            if (distance > viewDistance) return SightResult.TooFar;

            // 2. Same platform level: compare feet, not eyes, so a jump in front of the guard is still "same level"
            //    as long as it stays within the tolerance.
            if (Mathf.Abs(playerBounds.min.y - _bodyCollider.bounds.min.y) > _config.VerticalTolerance) return SightResult.OtherLevel;

            // 3. Inside the cone around the facing direction.
            Vector2 facing = new Vector2(_motor.FacingDirection, 0f);
            if (distance > 0.001f && Vector2.Angle(facing, toTarget) > _config.ViewAngle * 0.5f) return SightResult.OutsideCone;

            // 4. Nothing solid between the eye and Karl. Check his head first, then his middle: if either is in clear
            //    view he is seen, so a box lower than Karl does not hide him (he has to crouch behind it, Task 12).
            Vector2 head = new Vector2(playerBounds.center.x, playerBounds.max.y - HeadInset);
            if (HasLineOfSight(eye, head))
            {
                _lastCheckedTarget = head;
                return SightResult.Seen;
            }

            return HasLineOfSight(eye, target) ? SightResult.Seen : SightResult.Blocked;
        }

        private PlayerVisibility GetVisibility(Collider2D playerCollider)
        {
            if (playerCollider != _cachedPlayerCollider)
            {
                _cachedPlayerCollider = playerCollider;
                _cachedVisibility = playerCollider.GetComponentInParent<PlayerVisibility>();
            }

            return _cachedVisibility;
        }

        private bool HasLineOfSight(Vector2 eye, Vector2 point)
        {
            int count = Physics2D.Linecast(eye, point, _blockerFilter, _blockerHits);
            for (int i = 0; i < count; i++)
            {
                // One-way platforms (PlatformEffector2D) are thin ledges, not walls: never block sight. Seeing Karl on
                // another level is already prevented by the vertical tolerance check.
                Collider2D hit = _blockerHits[i].collider;
                if (hit.usedByEffector) continue;

                _blocker = hit;
                return false;
            }

            _blocker = null;
            return true;
        }

        private void LogIfChanged(SightResult result)
        {
            Collider2D blocker = result == SightResult.Blocked ? _blocker : null;
            if (result == _lastResult && blocker == _lastBlocker) return;

            _lastResult = result;
            _lastBlocker = blocker;
            if (blocker != null)
                Debug.Log($"{name} vision: Blocked by '{blocker.name}' (layer {LayerMask.LayerToName(blocker.gameObject.layer)}).", blocker);
            else
                Debug.Log($"{name} vision: {result}", this);
        }

        private void DrawCone(Vector2 eye, int facing)
        {
            float distance = _config.ViewDistance;
            float halfAngle = _config.ViewAngle * 0.5f;
            Vector2 forward = new Vector2(facing, 0f);

            Vector2 previous = eye + Rotate(forward, -halfAngle) * distance;
            Gizmos.DrawLine(eye, previous);
            for (int i = 1; i <= GizmoArcSegments; i++)
            {
                float angle = Mathf.Lerp(-halfAngle, halfAngle, i / (float)GizmoArcSegments);
                Vector2 point = eye + Rotate(forward, angle) * distance;
                Gizmos.DrawLine(previous, point);
                previous = point;
            }

            Gizmos.DrawLine(eye, previous);
        }

        private static Vector2 Rotate(Vector2 vector, float degrees)
        {
            float radians = degrees * Mathf.Deg2Rad;
            float sin = Mathf.Sin(radians);
            float cos = Mathf.Cos(radians);
            return new Vector2(vector.x * cos - vector.y * sin, vector.x * sin + vector.y * cos);
        }
    }
}
