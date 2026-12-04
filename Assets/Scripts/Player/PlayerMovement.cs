using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Basic 2D platformer movement for Karl: walking, running, jumping and ground detection.
/// Reads the Move / Jump / Run actions from the PlayerInput component's action asset
/// (PlayerControls) and applies movement through Rigidbody2D in FixedUpdate.
/// </summary>
[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody2D body;
    [SerializeField] private PlayerInput playerInput;
    [Tooltip("Sprite to flip when changing direction. Defaults to the SpriteRenderer on this object or its children.")]
    [SerializeField] private SpriteRenderer spriteRenderer;

    [Header("Movement")]
    [SerializeField, Min(0f)] private float walkSpeed = 4f;
    [SerializeField, Min(0f)] private float runSpeed = 7f;

    [Header("Jumping")]
    [Tooltip("Upward impulse applied when jumping.")]
    [SerializeField, Min(0f)] private float jumpForce = 10f;
    [Tooltip("A jump pressed up to this many seconds before landing still triggers on landing. 0 disables buffering.")]
    [SerializeField, Min(0f)] private float jumpBufferTime = 0.1f;
    [Tooltip("After jumping, ground detection is ignored for this long so the player can't jump twice while the ground check still overlaps the floor.")]
    [SerializeField, Min(0f)] private float groundCheckLockout = 0.1f;

    [Header("Ground Detection")]
    [SerializeField] private Transform groundCheck;
    [Tooltip("Only colliders on these layers count as ground.")]
    [SerializeField] private LayerMask groundLayer;
    [SerializeField, Min(0.01f)] private float groundCheckRadius = 0.15f;

    [Header("Input Action Names")]
    [SerializeField] private string moveActionName = "Move";
    [SerializeField] private string jumpActionName = "Jump";
    [SerializeField] private string runActionName = "Run";

    private InputAction moveAction;
    private InputAction jumpAction;
    private InputAction runAction;

    private float horizontalInput;
    private bool runHeld;
    private float lastJumpPressedTime = float.NegativeInfinity;
    private float lastJumpTime = float.NegativeInfinity;
    private bool isConfigured;

    // Read-only state for future animation / other systems.
    public bool IsGrounded { get; private set; }
    public bool IsRunning => runHeld && Mathf.Abs(horizontalInput) > 0.01f;
    public bool IsFacingRight { get; private set; } = true;
    public float HorizontalInput => horizontalInput;
    public Vector2 Velocity => body != null ? body.linearVelocity : Vector2.zero;

    private void Reset()
    {
        body = GetComponent<Rigidbody2D>();
        playerInput = GetComponent<PlayerInput>();
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        Transform found = transform.Find("GroundCheck");
        if (found != null) groundCheck = found;
        int ground = LayerMask.NameToLayer("Ground");
        if (ground >= 0) groundLayer = 1 << ground;
    }

    private void Awake()
    {
        if (body == null) body = GetComponent<Rigidbody2D>();
        if (playerInput == null) playerInput = GetComponent<PlayerInput>();
        if (spriteRenderer == null) spriteRenderer = GetComponentInChildren<SpriteRenderer>();

        if (body == null)
        {
            Debug.LogError($"{nameof(PlayerMovement)} on '{name}': no Rigidbody2D found. Movement disabled.", this);
            enabled = false;
            return;
        }

        if (playerInput == null || playerInput.actions == null)
        {
            Debug.LogError($"{nameof(PlayerMovement)} on '{name}': no PlayerInput component (or it has no Actions asset). Movement disabled.", this);
            enabled = false;
            return;
        }

        moveAction = FindAction(moveActionName);
        jumpAction = FindAction(jumpActionName);
        runAction = FindAction(runActionName);

        if (moveAction == null)
        {
            Debug.LogError($"{nameof(PlayerMovement)} on '{name}': Move action is required. Movement disabled.", this);
            enabled = false;
            return;
        }

        if (spriteRenderer == null)
            Debug.LogWarning($"{nameof(PlayerMovement)} on '{name}': no SpriteRenderer found; sprite will not flip.", this);

        if (groundCheck == null)
            Debug.LogWarning($"{nameof(PlayerMovement)} on '{name}': Ground Check Transform not assigned; using the collider's bottom instead.", this);

        if (groundLayer.value == 0)
            Debug.LogWarning($"{nameof(PlayerMovement)} on '{name}': Ground Layer is empty; the player will never be grounded and cannot jump.", this);
        else if ((groundLayer.value & (1 << gameObject.layer)) != 0)
            Debug.LogWarning($"{nameof(PlayerMovement)} on '{name}': Ground Layer includes the player's own layer; the player may detect itself as ground.", this);

        if (spriteRenderer != null) IsFacingRight = !spriteRenderer.flipX;
        isConfigured = true;
    }

    private InputAction FindAction(string actionName)
    {
        if (string.IsNullOrWhiteSpace(actionName))
        {
            Debug.LogWarning($"{nameof(PlayerMovement)} on '{name}': an Input Action name is empty.", this);
            return null;
        }

        // Prefer the PlayerInput's current map, then fall back to a search of the whole asset.
        InputAction action = playerInput.currentActionMap?.FindAction(actionName)
                             ?? playerInput.actions.FindAction(actionName, throwIfNotFound: false);

        if (action == null)
            Debug.LogWarning($"{nameof(PlayerMovement)} on '{name}': Input Action '{actionName}' not found in '{playerInput.actions.name}'.", this);

        return action;
    }

    private void Update()
    {
        if (!isConfigured) return;

        horizontalInput = moveAction.ReadValue<Vector2>().x;
        runHeld = runAction != null && runAction.IsPressed();

        // WasPressedThisFrame fires once per press, so holding Space never re-triggers a jump.
        if (jumpAction != null && jumpAction.WasPressedThisFrame())
            lastJumpPressedTime = Time.time;

        UpdateFacing();
    }

    private void FixedUpdate()
    {
        if (!isConfigured) return;

        IsGrounded = CheckGrounded();

        float speed = runHeld ? runSpeed : walkSpeed;
        Vector2 velocity = body.linearVelocity;
        velocity.x = horizontalInput * speed; // vertical velocity is preserved
        body.linearVelocity = velocity;

        TryJump();
    }

    private void TryJump()
    {
        bool jumpRequested = Time.time - lastJumpPressedTime <= Mathf.Max(jumpBufferTime, Time.fixedDeltaTime);
        if (!jumpRequested || !IsGrounded) return;

        // Zero vertical velocity first so every jump reaches the same height.
        body.linearVelocity = new Vector2(body.linearVelocity.x, 0f);
        body.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);

        lastJumpTime = Time.time;
        lastJumpPressedTime = float.NegativeInfinity; // consume the request
        IsGrounded = false;
    }

    private bool CheckGrounded()
    {
        // Ignore ground contact right after jumping: the check circle still overlaps the floor for a few physics steps.
        if (Time.time - lastJumpTime < groundCheckLockout) return false;
        if (groundLayer.value == 0) return false;

        return Physics2D.OverlapCircle(GetGroundCheckPosition(), groundCheckRadius, groundLayer) != null;
    }

    private Vector2 GetGroundCheckPosition()
    {
        if (groundCheck != null) return groundCheck.position;

        Collider2D col = GetComponent<Collider2D>();
        if (col != null) return new Vector2(col.bounds.center.x, col.bounds.min.y);
        return transform.position;
    }

    private void UpdateFacing()
    {
        // Keep the current direction when there's no horizontal input.
        if (Mathf.Abs(horizontalInput) < 0.01f) return;

        IsFacingRight = horizontalInput > 0f;
        if (spriteRenderer != null) spriteRenderer.flipX = !IsFacingRight;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Application.isPlaying && IsGrounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(GetGroundCheckPosition(), groundCheckRadius);
    }
}
