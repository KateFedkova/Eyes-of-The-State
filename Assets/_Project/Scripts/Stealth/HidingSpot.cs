using EyesOfTheState.Interaction;
using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// A place Karl can hide in (locker, dark doorway, behind a crate pile). Interact to step in, interact again to
    /// leave. While occupied, the cover sprite moves to a front sorting layer so it is drawn over Karl.
    /// Needs a trigger collider on the Interactable layer on this object or a child, and a HidePoint child placed on
    /// the floor where Karl's feet should stand. Karl needs a <see cref="PlayerHider"/>.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class HidingSpot : MonoBehaviour, IInteractable
    {
        [Header("References")]
        [Tooltip("Empty child on the floor where Karl's feet go while hidden.")]
        [SerializeField] private Transform _hidePoint;

        [Tooltip("The trigger collider Karl's interactor finds (Interactable layer). Used for the prompt position.")]
        [SerializeField] private Collider2D _interactCollider;

        [Tooltip("The sprite that hides Karl (locker door, crate pile).")]
        [SerializeField] private SpriteRenderer _coverRenderer;

        [Header("Sorting")]
        [Tooltip("Sorting layer of the cover while Karl is inside. Must be in front of Characters (Foreground).")]
        [SerializeField] private string _occupiedSortingLayer = "Foreground";

        [Header("Prompt")]
        [SerializeField] private string _enterPrompt = "Hide";
        [SerializeField] private string _exitPrompt = "Leave";

        private int _freeSortingLayerId;
        private int _occupiedSortingLayerId;
        private PlayerInteractor _cachedInteractor; // GetComponent only when a different interactor asks
        private PlayerHider _cachedHider;

        public bool IsOccupied { get; private set; }

        public Vector3 HidePoint => _hidePoint.position;

        public string PromptText => IsOccupied ? _exitPrompt : _enterPrompt;

        private void Awake()
        {
            if (_hidePoint == null || _interactCollider == null || _coverRenderer == null)
            {
                Debug.LogError($"{nameof(HidingSpot)} on '{name}': Hide Point, Interact Collider or Cover Renderer " +
                               "not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _freeSortingLayerId = _coverRenderer.sortingLayerID;
            _occupiedSortingLayerId = SortingLayer.NameToID(_occupiedSortingLayer);
            if (!SortingLayer.IsValid(_occupiedSortingLayerId))
                Debug.LogError($"{name}: sorting layer '{_occupiedSortingLayer}' does not exist.", this);
        }

        private void OnDisable()
        {
            if (IsOccupied && _cachedHider != null) _cachedHider.Exit();
        }

        private void OnValidate()
        {
            if (_coverRenderer == null) _coverRenderer = GetComponentInChildren<SpriteRenderer>();
            if (_interactCollider == null) _interactCollider = FindTriggerInChildren();
            if (_hidePoint == null) Debug.LogWarning($"{name}: HidingSpot has no Hide Point.", this);
            if (_interactCollider == null) Debug.LogWarning($"{name}: HidingSpot has no Interact Collider.", this);
        }

        private void OnDrawGizmos()
        {
            if (_hidePoint == null) return;

            // Karl's standing outline (0.6 × 1.8) on the hide point.
            Gizmos.color = IsOccupied ? new Color(0.2f, 1f, 0.4f) : new Color(0.4f, 0.6f, 1f);
            Vector3 feet = _hidePoint.position;
            Gizmos.DrawWireCube(feet + Vector3.up * 0.9f, new Vector3(0.6f, 1.8f, 0f));
        }

        public bool CanInteract(PlayerInteractor interactor)
        {
            if (!enabled) return false;

            PlayerHider hider = GetHider(interactor);
            if (hider == null) return false;
            if (IsOccupied) return hider.CurrentSpot == this; // only the one inside can leave

            return hider.CanHide();
        }

        public void Interact(PlayerInteractor interactor)
        {
            PlayerHider hider = GetHider(interactor);
            if (hider == null) return;

            if (IsOccupied) hider.Exit();
            else hider.Enter(this, _interactCollider);
        }

        /// <summary>Called by <see cref="PlayerHider"/> only.</summary>
        public void SetOccupied(bool isOccupied)
        {
            IsOccupied = isOccupied;
            _coverRenderer.sortingLayerID = isOccupied ? _occupiedSortingLayerId : _freeSortingLayerId;
        }

        private Collider2D FindTriggerInChildren()
        {
            foreach (Collider2D candidate in GetComponentsInChildren<Collider2D>(true))
            {
                if (candidate.isTrigger) return candidate;
            }

            return null;
        }

        private PlayerHider GetHider(PlayerInteractor interactor)
        {
            if (interactor != _cachedInteractor)
            {
                _cachedInteractor = interactor;
                _cachedHider = interactor != null ? interactor.GetComponent<PlayerHider>() : null;
            }

            return _cachedHider;
        }
    }
}
