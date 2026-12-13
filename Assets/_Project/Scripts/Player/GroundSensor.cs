using UnityEngine;

namespace EyesOfTheState.Player
{
    /// <summary>
    /// Box-casts a thin box down from the bottom of the collider against the ground layers each physics step.
    /// The box is narrower than the collider so touching a wall from the side never counts as ground.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(-50)] // run before PlayerMotor so it reads this step's result
    public sealed class GroundSensor : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The body collider whose bottom edge is checked (Karl's CapsuleCollider2D).")]
        [SerializeField] private Collider2D _bodyCollider;

        [Header("Detection")]
        [Tooltip("Layers that count as standing ground (Ground, and the one-way platform layer if it differs).")]
        [SerializeField] private LayerMask _groundLayers;

        [Tooltip("Box width as a fraction of the collider width. Below 1 so walls beside Karl are ignored.")]
        [SerializeField, Range(0.1f, 1f)] private float _widthFactor = 0.9f;

        [Tooltip("Height of the cast box in units.")]
        [SerializeField, Min(0.01f)] private float _boxHeight = 0.05f;

        [Tooltip("How far below the collider the ground can be and still count, in units.")]
        [SerializeField, Min(0.001f)] private float _castDistance = 0.05f;

        private readonly RaycastHit2D[] _hits = new RaycastHit2D[4];
        private ContactFilter2D _filter;

        public bool IsGrounded { get; private set; }

        /// <summary>Velocity of the moving ground underneath (a kinematic platform, door or machine), zero on static
        /// ground. <see cref="PlayerMotor"/> adds it so Karl rides moving platforms.</summary>
        public Vector2 GroundVelocity { get; private set; }

        private void Awake()
        {
            if (_bodyCollider == null)
            {
                Debug.LogError($"{nameof(GroundSensor)} on '{name}': Body Collider not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _filter = new ContactFilter2D { useTriggers = false };
            _filter.SetLayerMask(_groundLayers);
        }

        private void FixedUpdate()
        {
            GetBox(out Vector2 origin, out Vector2 size);
            int count = Physics2D.BoxCast(origin, size, 0f, Vector2.down, _filter, _hits, _castDistance);
            IsGrounded = count > 0;
            GroundVelocity = GetGroundVelocity(count);
        }

        private void OnValidate()
        {
            if (_bodyCollider == null) _bodyCollider = GetComponent<Collider2D>();
            if (_groundLayers.value == 0) Debug.LogWarning($"{name}: GroundSensor has no Ground Layers set.", this);
        }

        private void OnDrawGizmos()
        {
            if (_bodyCollider == null) return;

            GetBox(out Vector2 origin, out Vector2 size);
            Gizmos.color = IsGrounded ? Color.green : Color.red;

            // Draw the full swept area: start box plus cast distance.
            Vector2 sweptCenter = origin + Vector2.down * (_castDistance * 0.5f);
            Gizmos.DrawWireCube(sweptCenter, new Vector2(size.x, size.y + _castDistance));
        }

        private Vector2 GetGroundVelocity(int hitCount)
        {
            // Only kinematic bodies carry Karl. Dynamic bodies (boxes) are frozen while parked anyway.
            for (int i = 0; i < hitCount; i++)
            {
                Rigidbody2D body = _hits[i].rigidbody;
                if (body != null && body.bodyType == RigidbodyType2D.Kinematic) return body.linearVelocity;
            }

            return Vector2.zero;
        }

        private void GetBox(out Vector2 origin, out Vector2 size)
        {
            Bounds bounds = _bodyCollider.bounds;
            size = new Vector2(bounds.size.x * _widthFactor, _boxHeight);
            origin = new Vector2(bounds.center.x, bounds.min.y + _boxHeight * 0.5f);
        }
    }
}
