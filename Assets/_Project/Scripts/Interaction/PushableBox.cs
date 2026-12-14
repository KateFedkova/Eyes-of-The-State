using System;
using EyesOfTheState.Core;
using EyesOfTheState.Player;
using UnityEngine;

namespace EyesOfTheState.Interaction
{
    /// <summary>
    /// A heavy box Karl can grab with Interact and then push or pull (<see cref="PlayerPusher"/> moves it).
    /// While nobody holds it, its X position is frozen so Karl can't nudge it by walking into it and can stand on it
    /// safely as a step. It still falls with gravity. Raises <see cref="Impacted"/> on hard collisions, which will
    /// emit <c>NoiseType.ObjectImpact</c> noise in Task 12.
    /// On respawn it goes back to where it was at the last checkpoint (<see cref="IResettable"/>).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PushableBox : MonoBehaviour, IInteractable, IResettable
    {
        private const RigidbodyConstraints2D ParkedConstraints =
            RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;

        private const RigidbodyConstraints2D HeldConstraints = RigidbodyConstraints2D.FreezeRotation;

        [Header("References")]
        [SerializeField] private PushConfig _config;

        [Tooltip("The solid BoxCollider2D on this object (not the Interactable trigger on the child).")]
        [SerializeField] private Collider2D _bodyCollider;

        [Tooltip("GroundSensor on this object. Its Ground Layers must NOT include Pushable, or it detects itself.")]
        [SerializeField] private GroundSensor _groundSensor;

        [Header("Prompt")]
        [SerializeField] private string _grabPrompt = "Grab";
        [SerializeField] private string _releasePrompt = "Release";

        [Header("Debug")]
        [Tooltip("Log grab/release and impacts to the Console. Turn off before committing.")]
        [SerializeField] private bool _debugLog;

        private Rigidbody2D _rigidbody;
        private Vector2 _savedPosition;

        /// <summary>Raised when the box hits something faster than <see cref="PushConfig.ImpactSpeed"/>,
        /// with the impact speed. Task 12 turns this into noise.</summary>
        public event Action<float> Impacted;

        public bool IsHeld { get; private set; }

        public bool IsGrounded => _groundSensor.IsGrounded;

        public Collider2D BodyCollider => _bodyCollider;

        public string PromptText => IsHeld ? _releasePrompt : _grabPrompt;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody2D>();

            if (_config == null || _bodyCollider == null || _groundSensor == null)
            {
                Debug.LogError($"{nameof(PushableBox)} on '{name}': Config, Body Collider or Ground Sensor " +
                               "not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _rigidbody.constraints = ParkedConstraints;
        }

        private void OnEnable()
        {
            ResettableRegistry.Register(this);
        }

        private void Start()
        {
            SaveState(); // first snapshot: respawning before any checkpoint puts the box back where it was placed
        }

        private void OnDisable()
        {
            ResettableRegistry.Unregister(this);
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: PushConfig not assigned.", this);
            if (_bodyCollider == null) _bodyCollider = GetComponent<Collider2D>();
            if (_groundSensor == null) _groundSensor = GetComponent<GroundSensor>();
        }

        private void OnDrawGizmosSelected()
        {
            if (_bodyCollider == null) return;

            Gizmos.color = IsHeld ? Color.cyan : Color.gray;
            Bounds bounds = _bodyCollider.bounds;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }

        private void OnCollisionEnter2D(Collision2D collision)
        {
            if (!enabled) return;

            float speed = collision.relativeVelocity.magnitude;
            if (speed < _config.ImpactSpeed) return;

            if (_debugLog) Debug.Log($"[PushableBox] {name} impact at {speed:F1} u/s with {collision.collider.name}", this);
            Impacted?.Invoke(speed);
        }

        public bool CanInteract(PlayerInteractor interactor)
        {
            if (!enabled) return false;
            if (IsHeld) return true; // always allow letting go

            PlayerPusher pusher = interactor.Pusher;
            return pusher != null && pusher.CanGrab(this);
        }

        public void Interact(PlayerInteractor interactor)
        {
            PlayerPusher pusher = interactor.Pusher;
            if (pusher == null) return;

            if (IsHeld) pusher.Release();
            else pusher.Grab(this);
        }

        /// <summary>Called by <see cref="PlayerPusher"/> only. Unfreezes X while held, freezes it again on release.</summary>
        public void SetHeld(bool isHeld)
        {
            IsHeld = isHeld;
            _rigidbody.constraints = isHeld ? HeldConstraints : ParkedConstraints;
            if (!isHeld) _rigidbody.linearVelocityX = 0f;

            if (_debugLog) Debug.Log($"[PushableBox] {name} {(isHeld ? "grabbed" : "released")}", this);
        }

        public void SaveState()
        {
            _savedPosition = _rigidbody.position;
        }

        public void ResetState()
        {
            // Karl let go already: respawn puts him in Disabled mode, which makes the PlayerPusher release.
            _rigidbody.linearVelocity = Vector2.zero;
            _rigidbody.position = _savedPosition;
            transform.position = new Vector3(_savedPosition.x, _savedPosition.y, transform.position.z);
            if (!IsHeld) _rigidbody.constraints = ParkedConstraints;
        }

        /// <summary>Called by <see cref="PlayerPusher"/> in FixedUpdate so the box moves exactly with Karl.</summary>
        public void MatchVelocityX(float velocityX)
        {
            _rigidbody.linearVelocityX = velocityX;
        }
    }
}
