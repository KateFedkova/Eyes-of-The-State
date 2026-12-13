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

        /// <summary>Set by <see cref="PlayerCrouch"/>. Crouching is a posture, not a mode: Karl still moves normally.</summary>
        public bool IsCrouching { get; private set; }

        /// <summary>Whether horizontal movement input is applied.</summary>
        public bool CanMove => CurrentMode is PlayerMode.Normal or PlayerMode.Pushing;

        /// <summary>Whether Karl may jump. Crouching, pushing, hiding and playing the violin will not allow it.</summary>
        public bool CanJump => CurrentMode == PlayerMode.Normal && !IsCrouching;

        /// <summary>Whether holding Run speeds Karl up. Not while pushing a box or crouching.</summary>
        public bool CanRun => CurrentMode == PlayerMode.Normal && !IsCrouching;

        /// <summary>Whether Karl may start or stay crouched. Any other mode makes him stand up (when there is room).</summary>
        public bool CanCrouch => CurrentMode == PlayerMode.Normal;

        /// <summary>Whether movement input turns Karl around. Locked while pushing so he keeps facing the box.</summary>
        public bool CanTurn => CurrentMode == PlayerMode.Normal;

        /// <summary>Whether Karl may use interactables. Pushing allows it to release the box, Hiding to leave the spot.</summary>
        public bool CanInteract => CurrentMode is PlayerMode.Normal or PlayerMode.Pushing or PlayerMode.Hiding;

        public void SetMode(PlayerMode mode)
        {
            if (mode == CurrentMode) return;

            if (_debugLog) Debug.Log($"[PlayerController] {CurrentMode} -> {mode}", this);

            CurrentMode = mode;
            ModeChanged?.Invoke(mode);
        }

        /// <summary>Called by <see cref="PlayerCrouch"/> only.</summary>
        public void SetCrouching(bool isCrouching)
        {
            if (isCrouching == IsCrouching) return;

            if (_debugLog) Debug.Log($"[PlayerController] Crouching {isCrouching}", this);
            IsCrouching = isCrouching;
        }
    }
}
