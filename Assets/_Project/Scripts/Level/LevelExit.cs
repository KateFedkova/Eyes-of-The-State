using EyesOfTheState.Core.Events;
using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Trigger on the Trigger layer at the end of a level. The first time Karl touches it, it raises
    /// <c>LevelCompleted</c>; the EndScreen (UI) listens to that. Works once.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class LevelExit : MonoBehaviour
    {
        [Header("Events")]
        [Tooltip("Asset: ScriptableObjects/Events/LevelCompleted.")]
        [SerializeField] private VoidEventChannel _levelCompleted;

        [Header("Detection")]
        [Tooltip("Layer of Karl's body (Player).")]
        [SerializeField] private LayerMask _playerLayers;

        public bool IsReached { get; private set; }

        private void Awake()
        {
            if (_levelCompleted == null)
            {
                Debug.LogError($"{nameof(LevelExit)} on '{name}': Level Completed not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!enabled || IsReached) return;
            if ((_playerLayers.value & (1 << other.gameObject.layer)) == 0) return;

            IsReached = true;
            _levelCompleted.Raise();
        }

        private void OnValidate()
        {
            if (_playerLayers.value == 0) Debug.LogWarning($"{name}: Player Layers is empty.", this);

            if (TryGetComponent(out Collider2D zone) && !zone.isTrigger)
                Debug.LogWarning($"{name}: LevelExit collider must have Is Trigger ticked.", this);
        }

        private void OnDrawGizmos()
        {
            if (!TryGetComponent(out Collider2D zone)) return;

            Gizmos.color = new Color(0.2f, 1f, 0.35f, 0.8f);
            Bounds bounds = zone.bounds;
            Gizmos.DrawWireCube(bounds.center, bounds.size);
        }
    }
}
