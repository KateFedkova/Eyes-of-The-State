using System.Collections;
using EyesOfTheState.Core;
using EyesOfTheState.Core.Events;
using EyesOfTheState.Player;
using Unity.Cinemachine;
using UnityEngine;

namespace EyesOfTheState.Level
{
    /// <summary>
    /// Sends Karl back to the last checkpoint when he is caught (<c>PlayerCaught</c>), falls into a hazard
    /// (<c>PlayerFell</c>) or the pause menu asks for it (<c>RespawnRequested</c>): Disabled mode →
    /// <c>RespawnStarted</c> (screen fades out) → move Karl → reset the world
    /// (<see cref="ResettableRegistry.ResetAll"/>) → <c>PlayerRespawned</c> (screen fades in) → Normal mode.
    /// Lives on Karl. Never references UI: the ScreenFader listens to the same events.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerRespawner : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private RespawnConfig _config;
        [SerializeField] private CheckpointManager _checkpointManager;
        [SerializeField] private PlayerController _controller;
        [SerializeField] private PlayerMotor _motor;

        [Tooltip("Karl's solid body collider. Used to put his feet (not his pivot) on the spawn point.")]
        [SerializeField] private Collider2D _bodyCollider;

        [Tooltip("Optional. The follow camera; told about the teleport so it jumps instead of panning across the level.")]
        [SerializeField] private CinemachineCamera _camera;

        [Header("Events: listens")]
        [Tooltip("Asset: ScriptableObjects/Events/PlayerCaught.")]
        [SerializeField] private VoidEventChannel _playerCaught;

        [Tooltip("Asset: ScriptableObjects/Events/PlayerFell.")]
        [SerializeField] private VoidEventChannel _playerFell;

        [Tooltip("Optional. Asset: ScriptableObjects/Events/RespawnRequested. Raised by the pause menu's " +
                 "\"Return To Last Checkpoint\" button.")]
        [SerializeField] private VoidEventChannel _respawnRequested;

        [Header("Events: raises")]
        [Tooltip("Asset: ScriptableObjects/Events/RespawnStarted. The ScreenFader fades out on it.")]
        [SerializeField] private VoidEventChannel _respawnStarted;

        [Tooltip("Asset: ScriptableObjects/Events/PlayerRespawned. The ScreenFader fades in on it.")]
        [SerializeField] private VoidEventChannel _playerRespawned;

        [Header("Debug")]
        [Tooltip("Log each respawn step to the Console.")]
        [SerializeField] private bool _debugLog;

        private Coroutine _routine;

        public bool IsRespawning => _routine != null;

        private void Awake()
        {
            if (_config == null || _checkpointManager == null || _controller == null || _motor == null ||
                _bodyCollider == null || _playerCaught == null || _playerFell == null ||
                _respawnStarted == null || _playerRespawned == null)
            {
                Debug.LogError($"{nameof(PlayerRespawner)} on '{name}': a reference or event is not assigned " +
                               "(only Camera is optional). Disabled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_playerCaught != null) _playerCaught.OnRaised += StartRespawn;
            if (_playerFell != null) _playerFell.OnRaised += StartRespawn;
            if (_respawnRequested != null) _respawnRequested.OnRaised += StartRespawn;
        }

        private void OnDisable()
        {
            if (_playerCaught != null) _playerCaught.OnRaised -= StartRespawn;
            if (_playerFell != null) _playerFell.OnRaised -= StartRespawn;
            if (_respawnRequested != null) _respawnRequested.OnRaised -= StartRespawn;

            if (_routine != null)
            {
                StopCoroutine(_routine);
                _routine = null;
            }
        }

        private void OnValidate()
        {
            if (_controller == null) _controller = GetComponent<PlayerController>();
            if (_motor == null) _motor = GetComponent<PlayerMotor>();
            if (_bodyCollider == null) _bodyCollider = GetComponent<Collider2D>();
            if (_config == null) Debug.LogWarning($"{name}: RespawnConfig not assigned.", this);
        }

        private void StartRespawn()
        {
            if (!enabled || IsRespawning) return; // caught and fell at once, or the hazard fired twice
            _routine = StartCoroutine(Respawn());
        }

        private IEnumerator Respawn()
        {
            Checkpoint checkpoint = _checkpointManager.Current;
            if (_debugLog) Debug.Log($"[PlayerRespawner] Respawning at {checkpoint.name}", this);

            // Disabled also lets go of a box, leaves a hiding spot and stops the violin (they listen to ModeChanged).
            _controller.SetMode(PlayerMode.Disabled);
            _respawnStarted.Raise();
            yield return new WaitForSeconds(_config.FadeOutDuration);

            Vector3 oldPosition = transform.position;
            float feetOffset = transform.position.y - _bodyCollider.bounds.min.y;
            _motor.Teleport(checkpoint.SpawnPosition + new Vector2(0f, feetOffset));
            if (_camera != null) _camera.OnTargetObjectWarped(transform, transform.position - oldPosition);

            ResettableRegistry.ResetAll();
            if (_debugLog) Debug.Log($"[PlayerRespawner] Reset {ResettableRegistry.Count} objects", this);

            yield return new WaitForSeconds(_config.BlackHoldDuration);

            _playerRespawned.Raise();
            _controller.SetMode(PlayerMode.Normal);
            _routine = null;
        }
    }
}
