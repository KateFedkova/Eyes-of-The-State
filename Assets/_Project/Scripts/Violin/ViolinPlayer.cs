using System;
using EyesOfTheState.Input;
using EyesOfTheState.Player;
using EyesOfTheState.Stealth;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace EyesOfTheState.Violin
{
    /// <summary>
    /// Karl plays the violin while Violin (F) is held. He has to be on the ground, in Normal mode and standing up.
    /// While playing he is in <see cref="PlayerMode.PlayingViolin"/>, which means no moving, jumping or hiding
    /// (he is vulnerable). Every pulse interval he emits a <see cref="NoiseType.Violin"/> noise. Guards who hear it
    /// walk over to investigate; violin noise never makes them chase, so it is a lure.
    /// The warm Light2D and the loop audio are optional and fade in and out.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class ViolinPlayer : MonoBehaviour
    {
        [Header("References")]
        [SerializeField] private ViolinConfig _config;

        [Tooltip("Used for its Listener Layers (Enemy), so the violin reaches the same guards as other noises.")]
        [SerializeField] private StealthConfig _stealthConfig;

        [SerializeField] private PlayerInputReader _input;
        [SerializeField] private PlayerController _controller;
        [SerializeField] private PlayerMotor _motor;

        [Header("Optional")]
        [Tooltip("Warm Light2D on a child of Karl. Its intensity is driven from the config; leave empty for no glow.")]
        [SerializeField] private Light2D _glow;

        [Tooltip("AudioSource on a child of Karl with the violin loop clip. Leave empty while there is no clip.")]
        [SerializeField] private AudioSource _audio;

        [Header("Debug")]
        [Tooltip("Flash each violin noise circle in the Scene view (and the Game view with Gizmos on).")]
        [SerializeField] private bool _drawNoise;

        [Tooltip("Log starting / stopping, why playing is refused, and how many guards each pulse reached.")]
        [SerializeField] private bool _debugLog;

        private bool _isPlaying;
        private bool _needsRelease;
        private float _pulseTimer;
        private float _cooldownTimer;
        private float _glowFade;
        private float _audioFade;
        private string _lastRefusal;

        /// <summary>Raised on every noise pulse, with the noise radius. Used by <see cref="ViolinNoiseRing"/>.</summary>
        public event Action<float> Pulsed;

        /// <summary>Raised when Karl starts (true) or stops (false) playing.</summary>
        public event Action<bool> PlayingChanged;

        public bool IsPlaying => _isPlaying;

        private void Awake()
        {
            if (_config == null || _stealthConfig == null || _input == null || _controller == null || _motor == null)
            {
                Debug.LogError($"{nameof(ViolinPlayer)} on '{name}': a reference is not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            if (_audio != null)
            {
                _audio.playOnAwake = false;
                _audio.loop = true;
            }

            ApplyFades();
        }

        private void OnEnable()
        {
            if (_controller != null) _controller.ModeChanged += OnModeChanged;
        }

        private void Update()
        {
            float deltaTime = Time.deltaTime;
            bool held = _input.ViolinHeld;

            if (_cooldownTimer > 0f) _cooldownTimer -= deltaTime;
            if (!held) _needsRelease = false;

            if (!_isPlaying)
            {
                if (held && CanStart()) StartPlaying();
            }
            else if (!held)
            {
                StopPlaying();
            }

            if (_isPlaying)
            {
                _pulseTimer -= deltaTime;
                if (_pulseTimer <= 0f)
                {
                    _pulseTimer = _config.PulseInterval;
                    EmitPulse();
                }
            }

            _glowFade = Mathf.MoveTowards(_glowFade, _isPlaying ? 1f : 0f, deltaTime / Mathf.Max(_config.GlowFadeTime, 0.01f));
            _audioFade = Mathf.MoveTowards(_audioFade, _isPlaying ? 1f : 0f, deltaTime / Mathf.Max(_config.AudioFadeTime, 0.01f));
            ApplyFades();
        }

        private void OnDisable()
        {
            StopPlaying();
            if (_controller != null) _controller.ModeChanged -= OnModeChanged;

            _glowFade = 0f;
            _audioFade = 0f;
            if (_config != null) ApplyFades();
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: ViolinConfig not assigned on ViolinPlayer.", this);
            if (_input == null) _input = GetComponent<PlayerInputReader>();
            if (_controller == null) _controller = GetComponent<PlayerController>();
            if (_motor == null) _motor = GetComponent<PlayerMotor>();
        }

        private void OnDrawGizmosSelected()
        {
            if (_config == null) return;

            Gizmos.color = new Color(0.6f, 0.4f, 1f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, _config.NoiseRadius);
        }

        private bool CanStart()
        {
            string refusal = GetRefusal();
            if (_debugLog && refusal != null && refusal != _lastRefusal)
                Debug.Log($"[ViolinPlayer] Can't play: {refusal}", this);
            _lastRefusal = refusal;

            return refusal == null;
        }

        private string GetRefusal()
        {
            if (_needsRelease) return "release F first";
            if (_cooldownTimer > 0f) return "cooldown";
            if (_controller.CurrentMode != PlayerMode.Normal) return $"mode is {_controller.CurrentMode}";
            if (!_motor.IsGrounded) return "not on the ground";
            if (_controller.IsCrouching) return "crouching";
            return null;
        }

        private void StartPlaying()
        {
            // Set first: SetMode raises ModeChanged, and OnModeChanged must see that we are playing.
            _isPlaying = true;
            _lastRefusal = null;
            _pulseTimer = _config.FirstPulseDelay;
            _controller.SetMode(PlayerMode.PlayingViolin);

            if (_audio != null && _audio.clip != null && !_audio.isPlaying) _audio.Play();

            if (_debugLog) Debug.Log("[ViolinPlayer] Started playing", this);
            PlayingChanged?.Invoke(true);
        }

        private void StopPlaying()
        {
            if (!_isPlaying) return;

            // Clear first: SetMode below raises ModeChanged, which calls back into StopPlaying.
            _isPlaying = false;
            _cooldownTimer = _config.Cooldown;
            // If something else stopped the music (e.g. caught) while F is still held, don't start again by itself.
            // (isActiveAndEnabled: on scene unload the input reader may already be shut down.)
            _needsRelease = _input != null && _input.isActiveAndEnabled && _input.ViolinHeld;

            if (_controller.CurrentMode == PlayerMode.PlayingViolin) _controller.SetMode(PlayerMode.Normal);

            if (_debugLog) Debug.Log("[ViolinPlayer] Stopped playing", this);
            PlayingChanged?.Invoke(false);
        }

        private void EmitPulse()
        {
            float radius = _config.NoiseRadius;
            var noise = new NoiseEvent(transform.position, radius, NoiseType.Violin, gameObject);
            int heard = NoiseEmitter.Emit(noise, _stealthConfig.ListenerLayers, _drawNoise);

            if (_debugLog) Debug.Log($"[ViolinPlayer] Pulse, radius {radius:F1}, reached {heard} guard(s).", this);
            Pulsed?.Invoke(radius);
        }

        private void ApplyFades()
        {
            if (_glow != null)
            {
                _glow.intensity = _config.GlowIntensity * _glowFade;
                _glow.enabled = _glowFade > 0f;
            }

            if (_audio != null)
            {
                _audio.volume = _config.Volume * _audioFade;
                // Stop once silent, so the next time Karl plays the tune starts from the beginning.
                if (_audioFade <= 0f && _audio.isPlaying) _audio.Stop();
            }
        }

        private void OnModeChanged(PlayerMode mode)
        {
            // Something else (caught, respawn) took Karl out of PlayingViolin: stop cleanly.
            if (mode != PlayerMode.PlayingViolin) StopPlaying();
        }
    }
}
