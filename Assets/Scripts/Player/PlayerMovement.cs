using UnityEngine;
using System.Collections;
[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerCombat))]

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float walkSpeed = 3f;
    public float runSpeed = 6f; 
    public float jumpForce = 12f;
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f; 

    [Header("Ground Check")]
    public Vector2 groundCheckOffset = new Vector2(0f, -0.5f);
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    
    private Rigidbody2D rb;
    private Animator anim;
    private PlayerCombat combat;

    private float moveInput = 0f;
    private bool isRunning = false; 
    private bool isFacingRight = true;
    public bool isGrounded; 
    private bool isDashing = false;
    private bool canMove = true; 
    private float lastDashTime = -1f; 
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        combat = GetComponent<PlayerCombat>();
    }

    void Update()
    {
        if (isDashing || !canMove) return;

        // The isRunning flag is now controlled by UI buttons via public methods
        // instead of keyboard input.

        UpdateAnimatorParameters();
    }

    void FixedUpdate()
    {
        if (isDashing || !canMove) 
        {
            if(!isDashing) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            return;
        }

        bool wasGrounded = isGrounded;
        Vector2 checkPosition = (Vector2)transform.position + groundCheckOffset;
        isGrounded = Physics2D.OverlapCircle(checkPosition, groundCheckRadius, groundLayer);

        if (!wasGrounded && isGrounded)
        {
            combat.ResetAirAttack();
        }

        // The speed will now switch between walkSpeed and runSpeed based on the isRunning flag.
        float currentSpeed = isRunning ? runSpeed : walkSpeed;
        rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);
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
        transform.localScale = new Vector3(transform.localScale.x * -1, transform.localScale.y, transform.localScale.z);
    }


    public void OnMoveInput(int direction)
    {
        moveInput = direction;
        if (direction > 0 && !isFacingRight) Flip();
        else if (direction < 0 && isFacingRight) Flip();
    }

    public void StartJump()
    {
        if (isGrounded && canMove)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            anim.SetTrigger("Jump");
        }
    }
    
    public void StartRunning()
    {
        if (canMove)
        {
            isRunning = true;
        }
    }

    public void StopRunning()
    {
        isRunning = false;
    }

    public void StartDash()
    {
        if (canMove && !isDashing && Time.time >= lastDashTime + dashCooldown)
        {
            lastDashTime = Time.time; 
            StartCoroutine(DashCoroutine());
        }
    }

    private IEnumerator DashCoroutine()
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
    public void LockMovement(bool lockState)
    {
        canMove = !lockState;
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector2 checkPosition = (Vector2)transform.position + groundCheckOffset;
        Gizmos.DrawWireSphere(checkPosition, groundCheckRadius);
    }
}
