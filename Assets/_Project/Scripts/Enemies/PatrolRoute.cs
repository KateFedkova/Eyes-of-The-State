using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// A list of waypoints in the scene: every child Transform is one waypoint, in Hierarchy order. Keep this object
    /// separate from the guard (not its child), otherwise the points would move with him.
    /// Guards only walk horizontally, so only the X of each point matters; put them on the guard's floor.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PatrolRoute : MonoBehaviour
    {
        [Tooltip("On: A → B → C → A ... Off: A → B → C → B → A (back and forth).")]
        [SerializeField] private bool _loop;

        private Vector2[] _points;

        public int Count => _points != null ? _points.Length : 0;

        private void Awake()
        {
            _points = new Vector2[transform.childCount];
            for (int i = 0; i < _points.Length; i++) _points[i] = transform.GetChild(i).position;

            if (_points.Length == 0) Debug.LogError($"{nameof(PatrolRoute)} '{name}' has no child waypoints.", this);
        }

        private void OnDrawGizmos()
        {
            int count = transform.childCount;
            if (count == 0) return;

            Gizmos.color = Color.yellow;
            for (int i = 0; i < count; i++)
            {
                Vector3 point = transform.GetChild(i).position;
                Gizmos.DrawWireSphere(point, 0.2f);
                if (i > 0) Gizmos.DrawLine(transform.GetChild(i - 1).position, point);
            }

            if (_loop && count > 2) Gizmos.DrawLine(transform.GetChild(count - 1).position, transform.GetChild(0).position);
        }

        public Vector2 GetPoint(int index) => _points[index];

        /// <summary>Index of the waypoint horizontally closest to <paramref name="x"/>.</summary>
        public int GetClosestIndex(float x)
        {
            int best = 0;
            float bestDistance = float.MaxValue;
            for (int i = 0; i < _points.Length; i++)
            {
                float distance = Mathf.Abs(_points[i].x - x);
                if (distance >= bestDistance) continue;
                bestDistance = distance;
                best = i;
            }

            return best;
        }

        /// <summary>The waypoint after <paramref name="index"/>. <paramref name="direction"/> (+1/−1) is flipped at
        /// the ends when the route is not a loop.</summary>
        public int GetNextIndex(int index, ref int direction)
        {
            int count = Count;
            if (count <= 1) return 0;
            if (_loop) return (index + 1) % count;

            if (index + direction >= count || index + direction < 0) direction = -direction;
            return index + direction;
        }
    }
}
