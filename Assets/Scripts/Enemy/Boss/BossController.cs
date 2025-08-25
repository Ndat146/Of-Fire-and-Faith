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

    protected Transform player;

    // -------------------- Unity Lifecycle -------------------- //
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



    protected virtual void OnDrawGizmosSelected()
    {
        // Vẽ tầm tấn công của boss
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}
