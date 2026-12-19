using EyesOfTheState.Player;
using UnityEngine;

namespace EyesOfTheState.Audio
{
    /// <summary>
    /// Karl's footstep, jump and landing sounds. Steps are spaced by the distance he walks on the ground (relative to a
    /// moving platform), so they speed up when he runs and stop the moment he stops. Sound only: the noise guards hear
    /// comes from PlayerNoise.
    /// </summary>
    [DisallowMultipleComponent]
    public sealed class PlayerFootstepAudio : MonoBehaviour
    {
        // Below this horizontal speed Karl counts as standing still.
        private const float MovingThreshold = 0.1f;

        [Header("References")]
        [SerializeField] private PlayerAudioConfig _config;
        [SerializeField] private PlayerMotor _motor;
        [SerializeField] private PlayerController _controller;

        [Tooltip("AudioSource for these sounds (on a child of Karl, Output = SFX, Spatial Blend 0).")]
        [SerializeField] private AudioSource _source;

        private float _distanceSinceStep;
        private bool _hasPendingLanding;
        private bool _isPendingLandingHard;

        private void Awake()
        {
            if (_config == null || _motor == null || _controller == null || _source == null)
            {
                Debug.LogError($"{nameof(PlayerFootstepAudio)} on '{name}': a reference is not assigned. Disabled.", this);
                enabled = false;
                return;
            }

            _source.playOnAwake = false;
            _source.loop = false;
        }

        private void OnEnable()
        {
            if (_motor == null) return;

            _motor.Jumped += OnJumped;
            _motor.Landed += OnLanded;
            _motor.HardLanded += OnHardLanded;
        }

        private void Update()
        {
            if (_hasPendingLanding) PlayPendingLanding();
            else _isPendingLandingHard = false;

            float speed = Mathf.Abs(_motor.LocalVelocity.x);

            if (!_motor.IsGrounded || speed < MovingThreshold || _controller.CurrentMode == PlayerMode.Hiding)
            {
                // Half a stride "banked", so the first step comes soon after Karl starts moving.
                _distanceSinceStep = CurrentStepDistance() * 0.5f;
                return;
            }

            _distanceSinceStep += speed * Time.deltaTime;
            if (_distanceSinceStep < CurrentStepDistance()) return;

            _distanceSinceStep = 0f;
            PlayStep();
        }

        private void OnDisable()
        {
            if (_motor == null) return;

            _motor.Jumped -= OnJumped;
            _motor.Landed -= OnLanded;
            _motor.HardLanded -= OnHardLanded;
        }

        private float CurrentStepDistance()
        {
            if (_controller.IsCrouching) return _config.CrouchStepDistance;
            return _motor.IsRunning ? _config.RunStepDistance : _config.WalkStepDistance;
        }

        private void PlayStep()
        {
            if (_config.Footsteps == null) return;

            if (_controller.IsCrouching) _config.Footsteps.Play(_source, _config.CrouchVolume);
            else if (_motor.IsRunning) _config.Footsteps.Play(_source, _config.RunVolume, _config.RunPitch);
            else _config.Footsteps.Play(_source, _config.WalkVolume);
        }

        private void OnJumped()
        {
            if (_config.Jump != null) _config.Jump.Play(_source, _config.JumpVolume);
        }

        // The motor raises Landed and then (on a hard landing) HardLanded in the same physics step. Remember both and
        // play one sound in the next Update, so a hard landing isn't heard twice.
        private void OnLanded(float impactSpeed)
        {
            if (impactSpeed >= _config.MinLandSpeed) _hasPendingLanding = true;
        }

        private void OnHardLanded() => _isPendingLandingHard = true;

        private void PlayPendingLanding()
        {
            bool isHard = _isPendingLandingHard;
            _hasPendingLanding = false;
            _isPendingLandingHard = false;

            SoundBank bank = isHard ? _config.HardLand : _config.Land;
            if (bank == null) return;

            if (isHard) bank.Play(_source, _config.HardLandVolume, _config.HardLandPitch);
            else bank.Play(_source, _config.LandVolume);

            // Landing counts as a step, so the next footstep doesn't follow immediately.
            _distanceSinceStep = 0f;
        }

        private void OnValidate()
        {
            if (_config == null) Debug.LogWarning($"{name}: PlayerAudioConfig not assigned on PlayerFootstepAudio.", this);
            if (_motor == null) _motor = GetComponent<PlayerMotor>();
            if (_controller == null) _controller = GetComponent<PlayerController>();
        }
    }
}
