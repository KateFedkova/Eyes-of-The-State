using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>One sound in the world: where it happened, how far it carries, what made it and who made it.</summary>
    public readonly struct NoiseEvent
    {
        public readonly Vector2 Position;
        public readonly float Radius;
        public readonly NoiseType Type;
        public readonly GameObject Source;

        public NoiseEvent(Vector2 position, float radius, NoiseType type, GameObject source)
        {
            Position = position;
            Radius = radius;
            Type = type;
            Source = source;
        }
    }
}
