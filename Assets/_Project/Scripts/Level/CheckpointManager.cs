using EyesOfTheState.Core;
using EyesOfTheState.Core.Events;
using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// One per scene. Knows the current checkpoint (where Karl respawns). Starts at <see cref="_startCheckpoint"/>;
    /// each newly reached checkpoint replaces it and saves the world state (<see cref="ResettableRegistry.SaveAll"/>).
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class CheckpointManager : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Checkpoint at Karl's start position. Counts as reached when the level starts.")]
        [SerializeField] private Checkpoint _startCheckpoint;

        [Header("Events (optional)")]
        [Tooltip("Asset: ScriptableObjects/Events/CheckpointReached.")]
        [SerializeField] private VoidEventChannel _checkpointReached;

        [Header("Debug")]
        [Tooltip("Log reached checkpoints to the Console.")]
        [SerializeField] private bool _debugLog;

        public Checkpoint Current { get; private set; }

        private void Awake()
        {
            if (_startCheckpoint == null)
            {
                Debug.LogError($"{nameof(CheckpointManager)} on '{name}': Start Checkpoint not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            // No SaveAll here: every resettable takes its own first snapshot in Start.
            Current = _startCheckpoint;
            _startCheckpoint.MarkReached();
        }

        /// <summary>Called by <see cref="Checkpoint"/> when Karl touches it for the first time.</summary>
        public void Reach(Checkpoint checkpoint)
        {
            if (!enabled || checkpoint == null || checkpoint.IsReached) return;

            Current = checkpoint;
            checkpoint.MarkReached();
            ResettableRegistry.SaveAll();

            if (_debugLog) Debug.Log($"[CheckpointManager] Reached {checkpoint.name} ({ResettableRegistry.Count} objects saved)", checkpoint);
            if (_checkpointReached != null) _checkpointReached.Raise();
        }
    }
}
