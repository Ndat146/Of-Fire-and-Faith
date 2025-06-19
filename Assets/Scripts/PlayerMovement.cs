using UnityEngine;
using System.Collections;

// Yêu cầu Player phải có các component này
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]

public class PlayerMovement : MonoBehaviour
{
    // === PUBLIC VARIABLES ===
    [Header("Movement Settings")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f;
    public float jumpForce = 12f;
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;

    [Header("Ground Check")]
    // THAY ĐỔI: Sử dụng Vector2 offset thay vì Transform
    public Vector2 groundCheckOffset = new Vector2(0f, -0.5f); 
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;

    // === PRIVATE VARIABLES ===
    private Rigidbody2D rb;
    private Animator anim;
    private PlayerCombat combat;

    private float moveInput;
    private bool isRunning = false;
    private bool isFacingRight = true;
    public bool isGrounded;
    private bool isDashing = false;
    
    // === UNITY METHODS ===
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        combat = GetComponent<PlayerCombat>();
    }

    void Update()
    {
        if (isDashing) return;

        moveInput = Input.GetAxisRaw("Horizontal");
        isRunning = Input.GetKey(KeyCode.LeftShift);

        if (Input.GetButtonDown("Jump") && isGrounded)
        {
            Jump();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            StartCoroutine(Dash());
        }

        UpdateAnimatorParameters();

        if (moveInput > 0 && !isFacingRight)
        {
            Flip();
        }
        else if (moveInput < 0 && isFacingRight)
        {
            Flip();
        }
    }

    void FixedUpdate()
    {
        if (isDashing) return;

        bool wasGrounded = isGrounded;

        // THAY ĐỔI: Tính toán vị trí kiểm tra mặt đất
        Vector2 checkPosition = (Vector2)transform.position + groundCheckOffset;
        isGrounded = Physics2D.OverlapCircle(checkPosition, groundCheckRadius, groundLayer);

        if (!wasGrounded && isGrounded)
        {
            combat.ResetAirAttack();
        }

        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);
    }
    
    // === CUSTOM METHODS ===

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        anim.SetTrigger("Jump");
    }

    private IEnumerator Dash()
    {
        isDashing = true;
        anim.SetTrigger("Dash");
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        rb.linearVelocity = new Vector2(transform.localScale.x * dashSpeed, 0f);

        yield return new WaitForSeconds(dashDuration);

        rb.gravityScale = originalGravity;
        isDashing = false;
    }

    private void UpdateAnimatorParameters()
    {
        anim.SetFloat("Speed", Mathf.Abs(moveInput));
        anim.SetBool("IsRunning", isRunning);
        anim.SetBool("IsGrounded", isGrounded);
        anim.SetFloat("VerticalVelocity", rb.linearVelocity.y);
    }

    private void Flip()
    {
        isFacingRight = !isFacingRight;
        Vector3 scaler = transform.localScale;
        scaler.x *= -1;
        transform.localScale = scaler;
    }

    // THAY ĐỔI: Vẽ gizmo để dễ dàng tinh chỉnh groundCheck trong Editor
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        // Tính toán vị trí để vẽ gizmo dựa trên offset
        Vector2 checkPosition = (Vector2)transform.position + groundCheckOffset;
        Gizmos.DrawWireSphere(checkPosition, groundCheckRadius);
    }
}