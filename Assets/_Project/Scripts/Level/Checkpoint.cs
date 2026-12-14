using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Trigger on the Trigger layer. The first time Karl touches it, it tells the <see cref="CheckpointManager"/>,
    /// which makes it the respawn point and saves the world state. Works only once: walking back through an older
    /// checkpoint does not move the respawn point back. Lights up (colour change) once reached.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Collider2D))]
    public sealed class Checkpoint : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("The CheckpointManager in the scene.")]
        [SerializeField] private CheckpointManager _manager;

        [Tooltip("Where Karl's feet are placed on respawn. Usually a child a little above the floor. Empty = this object.")]
        [SerializeField] private Transform _spawnPoint;

        [Header("Detection")]
        [Tooltip("Layer of Karl's body (Player).")]
        [SerializeField] private LayerMask _playerLayers;

        [Header("Visuals (placeholder until the radio/lamp sprite exists)")]
        [SerializeField] private SpriteRenderer _renderer;
        [SerializeField] private Color _unreachedColor = new(0.45f, 0.45f, 0.45f);
        [SerializeField] private Color _reachedColor = new(1f, 0.75f, 0.35f);

        public bool IsReached { get; private set; }

        /// <summary>World position for Karl's feet.</summary>
        public Vector2 SpawnPosition => _spawnPoint != null ? _spawnPoint.position : transform.position;

        private void Awake()
        {
            if (_manager == null)
            {
                Debug.LogError($"{nameof(Checkpoint)} on '{name}': Manager not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            ApplyVisual();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (!enabled || IsReached) return;
            if ((_playerLayers.value & (1 << other.gameObject.layer)) == 0) return;

            _manager.Reach(this);
        }

        private void OnValidate()
        {
            if (_renderer == null) _renderer = GetComponent<SpriteRenderer>();
            if (_playerLayers.value == 0) Debug.LogWarning($"{name}: Player Layers is empty.", this);

            if (TryGetComponent(out Collider2D zone) && !zone.isTrigger)
                Debug.LogWarning($"{name}: Checkpoint collider must have Is Trigger ticked.", this);
        }

        private void OnDrawGizmos()
        {
            Gizmos.color = IsReached ? new Color(1f, 0.75f, 0.35f) : Color.gray;
            Vector3 spawn = SpawnPosition;
            Gizmos.DrawWireSphere(spawn, 0.25f);
            Gizmos.DrawLine(spawn, spawn + Vector3.up * 1.8f); // roughly Karl's height
        }

        /// <summary>Called by <see cref="CheckpointManager"/> only.</summary>
        public void MarkReached()
        {
            IsReached = true;
            ApplyVisual();
        }

        private void ApplyVisual()
        {
            if (_renderer != null) _renderer.color = IsReached ? _reachedColor : _unreachedColor;
        }
    }
}
