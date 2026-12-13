using System;
using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Something a source (<see cref="PressurePlate"/>, <see cref="Lever"/>, <see cref="ControlPanel"/>) can switch
    /// on and off: doors, platforms, machines. An abstract class rather than an interface so sources can hold
    /// serialized references to targets in the Inspector.
    /// </summary>
    public abstract class Activatable : MonoBehaviour
    {
        /// <summary>Raised after the state changes, with the new state. Task 12 turns this into Mechanism noise.</summary>
        public event Action<bool> ActivatedChanged;

        public bool IsActivated { get; private set; }

        /// <summary>True while the target is still moving into its new state (door opening, crane travelling).
        /// Control panels wait for this before they can be used again.</summary>
        public virtual bool IsBusy => false;

        /// <param name="on">New state.</param>
        /// <param name="instant">Jump straight to the end state without animating (used when the level starts).</param>
        public void SetActivated(bool on, bool instant = false)
        {
            if (on == IsActivated && !instant) return;

            IsActivated = on;
            OnActivatedChanged(on, instant);
            ActivatedChanged?.Invoke(on);
        }

        /// <summary>React to the new state. Called after <see cref="IsActivated"/> has been updated.</summary>
        protected abstract void OnActivatedChanged(bool on, bool instant);
    }
}
