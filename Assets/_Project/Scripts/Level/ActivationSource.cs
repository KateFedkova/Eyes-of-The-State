using EyesOfTheState.Core;
using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Base for anything that switches <see cref="Activatable"/> targets: pressure plates, levers, control panels.
    /// Holds the target list, sends the starting state to the targets in Start and draws wiring lines in the
    /// Scene view so you can see what is connected to what. On respawn it goes back to its state at the last
    /// checkpoint and snaps its targets to match, which also resets doors, machines and activatable platforms.
    /// </summary>
    public abstract class ActivationSource : MonoBehaviour, IResettable
    {
        [Header("Targets")]
        [Tooltip("Doors, platforms or machines this source switches.")]
        [SerializeField] private Activatable[] _targets;

        [Tooltip("Send the opposite signal, e.g. stepping on the plate CLOSES a door that starts open.")]
        [SerializeField] private bool _invert;

        [Header("Debug")]
        [Tooltip("Log state changes to the Console. Turn off before committing.")]
        [SerializeField] private bool _debugLog;

        private bool _savedIsOn;

        public bool IsOn { get; private set; }

        /// <summary>State the source has when the level starts. Override for e.g. a lever that starts pulled.</summary>
        protected virtual bool StartsOn => false;

        /// <summary>True while any target is still moving.</summary>
        protected bool IsAnyTargetBusy
        {
            get
            {
                if (_targets == null) return false;

                foreach (Activatable target in _targets)
                {
                    if (target != null && target.IsBusy) return true;
                }

                return false;
            }
        }

        protected virtual void OnEnable()
        {
            ResettableRegistry.Register(this);
        }

        protected virtual void Start()
        {
            // Targets snap (no animation) to match this source when the level starts.
            SetOn(StartsOn, true);
            SaveState(); // first snapshot for a respawn before any checkpoint
        }

        protected virtual void OnDisable()
        {
            ResettableRegistry.Unregister(this);
        }

        protected virtual void OnValidate()
        {
            if (_targets == null || _targets.Length == 0) Debug.LogWarning($"{name}: no Targets assigned.", this);
        }

        protected virtual void OnDrawGizmos()
        {
            if (_targets == null) return;

            Gizmos.color = IsOn ? Color.green : new Color(1f, 0.6f, 0f);
            foreach (Activatable target in _targets)
            {
                if (target != null) Gizmos.DrawLine(transform.position, target.transform.position);
            }
        }

        public virtual void SaveState()
        {
            _savedIsOn = IsOn;
        }

        public virtual void ResetState()
        {
            SetOn(_savedIsOn, true);
        }

        /// <summary>Changes the state and forwards it to every target.</summary>
        protected void SetOn(bool on, bool instant = false)
        {
            if (on == IsOn && !instant) return;

            IsOn = on;
            if (_debugLog) Debug.Log($"[{GetType().Name}] {name} -> {(on ? "ON" : "OFF")}", this);

            OnStateChanged(on);

            if (_targets == null) return;

            foreach (Activatable target in _targets)
            {
                if (target != null) target.SetActivated(on != _invert, instant);
            }
        }

        /// <summary>Update visuals (sprite swap etc.) for the new state.</summary>
        protected virtual void OnStateChanged(bool on) { }
    }
}
