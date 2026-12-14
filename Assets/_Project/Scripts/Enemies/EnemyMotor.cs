using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// Moves a guard left or right on a dynamic Rigidbody2D and looks ahead for ledges and walls. States only say
    /// "move this way" or "stop"; the motor refuses to walk off a ledge or into a wall, so a guard can never fall
    /// even if a state asks it to.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class EnemyMotor : MonoBehaviour
    {
        private const float GroundBoxHeight = 0.05f;
        private const float GroundBoxWidthFactor = 0.9f; // narrower than the body so walls beside it don't count
        private const float GroundCastDistance = 0.05f;
        private const float RayStartLift = 0.1f; // ledge ray starts a bit above the feet so it never starts inside the floor

        [Header("References")]
        [SerializeField] private EnemyConfig _config;

        [Tooltip("The guard's body collider (CapsuleCollider2D on the root).")]
        [SerializeField] private Collider2D _bodyCollider;

        [Header("Layers")]
        [Tooltip("Layers the guard can stand on (Ground, Pushable). Missing ground ahead = ledge.")]
        [SerializeField] private LayerMask _groundLayers;

        [Tooltip("Layers that stop the guard when directly in front (Ground, Pushable).")]
        [SerializeField] private LayerMask _wallLayers;

        [Header("Start")]
        [SerializeField] private bool _startFacingRight = true;

        private readonly RaycastHit2D[] _hits = new RaycastHit2D[4];
        private Rigidbody2D _rigidbody;
        private ContactFilter2D _groundFilter;
        private ContactFilter2D _wallFilter;
        private int _moveDirection;
        private float _moveSpeed;
        private int _checkedDirection; // facing the ledge/wall checks were last run for
        private Vector2 _startPosition;

        /// <summary>+1 right, −1 left.</summary>
        public int FacingDirection { get; private set; }

        public bool IsGrounded { get; private set; }
        public bool IsLedgeAhead { get; private set; }
        public bool IsWallAhead { get; private set; }

        /// <summary>True when walking on in <see cref="FacingDirection"/> would fall off a ledge or hit a wall.</summary>
        public bool IsBlockedAhead => IsLedgeAhead || IsWallAhead;

        /// <summary>
        /// True if the last physics step found a ledge or wall in <paramref name="direction"/>. Right after a turn the
        /// checks still describe the old side, so this stays false until they have run for the new side.
        /// </summary>
        public bool IsBlocked(int direction) => direction == _checkedDirection && IsBlockedAhead;

        public Vector2 Position => _rigidbody.position;
        public Vector2 Velocity => _rigidbody.linearVelocity;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();

            if (_config == null || _bodyCollider == null)
            {
                Debug.LogError($"{nameof(EnemyMotor)} on '{name}': Config or Body Collider not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _groundFilter = new ContactFilter2D { useTriggers = false };
            _groundFilter.SetLayerMask(_groundLayers);
            _wallFilter = new ContactFilter2D { useTriggers = false };
            _wallFilter.SetLayerMask(_wallLayers);

            FacingDirection = _startFacingRight ? 1 : -1;
            _startPosition = _rigidbody.position;
        }

        private void FixedUpdate()
        {
            UpdateChecks();

            float targetSpeed = _moveDirection * _moveSpeed;
            if (_moveDirection != 0 && IsBlockedAhead) targetSpeed = 0f;

            Vector2 velocity = _rigidbody.linearVelocity;
            velocity.x = Mathf.MoveTowards(velocity.x, targetSpeed, _config.Acceleration * Time.fixedDeltaTime);
            _rigidbody.linearVelocity = velocity;
        }

        private void OnDisable()
        {
            Stop();
        }

        private void OnValidate()
        {
            if (_bodyCollider == null) _bodyCollider = GetComponent<Collider2D>();
            if (_config == null) Debug.LogWarning($"{name}: EnemyConfig not assigned on EnemyMotor.", this);
        }

        private void OnDrawGizmosSelected()
        {
            if (_bodyCollider == null || _config == null) return;

            int facing = Application.isPlaying ? FacingDirection : (_startFacingRight ? 1 : -1);
            Bounds bounds = _bodyCollider.bounds;

            GetLedgeRay(bounds, facing, out Vector2 ledgeOrigin, out float ledgeLength);
            Gizmos.color = IsLedgeAhead ? Color.red : Color.green;
            Gizmos.DrawLine(ledgeOrigin, ledgeOrigin + Vector2.down * ledgeLength);

            GetWallRay(bounds, facing, out Vector2 wallOrigin);
            Gizmos.color = IsWallAhead ? Color.red : Color.green;
            Gizmos.DrawLine(wallOrigin, wallOrigin + Vector2.right * (facing * _config.WallCheckDistance));
        }

        /// <summary>Walk in a direction (−1 or +1) at the given speed. Also turns the guard to face it.</summary>
        public void Move(int direction, float speed)
        {
            direction = direction >= 0 ? 1 : -1;
            FacingDirection = direction;
            _moveDirection = direction;
            _moveSpeed = speed;
        }

        /// <summary>Slow down to a stop (using the config's acceleration).</summary>
        public void Stop()
        {
            _moveDirection = 0;
            _moveSpeed = 0f;
        }

        /// <summary>Back to where the guard was placed, facing his start direction, standing still (respawn).</summary>
        public void ResetToStart()
        {
            Stop();
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.position = _startPosition;
            transform.position = new Vector3(_startPosition.x, _startPosition.y, transform.position.z);
            FacingDirection = _startFacingRight ? 1 : -1;
            _checkedDirection = 0; // old ledge/wall results describe the old spot
            IsLedgeAhead = false;
            IsWallAhead = false;
        }

        /// <summary>Turn without walking.</summary>
        public void Face(int direction)
        {
            if (direction != 0) FacingDirection = direction > 0 ? 1 : -1;
        }

        private void UpdateChecks()
        {
            Bounds bounds = _bodyCollider.bounds;
            _checkedDirection = FacingDirection;

            Vector2 groundOrigin = new Vector2(bounds.center.x, bounds.min.y + GroundBoxHeight * 0.5f);
            Vector2 groundSize = new Vector2(bounds.size.x * GroundBoxWidthFactor, GroundBoxHeight);
            IsGrounded = Physics2D.BoxCast(groundOrigin, groundSize, 0f, Vector2.down, _groundFilter, _hits,
                GroundCastDistance) > 0;

            // In the air nothing is "ahead"; the guard just falls and lands.
            if (!IsGrounded)
            {
                IsLedgeAhead = false;
                IsWallAhead = false;
                return;
            }

            GetLedgeRay(bounds, FacingDirection, out Vector2 ledgeOrigin, out float ledgeLength);
            IsLedgeAhead = Physics2D.Raycast(ledgeOrigin, Vector2.down, _groundFilter, _hits, ledgeLength) == 0;

            GetWallRay(bounds, FacingDirection, out Vector2 wallOrigin);
            IsWallAhead = Physics2D.Raycast(wallOrigin, Vector2.right * FacingDirection, _wallFilter, _hits,
                _config.WallCheckDistance) > 0;
        }

        private void GetLedgeRay(Bounds bounds, int facing, out Vector2 origin, out float length)
        {
            float x = bounds.center.x + facing * (bounds.extents.x + _config.LedgeCheckAhead);
            origin = new Vector2(x, bounds.min.y + RayStartLift);
            length = RayStartLift + _config.LedgeCheckDepth;
        }

        private static void GetWallRay(Bounds bounds, int facing, out Vector2 origin)
        {
            // Knee height: low walls and boxes block, one-way platforms overhead don't.
            origin = new Vector2(bounds.center.x + facing * bounds.extents.x, bounds.min.y + bounds.size.y * 0.25f);
        }
    }
}
