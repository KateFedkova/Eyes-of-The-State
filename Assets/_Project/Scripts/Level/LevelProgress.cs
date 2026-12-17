using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// How far through the level Karl has got, 0 at the start point and 1 at the exit, measured along X (the level
    /// runs left to right). Remembers the furthest point reached, so dying or walking back never lowers it.
    /// Restarting the level reloads the scene, which starts it at 0 again. Read by the pause menu's progress bar.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class LevelProgress : MonoBehaviour
    {
        [Header("References")]
        [Tooltip("Karl (the object that moves through the level).")]
        [SerializeField] private Transform _player;

        [Tooltip("Where progress is 0. Usually Checkpoint_Start.")]
        [SerializeField] private Transform _start;

        [Tooltip("Where progress is 1. Usually the LevelExit.")]
        [SerializeField] private Transform _end;

        private float _furthestX;

        /// <summary>Furthest point reached, from 0 (start) to 1 (exit).</summary>
        public float Progress01
        {
            get
            {
                if (_start == null || _end == null) return 0f;
                return Mathf.InverseLerp(_start.position.x, _end.position.x, _furthestX);
            }
        }

        private void Awake()
        {
            if (_player == null || _start == null || _end == null)
            {
                Debug.LogError($"{nameof(LevelProgress)} on '{name}': Player, Start or End not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _furthestX = _start.position.x;
        }

        private void Update()
        {
            if (_player.position.x > _furthestX) _furthestX = _player.position.x;
        }

        private void OnValidate()
        {
            if (_player == null) Debug.LogWarning($"{name}: Player not assigned.", this);
            if (_start != null && _end != null && _end.position.x <= _start.position.x)
                Debug.LogWarning($"{name}: End should be to the right of Start.", this);
        }

        private void OnDrawGizmosSelected()
        {
            if (_start == null || _end == null) return;

            // Grey: the whole level. Orange: the part already reached (Play Mode).
            Vector3 from = _start.position;
            Vector3 to = new(_end.position.x, from.y, from.z);
            Gizmos.color = Color.gray;
            Gizmos.DrawLine(from, to);

            if (!Application.isPlaying) return;
            Gizmos.color = new Color(1f, 0.45f, 0.25f);
            Gizmos.DrawLine(from, new Vector3(_furthestX, from.y, from.z));
        }
    }
}
