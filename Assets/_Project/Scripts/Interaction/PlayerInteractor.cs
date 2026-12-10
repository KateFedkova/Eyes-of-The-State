using System;
using System.Collections.Generic;
using EyesOfTheState.Input;
using EyesOfTheState.Player;
using UnityEngine;

namespace EyesOfTheState.Interaction
{
    /// <summary>
    /// Finds the closest usable <see cref="IInteractable"/> around Karl every frame, announces it through
    /// <see cref="TargetChanged"/> (for the prompt UI) and uses it when Interact is pressed.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerInteractor : MonoBehaviour
    {
        private const int MaxResults = 16;

        [Header("References")]
        [SerializeField] private InteractionConfig _config;
        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private PlayerController _controller;

        [Tooltip("Optional. Needed for Karl to grab boxes.")]
        [SerializeField] private PlayerPusher _pusher;

        [Header("Detection")]
        [Tooltip("Layers scanned for interactables. Normally only Interactable.")]
        [SerializeField] private LayerMask _interactableLayers;

        [Header("Debug")]
        [Tooltip("Log target changes and interactions to the Console. Turn off before committing.")]
        [SerializeField] private bool _debugLog;

        private readonly List<Collider2D> _results = new(MaxResults);

        // Interactables usually sit on the collider's GameObject or a parent. Caching the lookup keeps
        // GetComponentInParent out of the per-frame scan.
        private readonly Dictionary<Collider2D, IInteractable> _lookup = new();

        private ContactFilter2D _filter;
        private bool _isTargetLocked;

        /// <summary>Raised when the closest usable interactable changes. Null means "nothing in reach".</summary>
        public event Action<IInteractable> TargetChanged;

        public IInteractable CurrentTarget { get; private set; }

        /// <summary>The collider through which <see cref="CurrentTarget"/> was found (prompt placement).</summary>
        public Collider2D CurrentTargetCollider { get; private set; }

        /// <summary>Lets interactables change Karl's mode (e.g. Pushing, Hiding).</summary>
        public PlayerController Controller => _controller;

        /// <summary>Karl's box handler, or null if this interactor can't push.</summary>
        public PlayerPusher Pusher => _pusher;

        private Vector2 ScanOrigin => (Vector2)transform.position + _config.Offset;

        private void Awake()
        {
            _filter = new ContactFilter2D { useTriggers = true };
            _filter.SetLayerMask(_interactableLayers);
        }

        private void OnEnable() => _input.InteractPressed += OnInteractPressed;

        private void Update()
        {
            // A locked target (the box Karl is holding) stays selected until UnlockTarget, wherever it is.
            if (_isTargetLocked) return;

            FindClosestTarget(out IInteractable target, out Collider2D targetCollider);
            SetTarget(target, targetCollider);
        }

        private void OnDisable()
        {
            _input.InteractPressed -= OnInteractPressed;
            _isTargetLocked = false;
            SetTarget(null, null);
            _lookup.Clear();
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: InteractionConfig not assigned.", this);
            if (_input == null) Debug.LogWarning($"{name}: PlayerInputReader not assigned.", this);
            if (_controller == null) Debug.LogWarning($"{name}: PlayerController not assigned.", this);
            if (_interactableLayers == 0) Debug.LogWarning($"{name}: Interactable Layers is empty.", this);
        }

        private void OnDrawGizmosSelected()
        {
            if (_config == null) return;

            Vector2 origin = (Vector2)transform.position + _config.Offset;
            Gizmos.color = CurrentTarget != null ? Color.green : Color.yellow;
            Gizmos.DrawWireSphere(origin, _config.Radius);

            if (CurrentTargetCollider != null)
            {
                Gizmos.DrawLine(origin, CurrentTargetCollider.bounds.center);
            }
        }

        /// <summary>Keeps <paramref name="target"/> selected (and its prompt shown) regardless of distance, e.g. the
        /// box Karl is holding so "[E] Release" stays on it. Call <see cref="UnlockTarget"/> to scan again.</summary>
        public void LockTarget(IInteractable target, Collider2D targetCollider)
        {
            _isTargetLocked = true;
            SetTarget(target, targetCollider);
        }

        public void UnlockTarget()
        {
            _isTargetLocked = false;
        }

        private void FindClosestTarget(out IInteractable best, out Collider2D bestCollider)
        {
            best = null;
            bestCollider = null;

            if (!_controller.CanInteract) return;

            Vector2 origin = ScanOrigin;
            int count = Physics2D.OverlapCircle(origin, _config.Radius, _filter, _results);
            float bestSqrDistance = float.MaxValue;

            for (int i = 0; i < count; i++)
            {
                Collider2D candidateCollider = _results[i];
                if (!TryGetInteractable(candidateCollider, out IInteractable candidate)) continue;
                if (!candidate.CanInteract(this)) continue;

                float sqrDistance = ((Vector2)candidateCollider.bounds.center - origin).sqrMagnitude;
                if (sqrDistance >= bestSqrDistance) continue;

                bestSqrDistance = sqrDistance;
                best = candidate;
                bestCollider = candidateCollider;
            }
        }

        private bool TryGetInteractable(Collider2D candidateCollider, out IInteractable interactable)
        {
            if (!_lookup.TryGetValue(candidateCollider, out interactable))
            {
                // Null is cached too, so colliders without an interactable are only searched once.
                interactable = candidateCollider.GetComponentInParent<IInteractable>();
                _lookup.Add(candidateCollider, interactable);
            }

            return interactable != null;
        }

        private void SetTarget(IInteractable target, Collider2D targetCollider)
        {
            CurrentTargetCollider = targetCollider;
            if (target == CurrentTarget) return;

            CurrentTarget = target;
            if (_debugLog) Debug.Log($"[PlayerInteractor] Target: {(target != null ? targetCollider.name : "none")}", this);
            TargetChanged?.Invoke(target);
        }

        private void OnInteractPressed()
        {
            if (CurrentTarget == null || !_controller.CanInteract || !CurrentTarget.CanInteract(this)) return;

            if (_debugLog) Debug.Log($"[PlayerInteractor] Interact with {CurrentTargetCollider.name}", this);
            CurrentTarget.Interact(this);
        }
    }
}
