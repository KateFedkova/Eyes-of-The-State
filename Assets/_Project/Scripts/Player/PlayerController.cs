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

        /// <summary>Whether horizontal movement input is applied.</summary>
        public bool CanMove => CurrentMode is PlayerMode.Normal or PlayerMode.Pushing;

        /// <summary>Whether Karl may jump. Pushing, hiding and playing the violin will not allow it.</summary>
        public bool CanJump => CurrentMode == PlayerMode.Normal;

        /// <summary>Whether holding Run speeds Karl up. Not while pushing a box.</summary>
        public bool CanRun => CurrentMode == PlayerMode.Normal;

        /// <summary>Whether movement input turns Karl around. Locked while pushing so he keeps facing the box.</summary>
        public bool CanTurn => CurrentMode == PlayerMode.Normal;

        /// <summary>Whether Karl may use interactables. Pushing allows it to release the box; Hiding (exit) later.</summary>
        public bool CanInteract => CurrentMode is PlayerMode.Normal or PlayerMode.Pushing;

        public void SetMode(PlayerMode mode)
        {
            if (mode == CurrentMode) return;

            if (_debugLog) Debug.Log($"[PlayerController] {CurrentMode} -> {mode}", this);

            CurrentMode = mode;
            ModeChanged?.Invoke(mode);
        }
    }
}
