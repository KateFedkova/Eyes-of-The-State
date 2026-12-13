using System;
using EyesOfTheState.Enemies;
using UnityEngine;

namespace EyesOfTheState.Core.Events
{
    /// <summary>Asset-based event raised when a guard's alert level changes (music, UI). Used from Task 11.</summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Events/Alert Level Event Channel",
        fileName = "AlertLevelEventChannel")]
    public sealed class AlertLevelEventChannel : ScriptableObject
    {
        [Tooltip("What this event means and who raises it. Notes for the team only.")]
        [SerializeField, TextArea] private string _description;

        [Tooltip("Log every Raise to the Console.")]
        [SerializeField] private bool _debugLog;

        /// <summary>Subscribe in OnEnable, unsubscribe in OnDisable.</summary>
        public event Action<AlertLevel> OnRaised;

        public void Raise(AlertLevel level)
        {
            if (_debugLog) Debug.Log($"[Event] {name} raised with {level}.", this);
            OnRaised?.Invoke(level);
        }
    }
}
