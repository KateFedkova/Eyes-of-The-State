using EyesOfTheState.Core.Events;
using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Trigger on the Hazard layer (pit bottom, electrified water). Karl touching it raises <c>PlayerFell</c>;
    /// <see cref="PlayerRespawner"/> then sends him back to the last checkpoint, exactly like being caught.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class Hazard : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Asset: ScriptableObjects/Events/PlayerFell.")]
        [SerializeField] private VoidEventChannel _playerFell;

        [Header("Detection")]
        [Tooltip("Layer of Karl's body (Player).")]
        [SerializeField] private LayerMask _playerLayers;

        private void Awake()
        {
            if (_playerFell == null)
            {
                Debug.LogError($"{nameof(Hazard)} on '{name}': Player Fell not assigned. Disabled.", this);
                enabled = false;
            }
        }

        // PlayerRespawner ignores repeats while a respawn is already running, so raising more than once is harmless.
        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!enabled) return;
            if ((_playerLayers.value & (1 << other.gameObject.layer)) == 0) return;

            _playerFell.Raise();
        }

        private void OnValidate()
        {
            if (_playerLayers.value == 0) Debug.LogWarning($"{name}: Player Layers is empty.", this);

            if (TryGetComponent(out Collider2D zone) && !zone.isTrigger)
                Debug.LogWarning($"{name}: Hazard collider must have Is Trigger ticked.", this);
        }

        private void OnDrawGizmos()
        {
            if (!TryGetComponent(out Collider2D zone)) return;

            Gizmos.color = new Color(1f, 0.15f, 0.15f, 0.8f);
            Bounds bounds = zone.bounds;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
    }
}
