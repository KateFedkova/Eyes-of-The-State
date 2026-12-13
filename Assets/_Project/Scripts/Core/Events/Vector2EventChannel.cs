using System;
using UnityEngine;

namespace EyesOfTheState.Core.Events
{
    /// <summary>Asset-based event that carries a position (e.g. where a checkpoint was reached).</summary>
    [CreateAssetMenu(menuName = "Eyes of the State/Events/Vector2 Event Channel", fileName = "Vector2EventChannel")]
    public sealed class Vector2EventChannel : ScriptableObject
    {
        [Tooltip("What this event means and who raises it. Notes for the team only.")]
        [SerializeField, TextArea] private string _description;

        [Tooltip("Log every Raise to the Console.")]
        [SerializeField] private bool _debugLog;

        /// <summary>Subscribe in OnEnable, unsubscribe in OnDisable.</summary>
        public event Action<Vector2> OnRaised;

        public void Raise(Vector2 value)
        {
            if (_debugLog) Debug.Log($"[Event] {name} raised with {value}.", this);
            OnRaised?.Invoke(value);
        }
    }
}
