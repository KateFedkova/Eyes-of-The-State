using System;
using UnityEngine;

namespace EyesOfTheState.Player
{
    /// <summary>
    /// Owns Karl's <see cref="PlayerMode"/> and is the single place that decides which abilities are allowed.
    /// Other player components ask it (e.g. <see cref="CanMove"/>) instead of checking modes themselves.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerController : MonoBehaviour
    {
        [Header("Debug")]
        [Tooltip("Log every mode change to the Console.")]
        [SerializeField] private bool _debugLog;

        /// <summary>Raised after the mode changes, with the new mode.</summary>
        public event Action<PlayerMode> ModeChanged;

        public PlayerMode CurrentMode { get; private set; } = PlayerMode.Normal;

        /// <summary>Whether horizontal movement input is applied. Pushing will allow it too (Task 8).</summary>
        public bool CanMove => CurrentMode == PlayerMode.Normal;

        /// <summary>Whether Karl may jump. Pushing, hiding and playing the violin will not allow it.</summary>
        public bool CanJump => CurrentMode == PlayerMode.Normal;

        /// <summary>Whether Karl may use interactables. Pushing (release) and Hiding (exit) will allow it later.</summary>
        public bool CanInteract => CurrentMode == PlayerMode.Normal;

        public void SetMode(PlayerMode mode)
        {
            if (mode == CurrentMode) return;

            if (_debugLog) Debug.Log($"[PlayerController] {CurrentMode} -> {mode}", this);

            CurrentMode = mode;
            ModeChanged?.Invoke(mode);
        }
    }
}
