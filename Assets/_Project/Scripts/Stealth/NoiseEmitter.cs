using System.Collections.Generic;
using UnityEngine;

namespace EyesOfTheState.Stealth
{
    /// <summary>
    /// Sends a <see cref="NoiseEvent"/> to every <see cref="INoiseListener"/> within its radius: an OverlapCircle on
    /// the given layers (the Enemy layer), then one HearNoise call per listener, even if it has several colliders.
    /// Keeps no state between calls; the buffers are only reused to avoid garbage.
    /// </summary>
    public static class NoiseEmitter
    {
        private const int MaxHits = 16;
        private const int CircleSegments = 24;
        private const float DebugDrawSeconds = 0.5f;

        private static readonly Collider2D[] Hits = new Collider2D[MaxHits];
        private static readonly List<INoiseListener> Listeners = new List<INoiseListener>(MaxHits);

        /// <summary>Emit a noise. Returns how many listeners heard it.</summary>
        /// <param name="listenerLayers">Layers to search for listeners (the Enemy layer).</param>
        /// <param name="drawDebug">Draw the noise circle in the Scene view for half a second.</param>
        public static int Emit(NoiseEvent noise, LayerMask listenerLayers, bool drawDebug = false)
        {
            if (drawDebug) DrawCircle(noise.Position, noise.Radius, NoiseColor(noise.Type));
            if (noise.Radius <= 0f) return 0;

            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(listenerLayers);
            int count = Physics2D.OverlapCircle(noise.Position, noise.Radius, filter, Hits);

            Listeners.Clear();
            for (int i = 0; i < count; i++)
            {
                INoiseListener listener = Hits[i].GetComponentInParent<INoiseListener>();
                if (listener == null || Listeners.Contains(listener)) continue;
                Listeners.Add(listener);
            }

            // Call after collecting, so a listener reacting to the noise can't disturb the loop above.
            int heard = Listeners.Count;
            for (int i = 0; i < heard; i++) Listeners[i].HearNoise(noise);

            Listeners.Clear();
            System.Array.Clear(Hits, 0, count);
            return heard;
        }

        private static Color NoiseColor(NoiseType type)
        {
            return type switch
            {
                NoiseType.Footstep => new Color(1f, 0.9f, 0.3f),
                NoiseType.Landing => new Color(1f, 0.5f, 0.1f),
                NoiseType.ObjectImpact => new Color(1f, 0.2f, 0.2f),
                NoiseType.Violin => new Color(0.6f, 0.4f, 1f),
                _ => Color.white
            };
        }

        private static void DrawCircle(Vector2 centre, float radius, Color color)
        {
            Vector2 previous = centre + new Vector2(radius, 0f);
            for (int i = 1; i <= CircleSegments; i++)
            {
                float angle = i * Mathf.PI * 2f / CircleSegments;
                Vector2 next = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;
                Debug.DrawLine(previous, next, color, DebugDrawSeconds);
                previous = next;
            }
        }
    }
}
