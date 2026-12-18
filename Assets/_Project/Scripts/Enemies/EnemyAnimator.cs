using UnityEngine;

namespace EyesOfTheState.Enemies
{
    /// <summary>
    /// Visual only: copies the guard's speed and look-around phase into the Animator and flips the sprite to his
    /// facing direction. Lives on the <c>Visual</c> child. Works without an Animator Controller (placeholder sprite)
    /// by only flipping.
    /// </summary>
    [DisallowMultipleComponent]
    [RequireComponent(typeof(SpriteRenderer))]
    public sealed class EnemyAnimator : MonoBehaviour
    {
        // Must match the parameter names in Guard_Animator.controller.
        private static readonly int SpeedXHash = Animator.StringToHash("SpeedX");
        private static readonly int IsLookingAroundHash = Animator.StringToHash("IsLookingAround");

        [Header("References (on the Guard root)")]
        [SerializeField] private EnemyMotor _motor;

        [Tooltip("Optional. Drives the look-around animation during Search / Investigate. Fills itself from the parent.")]
        [SerializeField] private EnemyBrain _brain;

        [Header("Sprite")]
        [Tooltip("Tick if the guard faces right in the sprite sheets. Used to decide when to flip.")]
        [SerializeField] private bool _spriteFacesRight = true;

        private Animator _animator;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _spriteRenderer = GetComponent<SpriteRenderer>();
            _animator = GetComponent<Animator>(); // optional until guard sprite sheets exist

            if (_motor == null)
            {
                Debug.LogError($"{nameof(EnemyAnimator)} on '{name}': Motor not assigned. Disabled.", this);
                enabled = false;
            }
        }

        private void Update()
        {
            if (_animator != null && _animator.runtimeAnimatorController != null)
            {
                _animator.SetFloat(SpeedXHash, Mathf.Abs(_motor.Velocity.x));
                if (_brain != null) _animator.SetBool(IsLookingAroundHash, _brain.IsLookingAround);
            }

            bool facingRight = _motor.FacingDirection > 0;
            _spriteRenderer.flipX = facingRight != _spriteFacesRight;
        }

        private void OnValidate()
        {
            if (_motor == null) _motor = GetComponentInParent<EnemyMotor>();
            if (_brain == null) _brain = GetComponentInParent<EnemyBrain>();
        }
    }
}
