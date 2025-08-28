// File: BossController.cs
using System.Collections;
using UnityEngine;

public class BossController : CombatController
{
    [Header("Dữ liệu Boss")]
    protected SkillData[] skills;

    [Header("Di chuyển & Tấn công")]
    public bool canMove = false;
    public bool canAttackByRange = false;
    public float moveSpeed = 2f;
    public float attackRange = 2f;

    public RoomManager roomManager;
    [HideInInspector] public int scoreToGive;
    [HideInInspector] public int goldToGive;
    protected Transform player;
    protected HealthSystem playerHealthSystem;

    [SerializeField]

    // -------------------- Unity Lifecycle -------------------- //

    public void SetRoomManager(RoomManager manager)
    {
        roomManager = manager;
    }
    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();


        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        if (!player)
        {
            Debug.LogError("❌ Không tìm thấy Player trong scene!", this);
            this.enabled = false;
        }
    }

    protected virtual void Update()
    {
        if (IsDead || player == null) return;

        FacePlayer();

        if (canMove && !isAttacking)
        {
            float distanceToPlayer = Vector2.Distance(transform.position, player.position);

            if (canAttackByRange && distanceToPlayer <= attackRange)
            {
                AttemptToAttack();
            }
            else if (distanceToPlayer > attackRange)
            {
                MoveTowardsPlayer();
            }
        }
    }

    protected virtual void MoveTowardsPlayer()
    {
        if (player == null) return;

        Vector2 direction = (player.position - transform.position).normalized;
        transform.position += new Vector3(direction.x, 0, 0) * moveSpeed * Time.deltaTime;
    }

    protected void AttemptToAttack()
    {
        if (skills == null || skills.Length == 0) return;

        int skillIndex = Random.Range(0, skills.Length);
        SkillData skill = skills[skillIndex];

        ExecuteSkill(skill);
    }

    protected virtual void FacePlayer()
    {
        if (player == null) return;

        if (player.position.x > transform.position.x && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
        else if (player.position.x < transform.position.x && transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }

    public override void OnHitboxCollision(Hurtbox hurtbox)
    {
        if (hurtbox.healthSystem.gameObject.CompareTag("Player"))
        {
            base.OnHitboxCollision(hurtbox);
        }
    }

    public virtual void InitializeFromData()
    {
        if (stats != null)
        {
            healthSystem.Initialize(stats.maxHealth);
        }
        else
        {
            Debug.LogWarning("⚠️ Không có CharacterStats trong MonsterData!");
        }
    }

    public void SetCurrentSkill(int index)
    {
        if (skills != null && index >= 0 && index < skills.Length)
        {
            currentSkill = skills[index];
            Debug.Log($"[🌀 BossController] currentSkill đã được cập nhật: {currentSkill.skillName} (index {index})");
        }
        else
        {
            Debug.LogWarning($"⚠️ Skill index {index} không hợp lệ trong BossController của {gameObject.name}");
        }
    }

    protected IEnumerator DestroyAfterDeath()
    {
        yield return new WaitForSeconds(1f); // hoặc thời gian của animation chết
        Destroy(gameObject); // hoặc gameObject.SetActive(false);
    }

    public override void HandleDeath()
    {
        base.HandleDeath();

        Debug.Log($"[BossController] HandleDeath() chạy cho: {gameObject.name}");

        if (roomManager != null)
        {
            Debug.Log($"[BossController] Gọi OnMonsterDefeated cho RoomManager từ {gameObject.name}");
            roomManager.OnMonsterDefeated(this.gameObject);
        }
        else
        {
            Debug.LogWarning($"❌ [BossController] roomManager bị NULL trên {gameObject.name}");
        }

        if (RunManager.Instance != null)
        {
            RunManager.Instance.AddReward(scoreToGive, goldToGive);
        }

        StartCoroutine(DestroyAfterDeath());
    }

    protected virtual void OnDrawGizmosSelected()
    {
        // Vẽ tầm tấn công của boss
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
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
}
