namespace EyesOfTheState.Core
{
    /// <summary>
    /// Something that goes back to how it was at the last checkpoint when Karl respawns: boxes, platforms, switches,
    /// guards. Register with <see cref="ResettableRegistry"/> in OnEnable and unregister in OnDisable.
    /// </summary>
    public interface IResettable
    {
        /// <summary>Remember the current state. Called when Karl reaches a checkpoint. Implementers also take their
        /// first snapshot themselves at level start (Start), so a respawn before any checkpoint works too.
        /// Objects that always go back to their starting state (guards) leave this empty.</summary>
        void SaveState();

        /// <summary>Go back to the state remembered by <see cref="SaveState"/>. Called during the respawn fade.</summary>
        void ResetState();
    }
}
