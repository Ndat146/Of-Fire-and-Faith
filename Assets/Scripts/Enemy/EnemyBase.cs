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
    [SerializeField] private float visionRange = 10f;
    [SerializeField] [Range(0, 360)] private float visionAngle = 90f;
    [SerializeField] protected float attackRange = 2f;
    [SerializeField] protected float fleeDistance = 4f; // ✨ THÊM MỚI
    [SerializeField] private LayerMask visionObstacleLayer;

    [Header("Enemy Skills")]
    [SerializeField] protected SkillData[] skills;
    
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

    protected virtual void Update()
    {
        if (IsDead || player == null || (playerHealthSystem != null && playerHealthSystem.isDead))
        {
            currentState = AIState.Idle;
            SwitchState(currentState);
            return;
        }

        bool isPlayerInVision = CheckPlayerInVision();
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        bool isPlayerInAttackRange = distanceToPlayer <= this.attackRange;
        bool isPlayerTooClose = distanceToPlayer < this.fleeDistance; // ✨ Điều kiện bỏ chạy

        switch (currentState)
        {
            case AIState.Idle:
                if (isPlayerInVision)
                {
                    currentState = AIState.Chase;
                }
                break;

            case AIState.Chase:
                if (isPlayerTooClose)
                {
                    currentState = AIState.Flee;
                }
                else if (isPlayerInAttackRange)
                {
                    currentState = AIState.Attack;
                }
                else if (!isPlayerInVision)
                {
                    currentState = AIState.Idle;
                }
                break;

            case AIState.Attack:
                if (isPlayerTooClose)
                {
                    currentState = AIState.Flee;
                }
                else if (!isPlayerInAttackRange)
                {
                    currentState = AIState.Chase;
                }
                break;
            
            case AIState.Flee:
                if (!isPlayerTooClose && isPlayerInVision)
                {
                    currentState = AIState.Chase;
                }
                else if (!isPlayerInVision)
                {
                    currentState = AIState.Idle;
                }
                break;
        }
        Debug.Log($"<color=yellow>AI Decision:</color> Distance: {distanceToPlayer:F2}, isTooClose: {isPlayerTooClose}, isVisible: {isPlayerInVision} --> <color=cyan>Final State: {currentState}</color>");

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

    protected override void HandleDeath()
    {
        base.HandleDeath();
        if (roomManager != null)
        {
            roomManager.OnMonsterDefeated(this.gameObject);
        }
        Destroy(gameObject, 2f);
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