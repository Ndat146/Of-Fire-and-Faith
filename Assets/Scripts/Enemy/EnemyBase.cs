// File: EnemyBase.cs (Phiên bản đã cập nhật)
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

public class EnemyBase : CombatController
{
    [Header("AI Settings")]
    [Tooltip("Kẻ địch này có khả năng bỏ chạy khi người chơi lại quá gần không?")]
    [SerializeField] protected bool canFlee = true;
    [SerializeField] private float visionRange = 10f;
    [SerializeField] [Range(0, 360)] private float visionAngle = 90f;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] protected float fleeDistance = 4f; // ✨ THÊM MỚI
    [SerializeField] private LayerMask visionObstacleLayer;

    [Header("Enemy Skills")]
    [SerializeField] protected SkillData[] skills;
    
    [HideInInspector] public int scoreToGive;
    [HideInInspector] public int goldToGive;
    
    // Components
    protected Transform player;
    protected HealthSystem playerHealthSystem;
    protected Rigidbody2D rb;
    public AIState currentState;

    private static readonly int StateID = Animator.StringToHash("State");
    private RoomManager roomManager;

    public void SetRoomManager(RoomManager manager)
    {
        roomManager = manager;
    }

    protected override void Awake()
    {
        base.Awake();
        rb = GetComponent<Rigidbody2D>();
    }

    public virtual void Setup(Transform playerTransform)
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
        if (player != null)
        {
            FaceDirection(player.position.x - transform.position.x);
        }
        base.ExecuteSkill(skill);
    }

    public override void OnHitboxCollision(Hurtbox hurtbox)
    {
        if (hurtbox.healthSystem.gameObject.CompareTag("Player"))
        {
            base.OnHitboxCollision(hurtbox);
        }
    }

    public void Initialize(CharacterStats coreDataToUse, SkillData[] skillsToUse)
    {
        this.stats = coreDataToUse;
        this.skills = skillsToUse;
        if (this.stats == null)
        {
            Debug.LogError($"Lỗi: coreData chưa được gán cho {gameObject.name}");
            return;
        }
        healthSystem.Initialize(stats.maxHealth);
    }

    public void Initialize(MonsterData dataToUse, SkillData[] skillsToUse)
    {
        this.monsterData = dataToUse;
        Initialize(dataToUse.characterData, skillsToUse); // Gọi lại hàm kia
    }

    protected virtual void Update()
    {
        // --- Điều kiện tiên quyết ---
        if (IsDead || player == null || (playerHealthSystem != null && playerHealthSystem.isDead))
        {
            // Nếu không có mục tiêu, luôn là Idle
            if (currentState != AIState.Idle)
            {
                currentState = AIState.Idle;
                SwitchState(currentState);
            }
            return;
        }

        // --- Thu thập thông tin ---
        bool isPlayerInVision = CheckPlayerInVision();
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        SkillData mainSkill = (skills != null && skills.Length > 0) ? skills[0] : null;

        // --- BỘ NÃO QUYẾT ĐỊNH TRẠNG THÁI MỚI (Logic chuẩn cho cận chiến) ---

        // Quy tắc 1: Nếu mất dấu hoàn toàn, quay về Idle.
        if (!isPlayerInVision)
        {
            currentState = AIState.Idle;
        }
        else // Nếu thấy người chơi...
        {
            // Quy tắc 2: Kiểm tra Flee (chỉ khi được cho phép)
            if (canFlee && distanceToPlayer < this.fleeDistance)
            {
                currentState = AIState.Flee;
            }
            // Quy tắc 3: Nếu Player ở ngoài tầm đánh, phải đuổi theo (Chase)
            else if (distanceToPlayer > this.attackRange)
            {
                currentState = AIState.Chase;
            }
            // Quy tắc 4: Nếu Player đã ở trong tầm đánh
            else
            {
                // Nếu skill sẵn sàng -> Tấn công (Attack)
                if (!IsSkillOnCooldown(mainSkill))
                {
                    currentState = AIState.Attack;
                }
                // Nếu skill đang cooldown -> Đứng chờ (Idle)
                else
                {
                    currentState = AIState.Idle;
                }
            }
        }
    
        // --- Ra lệnh thực thi ---
        SwitchState(currentState);
    }

    protected void SwitchState(AIState newState)
    {
        switch (newState)
        {
            case AIState.Idle:
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                anim.SetInteger(StateID, 0); // 0 = Idle
                break;

            case AIState.Chase:
                MoveTowardsPlayer();
                anim.SetInteger(StateID, 1); // 1 = Chase/Run
                break;

            case AIState.Attack:
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                anim.SetInteger(StateID, 0);
                AttemptToAttack();
                // (Optional) Logic chờ cooldown có thể cần tinh chỉnh nếu cần
                break;
            
            case AIState.Flee: // ✨ HÀNH VI MỚI
                MoveAwayFromPlayer();
                anim.SetInteger(StateID, 2); // 2 = Flee (có thể dùng lại anim 1)
                break;
        }
    }

    public void AttemptToAttack()
    {
        // ExecuteSkill sẽ lo việc quay mặt và kiểm tra cooldown
        PerformRandomAttack();
    }

    private void PerformRandomAttack()
    {
        if (skills == null || skills.Length == 0) return;
        int skillIndex = Random.Range(0, skills.Length);
        ExecuteSkill(skills[skillIndex]);
    }

    public void MoveTowardsPlayer()
    {
        if (IsDead || player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * stats.moveSpeed, rb.linearVelocity.y);
        FaceDirection(direction.x);
    }

    // ✨ HÀM MỚI
    public void MoveAwayFromPlayer()
    {
        if (IsDead || player == null)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        Vector2 direction = (transform.position - player.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * stats.moveSpeed, rb.linearVelocity.y);
        FaceDirection(direction.x);
    }
    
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

    protected bool CheckPlayerInVision()
    {
        if (player == null) return false;

        Vector2 directionToPlayer = (player.position - transform.position).normalized;
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (distanceToPlayer > visionRange) return false;

        Vector2 forwardDirection = transform.right * Mathf.Sign(transform.localScale.x);
        float angle = Vector2.Angle(forwardDirection, directionToPlayer);

        if (angle > visionAngle / 2) return false;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, directionToPlayer, distanceToPlayer, visionObstacleLayer);
        
        return hit.collider == null;
    }

    public override void HandleDeath()
    {
        base.HandleDeath();
        if (roomManager != null)
        if (roomManager != null)
        {
            roomManager.OnMonsterDefeated(this.gameObject);
        }
        if (RunManager.Instance != null)
        {
            // <<< THAY ĐỔI: Lấy giá trị từ chính nó, không phải từ stats >>>
            RunManager.Instance.AddReward(scoreToGive, goldToGive);
        }
        Destroy(gameObject, 1f);
    }

    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        
        // ✨ Vẽ thêm vòng Flee để dễ debug
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, fleeDistance);

#if UNITY_EDITOR
        Handles.color = Color.yellow;
        Vector3 forward = transform.right * Mathf.Sign(transform.localScale.x);
        Vector3 position = transform.position;
        Vector3 rightBoundary = Quaternion.Euler(0, 0, visionAngle / 2) * forward;
        Vector3 leftBoundary = Quaternion.Euler(0, 0, -visionAngle / 2) * forward;
        Gizmos.DrawLine(position, position + rightBoundary * visionRange);
        Gizmos.DrawLine(position, position + leftBoundary * visionRange);
        Handles.DrawWireArc(position, Vector3.forward, leftBoundary, visionAngle, visionRange);
#endif
    }
}