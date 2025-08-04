using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerCombat))]

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float runSpeed = 6f; 
    public float jumpForce = 12f;

    [Header("Dash Settings")] // ✨ MỚI: Gom nhóm cài đặt Dash
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;
    public LayerMask enemyLayer; // ✨ MỚI: Thêm LayerMask cho Enemy

    [Header("Ground Check")]
    public Vector2 groundCheckOffset = new Vector2(0f, -0.5f);
    public float groundCheckRadius = 0.2f;
    public LayerMask groundLayer;
    
    private Rigidbody2D rb;
    private Animator anim;
    private PlayerCombat combat;

    private float moveInput = 0f;
    private bool isFacingRight = true;
    public bool isGrounded; 
    private bool isDashing = false;
    private bool canMove = true; 
    private float lastDashTime = -1f; 

    // ✨ MỚI: Biến để lưu chỉ số layer của Player và Enemy
    private int playerLayer;
    private int enemyLayerIndex;
    
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        combat = GetComponent<PlayerCombat>();

        // ✨ MỚI: Lấy chỉ số layer khi bắt đầu
        playerLayer = gameObject.layer;
        // Chuyển đổi LayerMask thành một chỉ số layer đơn lẻ
        enemyLayerIndex = (int)Mathf.Log(enemyLayer.value, 2);
    }

    void Update()
    {
        if (isDashing || !canMove || combat.IsDead) return;
        UpdateAnimatorParameters();
    }

    void FixedUpdate()
    {
        if (isDashing || !canMove || combat.IsDead) 
        {
            if(!isDashing) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            return;
        }

        bool wasGrounded = isGrounded;
        Vector2 checkPosition = (Vector2)transform.position + groundCheckOffset;
        isGrounded = Physics2D.OverlapCircle(checkPosition, groundCheckRadius, groundLayer);
        
        float currentSpeed = runSpeed;
        rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);
    }

    private void UpdateAnimatorParameters()
    {
        anim.SetFloat("Speed", Mathf.Abs(moveInput * runSpeed));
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
        if (combat.IsDead) return;
        moveInput = direction;
        if (direction > 0 && !isFacingRight) Flip();
        else if (direction < 0 && isFacingRight) Flip();
    }

    public void StartJump()
    {
        if (combat.IsDead) return;
        if (isGrounded && canMove)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            anim.SetTrigger("Jump");
        }
    }

    public void StartDash()
    {
        if (combat.IsDead) return;
        if (canMove && !isDashing && Time.time >= lastDashTime + dashCooldown)
        {
            lastDashTime = Time.time;
            StartCoroutine(DashCoroutine());
        }
    }

    // 👇 THAY ĐỔI: Cập nhật Coroutine của Dash
    private IEnumerator DashCoroutine()
    {
        isDashing = true;
        anim.SetTrigger("Dash");
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;
        
        // Vô hiệu hóa va chạm với layer của Enemy
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayerIndex, true);

        rb.linearVelocity = new Vector2(transform.localScale.x * dashSpeed, 0f);
        
        yield return new WaitForSeconds(dashDuration);
        
        rb.gravityScale = originalGravity;
        isDashing = false;

        // Kích hoạt lại va chạm với layer của Enemy
        Physics2D.IgnoreLayerCollision(playerLayer, enemyLayerIndex, false);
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