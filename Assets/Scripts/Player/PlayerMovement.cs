using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.EventSystems;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Animator))]
[RequireComponent(typeof(PlayerCombat))]
public class PlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float runSpeed = 6f; 
    public float jumpForce = 12f;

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
    private bool isSpawning = false;

    // ✨ MỚI: Biến cho Double Jump
    private int jumpCount = 1;
    private int maxJumpCount = 1; // Mặc định 1, tăng lên 2 cho Double Jump

    // ✨ MỚI: Biến để lưu chỉ số layer của Player và Enemy
    private int playerLayer;
    private int enemyLayerIndex;
    private List<Collider2D> hurtboxColliders = new List<Collider2D>();
    
    // private UIMovementButton leftButton;
    // private UIMovementButton rightButton;
    //audio
    public AudioSource footstepSource;
    
    private float originalRunSpeed; // ✨ Lưu tốc độ gốc
    private Coroutine slowCoroutine;
    
    [Header("Controls")]
    private Joystick joystick;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        combat = GetComponent<PlayerCombat>();

        originalRunSpeed = runSpeed;
        
        playerLayer = gameObject.layer;
        foreach (var hurtbox in GetComponentsInChildren<Hurtbox>())
        {
            hurtboxColliders.Add(hurtbox.GetComponent<Collider2D>());
        }
    }
    
    private void Start()
    {
        // ✨ KHI PLAYER ĐƯỢC SINH RA, NÓ SẼ TỰ ĐI TÌM CẦU NỐI UI
        // UIInputBridge inputBridge = FindObjectOfType<UIInputBridge>();
        // if (inputBridge != null)
        // {
        //     leftButton = inputBridge.leftButton;
        //     rightButton = inputBridge.rightButton;
        // }
        // else
        // {
        //     Debug.LogError("Không tìm thấy UIInputBridge trong Scene! Các nút di chuyển sẽ không hoạt động.");
        // }
        joystick = FindObjectOfType<Joystick>();

        // Kiểm tra để báo lỗi nếu không tìm thấy
        if (joystick == null)
        {
            Debug.LogError("Không tìm thấy Joystick nào trong Scene! Hãy thêm prefab Joystick vào Canvas.");
        }
    }

    void Update()
    {
        if (MobileControlManager.IsInEditMode || isDashing || !canMove || combat.IsDead || combat.isHurt)
        {
            moveInput = 0;
            return;
        }
        else
        {
            float keyboardInput = Input.GetAxisRaw("Horizontal");

            if (keyboardInput != 0)
            {
                moveInput = keyboardInput;
                if (moveInput > 0 && !isFacingRight) Flip();
                else if (moveInput < 0 && isFacingRight) Flip();
            }
            // ✨ LOGIC "POLLING" MỚI CHO VIỆC DI CHUYỂN
            // if (rightButton != null && rightButton.IsPressed)
            // {
            //     moveInput = 1;
            //     if (!isFacingRight) Flip();
            // }
            // else if (leftButton != null && leftButton.IsPressed)
            // {
            //     moveInput = -1;
            //     if (isFacingRight) Flip();
            // }
            // else
            // {
            //     moveInput = 0;
            // }
            else if (joystick != null && joystick.Horizontal != 0)
            {
                // Nếu không thì dùng joystick
                moveInput = joystick.Horizontal;
            }
            else
            {
                moveInput = 0;
            }

            // Xoay nhân vật (Flip)
            if (moveInput > 0 && !isFacingRight) Flip();
            else if (moveInput < 0 && isFacingRight) Flip();
        }
        HandleFootstepSounds();
        UpdateAnimatorParameters();
    }

    private void HandleFootstepSounds()
    {
        if (moveInput != 0 && isGrounded)
        {
            if (footstepSource != null && !footstepSource.isPlaying)
            {
                footstepSource.Play();
            }
        }
        else
        {
            if (footstepSource != null && footstepSource.isPlaying)
            {
                footstepSource.Stop();
            }
        }
    }

    void FixedUpdate()
    {
        if (isDashing || combat.IsDead)
        {
            if (!isDashing) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            return;
        }

        bool wasGrounded = isGrounded;
        Vector2 checkPosition = (Vector2)transform.position + groundCheckOffset;
        isGrounded = Physics2D.OverlapCircle(checkPosition, groundCheckRadius, groundLayer);

        if (!wasGrounded && isGrounded)
        {
            if (isSpawning)
            {
                anim.SetTrigger("SpawnLand");
                LockMovement(false);
                isSpawning = false;
            }
            // ✨ MỚI: Reset jumpCount khi chạm đất
            jumpCount = maxJumpCount;
        }
    
        if (canMove)
        {
            float currentSpeed = runSpeed;
            rb.linearVelocity = new Vector2(moveInput * currentSpeed, rb.linearVelocity.y);
        }
        else
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }
    }
    
    private void OnEnable()
    {
        PlayerInputManager.OnJumpPressed += StartJump;
    }

    private void OnDisable()
    {
        PlayerInputManager.OnJumpPressed -= StartJump;
    }

    public void InitiateSpawnSequence()
    {
        isSpawning = true;
        LockMovement(true); 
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
    
    public void StartJump()
    {
        if (!PlayerInputManager.isInputEnabled || combat.IsDead) return;
        // ✨ SỬA: Kiểm tra jumpCount thay vì chỉ isGrounded
        if (jumpCount > 0 && canMove)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            jumpCount--;
            anim.SetTrigger("Jump");
            AudioManager.Instance.Play("PlayerJump");
        }
    }

    public void PerformDash(SkillData dashData)
    {
        if (!isDashing && canMove)
        {
            StartCoroutine(DashCoroutine(dashData.dashSpeed, dashData.dashDuration));
        }
    }

    private IEnumerator DashCoroutine(float speed, float duration)
    {
        isDashing = true;
        anim.SetTrigger("Dash");
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;

        foreach (var collider in hurtboxColliders)
        {
            if (collider != null) collider.enabled = false;
        }

        try
        {
            rb.linearVelocity = new Vector2(transform.localScale.x * speed, 0f);
            yield return new WaitForSeconds(duration);
        }
        finally
        {
            rb.gravityScale = originalGravity;
            isDashing = false;
            foreach (var collider in hurtboxColliders)
            {
                if (collider != null) collider.enabled = true;
            }
        }
    }

    private void LockMovement(bool lockState)
    {
        canMove = !lockState;
    }

    public void DisablePlayerMovement()
    {
        LockMovement(true);
    }

    public void EnablePlayerMovement()
    {
        LockMovement(false);
    }
    
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector2 checkPosition = (Vector2)transform.position + groundCheckOffset;
        Gizmos.DrawWireSphere(checkPosition, groundCheckRadius);
    }

    public void ApplySpeedDebuff(float multiplier, float duration)
    {
        if (slowCoroutine != null)
        {
            StopCoroutine(slowCoroutine);
        }
        slowCoroutine = StartCoroutine(SlowCoroutine(multiplier, duration));
    }

    private IEnumerator SlowCoroutine(float multiplier, float duration)
    {
        Debug.Log($"Player bị làm chậm! Tốc độ giảm còn {multiplier * 100}%.");
        runSpeed = originalRunSpeed * multiplier;
        yield return new WaitForSeconds(duration);
        Debug.Log("Debuff làm chậm kết thúc. Tốc độ trở lại bình thường.");
        runSpeed = originalRunSpeed;
        slowCoroutine = null;
    }

    // ✨ MỚI: Hàm public để set maxJumpCount cho Double Jump
    public void SetMaxJumpCount(int count)
    {
        maxJumpCount = count;
        jumpCount = maxJumpCount; // Reset jumpCount khi thay đổi
        Debug.Log($"Set maxJumpCount = {maxJumpCount}");
    }
}