using EyesOfTheState.Player;
using UnityEngine;

namespace EyesOfTheState.Interaction
{
    /// <summary>
    /// Lets Karl grab, push, pull and release a <see cref="PushableBox"/>. While holding, Karl is in
    /// <see cref="PlayerMode.Pushing"/> (slower, no jump, no run, facing locked) and the box copies his horizontal
    /// velocity every physics step. Lets go automatically when Karl or the box leaves the ground or they drift apart.
    /// </summary>
    [DisallowMultipleComponent]
    [DefaultExecutionOrder(10)] // after PlayerMotor, so the box copies the velocity Karl gets this step
    public sealed class PlayerPusher : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private PushConfig _config;
        [SerializeField] private PlayerController _controller;
        [SerializeField] private PlayerMotor _motor;
        [SerializeField] private PlayerInteractor _interactor;

        [Tooltip("Karl's body collider (CapsuleCollider2D), used to measure the gap to the box and the feet height.")]
        [SerializeField] private Collider2D _bodyCollider;

        [Header("Debug")]
        [Tooltip("Log grab and release (with the reason) to the Console. Turn off before committing.")]
        [SerializeField] private bool _debugLog;

        private float _playerAirTimer;
        private float _boxAirTimer;

        public PushableBox HeldBox { get; private set; }

        public bool IsHolding => !ReferenceEquals(HeldBox, null);

        private void Awake()
        {
            if (_config == null || _controller == null || _motor == null || _interactor == null || _bodyCollider == null)
            {
                Debug.LogError($"{nameof(PlayerPusher)} on '{name}': a reference is not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_controller != null) _controller.ModeChanged += OnModeChanged;
        }

        private void FixedUpdate()
        {
            // ReferenceEquals: a destroyed box is "== null" in Unity but must still be released.
            if (ReferenceEquals(HeldBox, null)) return;

            if (ShouldRelease(out string reason))
            {
                if (_debugLog) Debug.Log($"[PlayerPusher] Auto release: {reason}", this);
                Release();
                return;
            }

            HeldBox.MatchVelocityX(_motor.Velocity.x);
        }

        private void OnDisable()
        {
            Release();
            if (_controller != null) _controller.ModeChanged -= OnModeChanged;
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: PushConfig not assigned.", this);
            if (_controller == null) _controller = GetComponent<PlayerController>();
            if (_motor == null) _motor = GetComponent<PlayerMotor>();
            if (_interactor == null) _interactor = GetComponent<PlayerInteractor>();
            if (_bodyCollider == null) _bodyCollider = GetComponent<Collider2D>();
        }

        private void OnDrawGizmos()
        {
            if (HeldBox == null || _bodyCollider == null) return;

            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(_bodyCollider.bounds.center, HeldBox.BodyCollider.bounds.center);
        }

        /// <summary>True if Karl is standing next to the box on the same floor level and both are grounded.</summary>
        public bool CanGrab(PushableBox box)
        {
            if (!enabled || box == null || IsHolding) return false;
            if (_controller.CurrentMode != PlayerMode.Normal) return false;
            if (!_motor.IsGrounded || !box.IsGrounded) return false;

            float heightDifference = Mathf.Abs(_bodyCollider.bounds.min.y - box.BodyCollider.bounds.min.y);
            if (heightDifference > _config.MaxGrabHeightDifference) return false;

            return GetGap(box) <= _config.MaxGrabGap;
        }

        public void Grab(PushableBox box)
        {
            if (!CanGrab(box)) return;

            HeldBox = box;
            _playerAirTimer = 0f;
            _boxAirTimer = 0f;

            box.SetHeld(true);
            _motor.FaceTowards(box.BodyCollider.bounds.center.x);
            _motor.SpeedMultiplier = _config.PushSpeedMultiplier;
            _interactor.LockTarget(box, box.BodyCollider);
            _controller.SetMode(PlayerMode.Pushing);

            if (_debugLog) Debug.Log($"[PlayerPusher] Grabbed {box.name}", this);
        }

        public void Release()
        {
            if (ReferenceEquals(HeldBox, null)) return;

            // Clear first: SetMode below raises ModeChanged, which calls back into Release.
            PushableBox box = HeldBox;
            HeldBox = null;

            if (box != null) box.SetHeld(false);
            _motor.SpeedMultiplier = 1f;
            _interactor.UnlockTarget();
            if (_controller.CurrentMode == PlayerMode.Pushing) _controller.SetMode(PlayerMode.Normal);

            if (_debugLog) Debug.Log($"[PlayerPusher] Released {box.name}", this);
        }

        private bool ShouldRelease(out string reason)
        {
            if (HeldBox == null || !HeldBox.isActiveAndEnabled)
            {
                reason = "box destroyed or disabled";
                return true;
            }

            float dt = Time.fixedDeltaTime;
            _playerAirTimer = _motor.IsGrounded ? 0f : _playerAirTimer + dt;
            _boxAirTimer = HeldBox.IsGrounded ? 0f : _boxAirTimer + dt;

            if (_playerAirTimer > _config.UngroundedReleaseDelay)
            {
                reason = "Karl left the ground";
                return true;
            }

            if (_boxAirTimer > _config.UngroundedReleaseDelay)
            {
                reason = "box left the ground";
                return true;
            }

            if (GetGap(HeldBox) > _config.ReleaseGap)
            {
                reason = "box too far away";
                return true;
            }

            reason = null;
            return false;
        }

        /// <summary>Shortest distance between Karl's and the box's colliders (negative if they overlap).</summary>
        private float GetGap(PushableBox box)
        {
            return Physics2D.Distance(_bodyCollider, box.BodyCollider).distance;
        }

        private void OnModeChanged(PlayerMode mode)
        {
            // Something else took Karl out of Pushing (caught, respawn...): let go of the box cleanly.
            if (mode != PlayerMode.Pushing) Release();
        }
    }
}
