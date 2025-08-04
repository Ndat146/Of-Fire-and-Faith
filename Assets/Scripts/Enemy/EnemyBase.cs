// File: EnemyBase.cs
using UnityEngine;
using System.Collections;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class EnemyBase : CombatController // ✨ Kế thừa từ CombatController
{
    [Header("AI Settings")]
    [SerializeField] private float visionRange = 10f;
    [SerializeField] [Range(0, 360)] private float visionAngle = 90f;
    [SerializeField] private float attackRange = 2f;
    [SerializeField] private LayerMask visionObstacleLayer; // Layer của tường, đất...

    [Header("Enemy Skills")]
    [Tooltip("Danh sách các kỹ năng Enemy có thể sử dụng")]
    [SerializeField] private SkillData[] skills;
    [SerializeField] private float attackCooldown = 2f;

    // Components
    private Transform player;
    private Rigidbody2D rb;

    // State
    private bool canAttack = true;
    private bool isPlayerInVision = false;
    private RoomManager roomManager; // Biến này vẫn giữ lại từ script gốc

// ✨ THÊM LẠI PHƯƠNG THỨC NÀY
    public void SetRoomManager(RoomManager manager)
    {
        roomManager = manager;
    }

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }

    protected override void Start()
    {
        // Không gọi base.Start() vì Enemy sẽ lấy chỉ số từ MonsterData
        if (monsterData != null)
        {
            InitializeFromData();
        }
        else
        {
            Debug.LogError($"Chưa gán MonsterData cho {gameObject.name}");
        }

        DisableAllHitboxes();

        if (player == null)
        {
            Debug.LogError("AI của Enemy không tìm thấy Player trong Scene!", this);
            this.enabled = false;
        }
    }

    // ♻️ Sửa đổi OnHitboxCollision để chỉ gây sát thương lên "Player"
    public override void OnHitboxCollision(Hurtbox hurtbox)
    {
        if (hurtbox.healthSystem.gameObject.CompareTag("Player"))
        {
            base.OnHitboxCollision(hurtbox);
        }
    }
    
    // Giữ lại từ script cũ của bạn
    [Header("Data (From old script)")]
    public MonsterData monsterData;

    public void InitializeFromData()
    {
        this.stats = monsterData.characterData; // ✨ Lấy core data từ monster data
        this.skills = monsterData.skills; // ✨ Lấy skills từ monster data

        healthSystem.Initialize(stats.maxHealth);
    }
    
    // UPDATE GIỜ LÀ BỘ NÃO CỦA AI
    protected virtual void Update()
    {
        if (IsDead || player == null) return;

        // 1. Kiểm tra tầm nhìn và khoảng cách
        isPlayerInVision = CheckPlayerInVision();
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        bool inAttackRange = distanceToPlayer <= this.attackRange;

        // 2. "Bơm" kết quả vào Animator
        anim.SetBool("isPlayerInVision", isPlayerInVision);
        anim.SetBool("isPlayerInAttackRange", inAttackRange);
        
        // 3. Logic hành động
        if (inAttackRange && isPlayerInVision && canAttack)
        {
            PerformAttack();
        }
    }

    // ✨ HÀM KIỂM TRA TẦM NHÌN HÌNH NÓN MỚI
    private bool CheckPlayerInVision()
    {
        if (player == null) return false;

        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        // Bước 1: Kiểm tra xem player có trong tầm xa không
        if (distanceToPlayer > visionRange)
        {
            return false;
        }

        // Bước 2: Kiểm tra xem player có trong góc nhìn không
        Vector2 forwardDirection = transform.right * Mathf.Sign(transform.localScale.x);
        float angle = Vector2.Angle(forwardDirection, directionToPlayer);

        if (angle > visionAngle / 2)
        {
            return false;
        }

        // Bước 3: Kiểm tra xem có vật cản nào không (Raycast)
        RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToPlayer, distanceToPlayer, visionObstacleLayer);

        // Nếu raycast va phải vật cản (hit không phải null) thì player không trong tầm nhìn
        if (hit.collider != null)
        {
            // Debug.DrawRay(transform.position, directionToPlayer * distanceToPlayer, Color.red);
            return false;
        }

        // Nếu qua hết các bài kiểm tra, player đang trong tầm nhìn
        // Debug.DrawRay(transform.position, directionToPlayer * distanceToPlayer, Color.green);
        return true;
    }

    // Gọi hàm này từ StateMachineBehaviour (ChaseBehaviour)
    public void MoveTowardsPlayer()
    {
        if (IsDead || player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * stats.moveSpeed, rb.linearVelocity.y);

        // Lật mặt
        if (direction.x > 0 && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
        }
        else if (direction.x < 0 && transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }
    
    private void PerformAttack()
    {
        if (skills == null || skills.Length == 0) return;

        // Chọn một skill ngẫu nhiên để thực hiện
        int skillIndex = Random.Range(0, skills.Length);
        ExecuteSkill(skills[skillIndex]);
        
        // Bắt đầu cooldown
        StartCoroutine(AttackCooldownRoutine());
    }
    
    private IEnumerator AttackCooldownRoutine()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackCooldown);
        canAttack = true;
    }

    protected override void HandleDeath()
    {
        base.HandleDeath();
        // Thêm logic riêng của Enemy khi chết
        // Ví dụ: thông báo cho RoomManager
    }

    protected virtual void OnDrawGizmosSelected()
    {
        // Vẽ tầm tấn công (giữ nguyên)
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);

        // ✨ Đoạn code mới để vẽ tầm nhìn hình nón
#if UNITY_EDITOR // Chỉ chạy đoạn code này trong Unity Editor
        Handles.color = Color.yellow;
        Vector3 forward = transform.right * Mathf.Sign(transform.localScale.x);
        Vector3 position = transform.position;

        // Vẽ 2 đường thẳng biên của hình nón
        Vector3 rightBoundary = Quaternion.Euler(0, 0, visionAngle / 2) * forward;
        Vector3 leftBoundary = Quaternion.Euler(0, 0, -visionAngle / 2) * forward;
        Gizmos.DrawLine(position, position + rightBoundary * visionRange);
        Gizmos.DrawLine(position, position + leftBoundary * visionRange);

        // Sử dụng Handles.DrawWireArc để vẽ cung tròn nối 2 đường biên
        Handles.DrawWireArc(position, Vector3.forward, leftBoundary, visionAngle, visionRange);
#endif
    }
}