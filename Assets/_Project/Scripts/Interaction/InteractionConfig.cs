using UnityEngine;

namespace EyesOfTheState.Interaction
{
    /// <summary>Tunable values for how far Karl can reach interactables.</summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Configs/Interaction Config", fileName = "KarlInteractionConfig")]
    public sealed class InteractionConfig : ScriptableObject
    {
        [Tooltip("Radius of the circle that looks for interactables, in units.")]
        [SerializeField, Min(0.05f)] private float _radius = 0.8f;

        [Tooltip("Centre of that circle relative to Karl's pivot. Karl's pivot is at his feet, so lift it to " +
                 "roughly his hands.")]
        [SerializeField] private Vector2 _offset = new(0f, 0.5f);

        public float Radius => _radius;
        public Vector2 Offset => _offset;
    }
}
