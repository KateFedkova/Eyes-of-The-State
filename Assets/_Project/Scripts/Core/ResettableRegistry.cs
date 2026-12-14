using System.Collections.Generic;
using UnityEngine;

namespace EyesOfTheState.Core
{
    /// <summary>
    /// The one allowed static in the project (see architecture.md): every <see cref="IResettable"/> in the loaded
    /// scene. Objects add themselves in OnEnable and remove themselves in OnDisable, so unloading a scene empties it.
    /// It is also cleared when Play Mode starts, in case domain reload is turned off in the Editor.
    /// </summary>
    public static class ResettableRegistry
    {
        private static readonly List<IResettable> Resettables = new();
        private static readonly List<IResettable> Snapshot = new(); // iterate a copy: a reset may enable/disable objects

        public static int Count => Resettables.Count;

        public static void Register(IResettable resettable)
        {
            if (resettable != null && !Resettables.Contains(resettable)) Resettables.Add(resettable);
        }

        public static void Unregister(IResettable resettable)
        {
            Resettables.Remove(resettable);
        }

        /// <summary>Every registered object remembers its current state (checkpoint reached).</summary>
        public static void SaveAll()
        {
            Snapshot.Clear();
            Snapshot.AddRange(Resettables);
            foreach (IResettable resettable in Snapshot) resettable.SaveState();
        }

        /// <summary>Every registered object goes back to its saved state (respawn).</summary>
        public static void ResetAll()
        {
            Snapshot.Clear();
            Snapshot.AddRange(Resettables);
            foreach (IResettable resettable in Snapshot) resettable.ResetState();
        }

        /// <summary>Forget everything. Called automatically when Play Mode starts; tests use it too.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        public static void Clear()
        {
            Resettables.Clear();
            Snapshot.Clear();
        }
    }
}
