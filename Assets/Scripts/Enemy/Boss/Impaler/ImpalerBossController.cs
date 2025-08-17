using UnityEngine;

public class ImpalerBossController : BossController
{
    [Header("Kỹ năng Impaler")]
    [SerializeField] private SkillData[] impalerSkills;

    [Header("Thiết lập tấn công")]
    [SerializeField] private float attackInterval = 4f;
    private float attackTimer = 0f;
    private int currentSkillIndex = 0;


    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();

        canMove = true;
        canAttackByRange = true;

        //impalerSkills = monsterData.skills;

        if (impalerSkills == null || impalerSkills.Length == 0)
        {
            Debug.LogWarning("⚠️ Impaler chưa có kỹ năng nào trong MonsterData!", this);
        }

        InitializeFromData();
    }

    protected override void Update()
    {
        base.Update();

        if (IsDead || player == null) return;

        // ➤ Nếu boss đang ở trong tầm đánh
        if (IsInAttackRange())
        {
            // ➤ Gọi trạng thái idle khi chuẩn bị tấn công
            anim.SetInteger("State", 0);

            attackTimer += Time.deltaTime;

            if (attackTimer >= attackInterval)
            {
                TriggerNextAttack();
                attackTimer = 0f;
            }
        }
        else
        {
            // ➤ Ngoài tầm đánh thì di chuyển
            if (canMove)
            {
                MoveTowardsPlayer();
                anim.SetInteger("State", 1); // Walk
            }
        }
    }


    private void TriggerNextAttack()
    {
        if (impalerSkills == null || impalerSkills.Length == 0) return;

        currentSkill = impalerSkills[currentSkillIndex];

        // Mapping index → trigger name
        int skillNumber = GetSkillNumberByIndex(currentSkillIndex);

        if (skillNumber != -1)
        {
            anim.SetInteger("State", 0);
            anim.SetTrigger($"DoAttack{skillNumber}");
        }
        else
        {
            Debug.LogWarning($"⚠️ Không tìm thấy trigger tương ứng cho skill index {currentSkillIndex}");
        }

        currentSkillIndex = (currentSkillIndex + 1) % impalerSkills.Length;
    }

    // Chuyển index mảng → trigger DoAttackX
    private int GetSkillNumberByIndex(int index)
    {
        // Giả sử bạn sắp xếp mảng skill theo đúng thứ tự tương ứng trigger:
        // DoAttack1 → index 0
        // DoAttack2 → index 1
        // ...
        // DoAttack5 → index 4
        // DoAttack7 → index 5 (index 5 ứng với trigger 7)

        switch (index)
        {
            case 0: return 1;
            case 1: return 2;
            case 2: return 3;
            case 3: return 4;
            case 4: return 5;
            case 5: return 7;
            default: return -1;
        }
    }

    private bool IsInAttackRange()
    {
        if (player == null) return false;
        float distance = Vector2.Distance(transform.position, player.position);
        return distance <= attackRange;
    }

    public override void InitializeFromData()
    {
        base.InitializeFromData();

        //impalerSkills = monsterData.skills;

        if (impalerSkills == null || impalerSkills.Length == 0)
        {
            Debug.LogWarning("⚠️ Impaler chưa có kỹ năng trong MonsterData!", this);
        }
    }

    protected override void HandleDeath()
    {
        base.HandleDeath();
        anim.SetTrigger("die");
    }


}
