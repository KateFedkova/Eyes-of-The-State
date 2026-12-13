using EyesOfTheState.Input;
using UnityEngine;

namespace EyesOfTheState.Player
{
    /// <summary>
    /// Crouching: while Crouch (Left Ctrl) is held on the ground in Normal mode, Karl's collider shrinks to
    /// <see cref="PlayerMovementConfig.CrouchHeight"/> with his feet staying in place. He then moves at crouch speed and
    /// can't run or jump (<see cref="PlayerController"/> decides that). He only stands up when nothing solid is above
    /// his head, so releasing Ctrl inside a low gap keeps him crouched until he is out.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(PlayerController), typeof(PlayerMotor))]
    public sealed class PlayerCrouch : MonoBehaviour
    {
        private const float CeilingSkin = 0.02f; // keeps the head-room check from touching the ground he stands on
        private const float CeilingWidthFactor = 0.9f; // narrower than Karl, so walls beside him don't count

        [Header("References")]
        [SerializeField] private PlayerMovementConfig _config;
        [SerializeField] private PlayerInputReader _input;

        [Tooltip("Karl's CapsuleCollider2D on this object. Its size in the prefab is the standing size.")]
        [SerializeField] private CapsuleCollider2D _bodyCollider;

        [Header("Head room")]
        [Tooltip("Layers that stop Karl from standing up (Ground, Pushable). One-way platforms are ignored.")]
        [SerializeField] private LayerMask _ceilingLayers;

        [Header("Debug")]
        [Tooltip("Log crouch / stand up, and when standing up is blocked, to the Console.")]
        [SerializeField] private bool _debugLog;

        private readonly Collider2D[] _ceilingHits = new Collider2D[4];
        private PlayerController _controller;
        private PlayerMotor _motor;
        private ContactFilter2D _ceilingFilter;
        private Vector2 _standSize;
        private Vector2 _standOffset;
        private bool _crouchHeld;
        private bool _wasBlocked;

        private void Awake()
        {
            _controller = GetComponent<PlayerController>();
            _motor = GetComponent<PlayerMotor>();

            if (_config == null || _input == null || _bodyCollider == null)
            {
                Debug.LogError($"{nameof(PlayerCrouch)} on '{name}': Config, Input or Body Collider not assigned. Disabled.",
                    this);
                enabled = false;
                return;
            }

            _standSize = _bodyCollider.size;
            _standOffset = _bodyCollider.offset;
            _ceilingFilter = new ContactFilter2D { useTriggers = false };
            _ceilingFilter.SetLayerMask(_ceilingLayers);
        }

        private void Update()
        {
            _crouchHeld = _input.CrouchHeld;
        }

        private void FixedUpdate()
        {
            bool isCrouching = _controller.IsCrouching;

            // Start crouching only on the ground; once crouched, stay crouched (e.g. walking off a ledge).
            bool wantsCrouch = _controller.CanCrouch && _crouchHeld && (isCrouching || _motor.IsGrounded);

            if (wantsCrouch && !isCrouching) SetCrouching(true);
            else if (!wantsCrouch && isCrouching) TryStandUp();
        }

        private void OnDisable()
        {
            // Never leave Karl stuck small if the component is switched off.
            if (_controller != null && _controller.IsCrouching) SetCrouching(false);
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: PlayerMovementConfig not assigned on PlayerCrouch.", this);
            if (_input == null) _input = GetComponent<PlayerInputReader>();
            if (_bodyCollider == null) _bodyCollider = GetComponent<CapsuleCollider2D>();
            if (_ceilingLayers.value == 0) Debug.LogWarning($"{name}: PlayerCrouch has no Ceiling Layers set.", this);
        }

        private void OnDrawGizmosSelected()
        {
            if (!Application.isPlaying || _controller == null || !_controller.IsCrouching) return;

            GetHeadRoomBox(out Vector2 center, out Vector2 size);
            Gizmos.color = _wasBlocked ? Color.red : Color.green;
            Gizmos.DrawWireCube(center, size);
        }

        private void TryStandUp()
        {
            bool isBlocked = IsHeadRoomBlocked();
            if (_debugLog && isBlocked && !_wasBlocked) Debug.Log("[PlayerCrouch] No room to stand up.", this);
            _wasBlocked = isBlocked;

            if (!isBlocked) SetCrouching(false);
        }

        private void SetCrouching(bool crouch)
        {
            if (crouch)
            {
                float height = Mathf.Min(_config.CrouchHeight, _standSize.y);
                // Shrink from the top: move the centre down by half the lost height so the feet don't move.
                _bodyCollider.size = new Vector2(_standSize.x, height);
                _bodyCollider.offset = new Vector2(_standOffset.x, _standOffset.y - (_standSize.y - height) * 0.5f);
            }
            else
            {
                _bodyCollider.size = _standSize;
                _bodyCollider.offset = _standOffset;
                _wasBlocked = false;
            }

            _controller.SetCrouching(crouch);
            if (_debugLog) Debug.Log($"[PlayerCrouch] {(crouch ? "Crouch" : "Stand up")}", this);
        }

        private bool IsHeadRoomBlocked()
        {
            GetHeadRoomBox(out Vector2 center, out Vector2 size);
            int count = Physics2D.OverlapBox(center, size, 0f, _ceilingFilter, _ceilingHits);
            for (int i = 0; i < count; i++)
            {
                Collider2D hit = _ceilingHits[i];
                if (hit == _bodyCollider || hit.usedByEffector) continue; // one-way platforms let him stand through
                return true;
            }

            return false;
        }

        /// <summary>The space between the crouched head and the standing head.</summary>
        private void GetHeadRoomBox(out Vector2 center, out Vector2 size)
        {
            Bounds bounds = _bodyCollider.bounds;
            float feetY = bounds.min.y;
            float crouchTop = bounds.max.y;
            float standTop = feetY + _standSize.y * transform.lossyScale.y;

            size = new Vector2(bounds.size.x * CeilingWidthFactor, Mathf.Max(0.01f, standTop - crouchTop - CeilingSkin));
            center = new Vector2(bounds.center.x, crouchTop + CeilingSkin + size.y * 0.5f);
        }
    }
}
