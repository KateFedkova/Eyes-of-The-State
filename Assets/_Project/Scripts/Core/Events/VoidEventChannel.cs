using System;
using UnityEngine;

namespace EyesOfTheState.Core.Events
{
    /// <summary>
    /// Asset-based event with no data (e.g. PlayerCaught, LevelCompleted). Senders and listeners both reference the
    /// same asset, so neither needs to know about the other or about the scene.
    /// </summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Events/Void Event Channel", fileName = "VoidEventChannel")]
    public sealed class VoidEventChannel : ScriptableObject
    {
        [Tooltip("What this event means and who raises it. Notes for the team only.")]
        [SerializeField, TextArea] private string _description;

        [Tooltip("Log every Raise to the Console.")]
        [SerializeField] private bool _debugLog;

        /// <summary>Subscribe in OnEnable, unsubscribe in OnDisable.</summary>
        public event Action OnRaised;

        public void Raise()
        {
            if (_debugLog) Debug.Log($"[Event] {name} raised.", this);
            OnRaised?.Invoke();
        }
    }
}
