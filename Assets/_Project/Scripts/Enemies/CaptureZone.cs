using EyesOfTheState.Core.Events;
using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// Trigger child of the guard. Karl touching it while the guard is chasing raises <c>PlayerCaught</c>.
    /// Player and Enemy layers don't collide, so this child must be on a layer that does collide with Player
    /// (the Trigger layer). Only fires once until it is re-enabled (respawn resets it from Task 14).
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class CaptureZone : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The EnemyBrain on the Guard root.")]
        [SerializeField] private EnemyBrain _brain;

        [Tooltip("Asset: ScriptableObjects/Events/PlayerCaught.")]
        [SerializeField] private VoidEventChannel _playerCaught;

        [Header("Layers")]
        [Tooltip("Layer of Karl's body (Player).")]
        [SerializeField] private LayerMask _playerLayers;

        private bool _hasCaught;

        private void Awake()
        {
            if (_brain == null || _playerCaught == null)
            {
                Debug.LogError($"{nameof(CaptureZone)} on '{name}': Brain or Player Caught not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            _hasCaught = false;
        }

        // Stay, not Enter: Karl may already be touching the guard when the chase starts.
        private void OnTriggerStay2D(Collider2D other)
        {
            if (!enabled || _hasCaught || !_brain.IsChasing) return;
            if ((_playerLayers.value & (1 << other.gameObject.layer)) == 0) return;

            _hasCaught = true;
            if (_brain.DebugLog) Debug.Log($"{_brain.name}: caught Karl.", this);
            _playerCaught.Raise();
        }

        private void OnValidate()
        {
            if (_brain == null) _brain = GetComponentInParent<EnemyBrain>();

            if (TryGetComponent(out Collider2D zone) && !zone.isTrigger)
                Debug.LogWarning($"{name}: CaptureZone collider must have Is Trigger ticked.", this);
        }

        private void OnDrawGizmos()
        {
            if (!TryGetComponent(out Collider2D zone)) return;

            Gizmos.color = new Color(1f, 0f, 0.5f, 0.6f);
            Bounds bounds = zone.bounds;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
    }
}
