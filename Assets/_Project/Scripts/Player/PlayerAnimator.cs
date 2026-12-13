using UnityEngine;

namespace EyesOfTheState.Player
{
    /// <summary>
    /// Visual only: copies Karl's movement state into Animator parameters and flips the sprite to face the
    /// movement direction. Lives on the <c>Visual</c> child so flipping never touches physics. No gameplay logic here.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Animator), typeof(SpriteRenderer))]
    public sealed class PlayerAnimator : MonoBehaviour
    {
        // Parameter names must match KarlAnimator.controller exactly (see unity-conventions.md > Animation).
        private static readonly int SpeedXHash = Animator.StringToHash("SpeedX");
        private static readonly int IsRunningHash = Animator.StringToHash("IsRunning");
        private static readonly int IsGroundedHash = Animator.StringToHash("IsGrounded");
        private static readonly int VelocityYHash = Animator.StringToHash("VelocityY");
        private static readonly int LandHash = Animator.StringToHash("Land");
        private static readonly int ModeHash = Animator.StringToHash("Mode");

        [Header("References (on the Karl root)")]
        [SerializeField] private PlayerMotor _motor;
        [SerializeField] private PlayerController _controller;

        [Header("Sprite")]
        [Tooltip("Tick if Karl faces right in the sprite sheets. Used to decide when to flip.")]
        [SerializeField] private bool _spriteFacesRight = true;

        private Animator _animator;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _animator = GetComponent<Animator>();
            _spriteRenderer = GetComponent<SpriteRenderer>();

            if (_motor == null || _controller == null)
            {
                Debug.LogError($"{nameof(PlayerAnimator)} on '{name}': Motor or Controller not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void OnEnable()
        {
            if (_motor == null) return;
            _motor.Landed += OnLanded;
        }

        private void Update()
        {
            // Relative to the ground, so Karl idles (not walks) while standing on a moving platform.
            Vector2 velocity = _motor.LocalVelocity;

            _animator.SetFloat(SpeedXHash, Mathf.Abs(velocity.x));
            _animator.SetBool(IsRunningHash, _motor.IsRunning);
            _animator.SetBool(IsGroundedHash, _motor.IsGrounded);
            _animator.SetFloat(VelocityYHash, velocity.y);
            _animator.SetInteger(ModeHash, (int)_controller.CurrentMode);

            bool facingRight = _motor.FacingDirection > 0;
            _spriteRenderer.flipX = facingRight != _spriteFacesRight;
        }

        private void OnDisable()
        {
            if (_motor == null) return;
            _motor.Landed -= OnLanded;
        }

        private void OnValidate()
        {
            // Visual is a child of Karl, so the movement components sit on the parent.
            if (_motor == null) _motor = GetComponentInParent<PlayerMotor>();
            if (_controller == null) _controller = GetComponentInParent<PlayerController>();
        }

        private void OnLanded(float impactSpeed)
        {
            _animator.SetTrigger(LandHash);
        }
    }
}
