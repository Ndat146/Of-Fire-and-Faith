// File: EnemyBase.cs
using UnityEngine;
using System.Collections;
#if UNITY_EDITOR
using UnityEditor;
#endif
public enum AIState
{
    Idle,
    Chase,
    Attack,
    Flee,
    Summon
}
public class EnemyBase : CombatController // ✨ Kế thừa từ CombatController
{
    [Header("AI Settings")]
    [SerializeField] private float visionRange = 10f;
    [SerializeField] [Range(0, 360)] private float visionAngle = 90f;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] private LayerMask visionObstacleLayer; // Layer của tường, đất...

    [Header("Enemy Skills")]
    [Tooltip("Danh sách các kỹ năng Enemy có thể sử dụng")]
    [SerializeField]protected SkillData[] skills;
    // Components
    protected Transform player;
    protected HealthSystem playerHealthSystem;
    protected Rigidbody2D rb;
    public AIState currentState; // Biến để theo dõi trạng thái hiện tại

    private static readonly int StateID = Animator.StringToHash("State");

    // State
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
        
        // GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        // if (playerObj != null)
        // {
        //     player = playerObj.transform;
        //     playerHealthSystem = playerObj.GetComponent<HealthSystem>();
        // }
        player = GameObject.FindGameObjectWithTag("Player")?.transform;
    }
    public void Setup(Transform playerTransform)
    {
        player = playerTransform;
        if (player != null)
        {
            playerHealthSystem = player.GetComponent<HealthSystem>();
        }
        else
        {
            Debug.LogError($"Setup Enemy '{gameObject.name}' thất bại: playerTransform là null!");
        }
    }

    protected override void Start()
    {
        DisableAllHitboxes();
    }
    protected override void ExecuteSkill(SkillData skill)
    {
        // Logic dành riêng cho Enemy: Luôn xoay mặt về phía người chơi trước khi ra đòn
        if (player != null)
        {
            FaceDirection(player.position.x - transform.position.x);
        }
        
        // Gọi đến hàm ExecuteSkill của lớp cha (CombatController)
        // để xử lý các logic chung như cooldown, isAttacking, và trigger animation
        base.ExecuteSkill(skill);
    }
    // ♻️ Sửa đổi OnHitboxCollision để chỉ gây sát thương lên "Player"
    public override void OnHitboxCollision(Hurtbox hurtbox)
    {
        Debug.Log($"<color=orange>[DAMAGE LOGIC]</color> Enemy '{this.gameObject.name}' xử lý va chạm với '{hurtbox.gameObject.name}'.");

        if (hurtbox.healthSystem.gameObject.CompareTag("Player"))
        {
            Debug.Log($"<color=green>[DAMAGE LOGIC]</color> Mục tiêu là Player! Chuẩn bị gây sát thương.");
            base.OnHitboxCollision(hurtbox);
        }
        else
        {
            Debug.LogWarning($"<color=yellow>[DAMAGE DEBUG]</color> Mục tiêu không phải là Player. Bỏ qua.");
        }
    }
    
    // Giữ lại từ script cũ của bạn
    [Header("Data (From old script)")]
    public MonsterData monsterData;
    
    public void Initialize(CharacterStats coreDataToUse, SkillData[] skillsToUse)
    {
        // Gán trực tiếp dữ liệu được truyền vào từ spawner
        this.stats = coreDataToUse;
        this.skills = skillsToUse;

        if (this.stats == null)
        {
            Debug.LogError($"Lỗi: coreData chưa được gán cho {gameObject.name}");
            return;
        }

        healthSystem.Initialize(stats.maxHealth);
    }
    
    // UPDATE GIỜ LÀ BỘ NÃO CỦA AI
    protected virtual void Update()
    {
        if (IsDead || player == null || (playerHealthSystem != null && playerHealthSystem.isDead))
        {
            // Nếu chết hoặc không có người chơi, luôn ở trạng thái Idle
            currentState = AIState.Idle;
            SwitchState(currentState);
            return;
        }

        // Tính toán các điều kiện
        bool isPlayerInVision = CheckPlayerInVision();
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        bool isPlayerInAttackRange = distanceToPlayer <= this.attackRange;

        // ✨ LOGIC QUYẾT ĐỊNH TRẠNG THÁI
        switch (currentState)
        {
            case AIState.Idle:
                // Nếu đang Idle mà thấy người chơi, bắt đầu đuổi theo
                if (isPlayerInVision)
                {
                    currentState = AIState.Chase;
                }
                break;

            case AIState.Chase:
                // Nếu đang đuổi mà vào tầm đánh, chuyển sang trạng thái Tấn công
                if (isPlayerInAttackRange)
                {
                    currentState = AIState.Attack;
                }
                // Nếu đang đuổi mà mất dấu người chơi, quay về Idle
                else if (!isPlayerInVision)
                {
                    currentState = AIState.Idle;
                }
                break;

            case AIState.Attack:
                // Nếu đang trong trạng thái Tấn công mà người chơi chạy ra khỏi tầm,
                // ngay lập tức đuổi theo
                if (!isPlayerInAttackRange)
                {
                    currentState = AIState.Chase;
                }
                break;
        }

        // Sau khi đã quyết định, thực hiện hành động tương ứng
        SwitchState(currentState);
    }
    protected void SwitchState(AIState newState)
    {
        switch (newState)
        {
            case AIState.Idle:
                // Ở trạng thái Idle, không làm gì cả, chỉ đứng yên
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                anim.SetInteger(StateID, 0);
                break;

            case AIState.Chase:
                // Ở trạng thái Chase, di chuyển về phía người chơi
                MoveTowardsPlayer();
                anim.SetInteger(StateID, 1);
                break;

            case AIState.Attack:
                // Cố gắng tấn công. ExecuteSkill bên trong sẽ tự lo việc kiểm tra cooldown.
                AttemptToAttack();
                
                // KIỂM TRA MỚI:
                // Nếu quái đã từng tấn công (currentSkill != null)
                // và skill đó đang trong thời gian hồi...
                if (currentSkill != null && IsSkillOnCooldown(currentSkill))
                {
                    // ... thì cho nó chạy animation Idle để đứng chờ.
                    anim.SetInteger("State", 0);
                }
                break;
        }
    }
    
    public void AttemptToAttack()
    {
        // Quay mặt về phía người chơi
        if (player != null)
        {
            FaceDirection(player.position.x - transform.position.x);
        }

        PerformRandomAttack();
    }

    // ✨ HÀM KIỂM TRA TẦM NHÌN HÌNH NÓN MỚI
    protected bool CheckPlayerInVision()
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
    

