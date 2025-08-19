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
    private bool isSpawning = false;

    // ✨ MỚI: Biến để lưu chỉ số layer của Player và Enemy
    private int playerLayer;
    private int enemyLayerIndex;
    private List<Collider2D> hurtboxColliders = new List<Collider2D>();

    
    private UIMovementButton leftButton;
    private UIMovementButton rightButton;
    //audio
    public AudioSource footstepSource;
    
    private float originalRunSpeed; // ✨ THÊM MỚI: Để lưu tốc độ gốc
    private Coroutine slowCoroutine;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        anim = GetComponent<Animator>();
        combat = GetComponent<PlayerCombat>();

        originalRunSpeed = runSpeed;
        
        playerLayer = gameObject.layer;
        // Chuyển đổi LayerMask thành một chỉ số layer đơn lẻ
        enemyLayerIndex = (int)Mathf.Log(enemyLayer.value, 2);
        foreach (var hurtbox in GetComponentsInChildren<Hurtbox>())
        {
            hurtboxColliders.Add(hurtbox.GetComponent<Collider2D>());
        }
    }
    
    private void Start()
    {
        // ✨ KHI PLAYER ĐƯỢC SINH RA, NÓ SẼ TỰ ĐI TÌM CẦU NỐI UI
        UIInputBridge inputBridge = FindObjectOfType<UIInputBridge>();
        if (inputBridge != null)
        {
            leftButton = inputBridge.leftButton;
            rightButton = inputBridge.rightButton;
        }
        else
        {
            Debug.LogError("Không tìm thấy UIInputBridge trong Scene! Các nút di chuyển sẽ không hoạt động.");
        }
    }

    void Update()
    {
        if (MobileControlManager.IsInEditMode || isDashing || !canMove || combat.IsDead || combat.isHurt)
        {
            moveInput = 0;
        }
        else
        {
            float keyboardInput = Input.GetAxisRaw("Horizontal");

            if (keyboardInput != 0)
            {
                // Nếu có nhấn phím, dùng giá trị từ bàn phím
                moveInput = keyboardInput;
                if (moveInput > 0 && !isFacingRight) Flip();
                else if (moveInput < 0 && isFacingRight) Flip();
            }
            // ✨ LOGIC "POLLING" MỚI CHO VIỆC DI CHUYỂN
            if (rightButton != null && rightButton.IsPressed)
            {
                moveInput = 1;
                if (!isFacingRight) Flip();
            }
            else if (leftButton != null && leftButton.IsPressed)
            {
                moveInput = -1;
                if (isFacingRight) Flip();
            }
            else
            {
                moveInput = 0;
            }
        }
        HandleFootstepSounds();
        UpdateAnimatorParameters();
    }
    private void HandleFootstepSounds()
    {
        // Nếu người chơi đang di chuyển trên mặt đất
        if (moveInput != 0 && isGrounded)
        {
            // và nếu âm thanh chưa được phát, thì hãy phát nó
            if (footstepSource != null && !footstepSource.isPlaying)
            {
                footstepSource.Play();
            }
        }
        // Ngược lại (nếu người chơi đứng yên hoặc đang nhảy)
        else
        {
            // và nếu âm thanh đang phát, thì hãy tắt nó đi
            if (footstepSource != null && footstepSource.isPlaying)
            {
                footstepSource.Stop();
            }
        }
    }
    void FixedUpdate()
    {
        if (isDashing || combat.IsDead) // Không cần check canMove ở đây nữa
        {
            if(!isDashing) rb.linearVelocity = new Vector2(0, rb.linearVelocity.y); 
            return;
        }

        bool wasGrounded = isGrounded;
        Vector2 checkPosition = (Vector2)transform.position + groundCheckOffset;
        isGrounded = Physics2D.OverlapCircle(checkPosition, groundCheckRadius, groundLayer);

        // ✨ LOGIC QUAN TRỌNG NHẤT NẰM Ở ĐÂY
        // Nếu trước đó đang ở trên không, và bây giờ vừa chạm đất
        if (!wasGrounded && isGrounded)
        {
            // Kiểm tra xem có phải là lần đáp đất ĐẶC BIỆT không
            if (isSpawning)
            {
                // Kích hoạt animation đáp đất đặc biệt
                anim.SetTrigger("SpawnLand");
            
                // Mở khóa di chuyển sau khi đáp đất
                LockMovement(false);

                // Reset cờ để lần sau sẽ là đáp đất bình thường
                isSpawning = false;
            }
            else
            {
                // Đây là những lần đáp đất bình thường sau này (từ cú nhảy)
                // Bạn có thể đặt Trigger cho animation đáp đất bình thường ở đây nếu muốn
                // Ví dụ: anim.SetTrigger("NormalLand");
            }
        }
    
        // Logic di chuyển ngang chỉ hoạt động khi canMove là true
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
        // Khi Player được bật lên (hoặc được tạo ra), nó bắt đầu lắng nghe
        PlayerInputManager.OnJumpPressed += StartJump;
        PlayerInputManager.OnDashPressed += StartDash;
    }

    private void OnDisable()
    {
        // Khi Player bị tắt (hoặc bị hủy), nó ngừng lắng nghe để tránh lỗi
        PlayerInputManager.OnJumpPressed -= StartJump;
        PlayerInputManager.OnDashPressed -= StartDash;
    }
    public void InitiateSpawnSequence()
    {
        isSpawning = true;
        // Tạm thời khóa di chuyển khi đang rơi để tránh người chơi lướt ngang trên không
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
        if (!PlayerInputManager.isInputEnabled) return;
        if (combat.IsDead) return;
        if (isGrounded && canMove)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            anim.SetTrigger("Jump");
           // AudioManager.Instance.Play("PlayerJump");

        }
    }

    public void StartDash()
    {
        if (!PlayerInputManager.isInputEnabled) return;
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
        //AudioManager.Instance.Play("PlayerRoll");
        float originalGravity = rb.gravityScale;
        rb.gravityScale = 0f;

        // ✨ LOGIC MỚI: TẠO I-FRAMES
        // Vô hiệu hóa tất cả các hurtbox để trở nên bất tử
        foreach (var collider in hurtboxColliders)
        {
            if (collider != null) collider.enabled = false;
        }
    
        try
        {
            // Di chuyển nhân vật
            rb.linearVelocity = new Vector2(transform.localScale.x * dashSpeed, 0f);
            yield return new WaitForSeconds(dashDuration);
        }
        finally // ✨ Khối finally đảm bảo code bên trong LUÔN được thực thi, kể cả khi coroutine bị dừng đột ngột
        {
            // Khôi phục trạng thái
            rb.gravityScale = originalGravity;
            isDashing = false;

            // Kích hoạt lại tất cả các hurtbox, kết thúc trạng thái bất tử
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

// ✨ TẠO 2 HÀM PUBLIC TRUNG GIAN NÀY ✨

// Hàm này sẽ được gọi từ Animation Event để KHÓA di chuyển
    public void DisablePlayerMovement()
    {
        // Nó sẽ gọi hàm gốc với giá trị true
        LockMovement(true);
    }

// Hàm này sẽ được gọi từ Animation Event để MỞ KHÓA di chuyển
    public void EnablePlayerMovement()
    {
        // Nó sẽ gọi hàm gốc với giá trị false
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
        // Nếu đang bị làm chậm, hãy dừng coroutine cũ trước
        if (slowCoroutine != null)
        {
            StopCoroutine(slowCoroutine);
        }
        // Bắt đầu coroutine mới
        slowCoroutine = StartCoroutine(SlowCoroutine(multiplier, duration));
    }

    private IEnumerator SlowCoroutine(float multiplier, float duration)
    {
        Debug.Log($"Player bị làm chậm! Tốc độ giảm còn {multiplier * 100}%.");
        // Giảm tốc độ hiện tại
        runSpeed = originalRunSpeed * multiplier;

        // TODO: Có thể thêm hiệu ứng hình ảnh/âm thanh cho debuff ở đây

        // Chờ hết thời gian debuff
        yield return new WaitForSeconds(duration);

        // Khôi phục lại tốc độ gốc
        Debug.Log("Debuff làm chậm kết thúc. Tốc độ trở lại bình thường.");
        runSpeed = originalRunSpeed;
        
        // TODO: Tắt hiệu ứng hình ảnh/âm thanh của debuff

        slowCoroutine = null; // Đánh dấu là đã xong
    }
}