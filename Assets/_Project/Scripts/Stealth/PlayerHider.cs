using EyesOfTheState.Interaction;
using EyesOfTheState.Player;
using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// Karl's side of hiding. <see cref="HidingSpot"/> calls <see cref="Enter"/> / <see cref="Exit"/>. While hidden
    /// Karl is in <see cref="PlayerMode.Hiding"/> (no moving, jumping or turning), stands at the spot's hide point and
    /// is invisible to guards (<see cref="PlayerVisibility.IsHidden"/>). He can only hide on the ground, in Normal mode,
    /// and while no Alerted guard ("!") can see him. A merely suspicious guard ("?") doesn't stop him.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerHider : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PlayerController _controller;
        [SerializeField] private PlayerMotor _motor;
        [SerializeField] private PlayerVisibility _visibility;
        [SerializeField] private PlayerInteractor _interactor;

        [Tooltip("Karl's body collider (CapsuleCollider2D). Its bottom is placed on the hide point.")]
        [SerializeField] private Collider2D _bodyCollider;

        [Header("Debug")]
        [Tooltip("Log entering / leaving hiding spots and why hiding is refused.")]
        [SerializeField] private bool _debugLog;

        private Rigidbody2D _rigidbody;
        private string _lastRefusal;

        public HidingSpot CurrentSpot { get; private set; }

        public bool IsHiding => !ReferenceEquals(CurrentSpot, null);

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();

            if (_controller == null || _motor == null || _visibility == null || _interactor == null || _bodyCollider == null)
            {
                Debug.LogError($"{nameof(PlayerHider)} on '{name}': a reference is not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_controller != null) _controller.ModeChanged += OnModeChanged;
        }

        private void OnDisable()
        {
            Exit();
            if (_controller != null) _controller.ModeChanged -= OnModeChanged;
        }

        private void OnValidate()
        {
            if (_controller == null) _controller = GetComponent<PlayerController>();
            if (_motor == null) _motor = GetComponent<PlayerMotor>();
            if (_visibility == null) _visibility = GetComponent<PlayerVisibility>();
            if (_interactor == null) _interactor = GetComponent<PlayerInteractor>();
            if (_bodyCollider == null) _bodyCollider = GetComponent<Collider2D>();
        }

        /// <summary>True if Karl may step into a hiding spot right now.</summary>
        public bool CanHide()
        {
            string refusal = GetRefusal();
            if (_debugLog && refusal != _lastRefusal && refusal != null)
                Debug.Log($"[PlayerHider] Can't hide: {refusal}", this);
            _lastRefusal = refusal;

            return refusal == null;
        }

        public void Enter(HidingSpot spot, Collider2D spotCollider)
        {
            if (spot == null || IsHiding || !CanHide()) return;

            CurrentSpot = spot;

            // Stand Karl's feet on the hide point. Setting Rigidbody2D.position (not the transform) is a teleport
            // the physics engine knows about.
            float feetOffset = _rigidbody.position.y - _bodyCollider.bounds.min.y;
            _rigidbody.position = (Vector2)spot.HidePoint + new Vector2(0f, feetOffset);
            _rigidbody.linearVelocity = Vector2.zero;

            _visibility.SetHidden(true);
            _interactor.LockTarget(spot, spotCollider); // keeps "[E] Leave" shown while inside
            spot.SetOccupied(true);
            _controller.SetMode(PlayerMode.Hiding);

            if (_debugLog) Debug.Log($"[PlayerHider] Hiding in {spot.name}", this);
        }

        public void Exit()
        {
            if (!IsHiding) return;

            // Clear first: SetMode below raises ModeChanged, which calls back into Exit.
            HidingSpot spot = CurrentSpot;
            CurrentSpot = null;

            if (spot != null) spot.SetOccupied(false);
            _visibility.SetHidden(false);
            _interactor.UnlockTarget();
            if (_controller.CurrentMode == PlayerMode.Hiding) _controller.SetMode(PlayerMode.Normal);

            if (_debugLog) Debug.Log("[PlayerHider] Left the hiding spot", this);
        }

        private string GetRefusal()
        {
            if (!enabled) return "PlayerHider disabled";
            if (IsHiding) return "already hiding";
            if (_controller.CurrentMode != PlayerMode.Normal) return $"mode is {_controller.CurrentMode}";
            if (!_motor.IsGrounded) return "not on the ground";
            if (_visibility.IsSeenByAlertedGuard) return "an alerted guard can see Karl";
            return null;
        }

        private void OnModeChanged(PlayerMode mode)
        {
            // Something else (caught, respawn) took Karl out of Hiding: clean up.
            if (mode != PlayerMode.Hiding) Exit();
        }
    }
}