// ✨ TÁCH LOGIC LẬT MẶT RA HÀM RIÊNG ĐỂ TÁI SỬ DỤNG
public void FaceDirection(float directionX)
{
    if (directionX > 0 && transform.localScale.x < 0)
    {
        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x), transform.localScale.y, transform.localScale.z);
    }
    else if (directionX < 0 && transform.localScale.x > 0)
    {
        transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
    }
}

// Sửa lại hàm MoveTowardsPlayer để dùng hàm FaceDirection
public void MoveTowardsPlayer()
{
    if (IsDead || player == null)
    {
        rb.linearVelocity = Vector2.zero;
        return;
    }

    Vector2 direction = (player.position - transform.position).normalized;
    rb.linearVelocity = new Vector2(direction.x * stats.moveSpeed, rb.linearVelocity.y);
    FaceDirection(direction.x); // Dùng hàm mới
}

private void PerformRandomAttack()
{
    if (skills == null || skills.Length == 0) return;
    int skillIndex = Random.Range(0, skills.Length);
        
    // Hàm ExecuteSkill của lớp cha sẽ tự động kiểm tra cooldown
    ExecuteSkill(skills[skillIndex]);
}
    
    
    protected override void HandleDeath()
    {
        Debug.LogError($"---!!! HANDLE DEATH !!!--- Hàm HandleDeath() vừa được gọi trên '{this.gameObject.name}'", this.gameObject);
        base.HandleDeath(); 

        // Thông báo cho RoomManager
        if (roomManager != null)
        {
            roomManager.OnMonsterDefeated(this.gameObject);
        }
    
        // Bước B: HẸN GIỜ HỦY ĐỐI TƯỢNG SAU 2 GIÂY
        Destroy(gameObject, 2f);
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