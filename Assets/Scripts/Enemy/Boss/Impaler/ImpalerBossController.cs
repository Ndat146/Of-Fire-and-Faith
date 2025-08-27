using System.Collections;
using UnityEngine;

public class ImpalerBossController : BossController
{
    [Header("Kỹ năng Impaler")]
    [SerializeField] private SkillData[] impalerSkills;

    [Header("Thiết lập tấn công")]
    [SerializeField] private float attackInterval = 4f;
    private float attackTimer = 0f;
    private int currentSkillIndex = 0;
    private int skillUseCount = 0;
    [SerializeField] private int skillUseBeforeRest = 7; // Cấu hình được
    private bool isExhausted = false;


    [Header("fx")]
    private GameObject activeFireEffect; 
    [SerializeField] private Transform fireEffectSpawnPoint;


    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();

        canMove = true;
        canAttackByRange = true;

        skills = impalerSkills; // Gán vào biến của BossController để dùng chung logic

        if (impalerSkills == null || impalerSkills.Length == 0)
        {
            Debug.LogWarning("⚠️ Impaler chưa có kỹ năng nào trong MonsterData!", this);
        }

        InitializeFromData();

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.color = Color.red;
        }
        else
        {
            Debug.LogWarning("❌ Không tìm thấy SpriteRenderer để đổi màu!", this);
        }
    }

    protected override void Update()
    {
        base.Update();

        if (IsDead || player == null || isExhausted) return;

        // 👉 Nếu đang tấn công, không di chuyển
        if (!isAttacking)
        {
            if (canMove && !IsInAttackRange())
            {
                MoveTowardsPlayer();
                anim.SetInteger("State", 1); // Walk
            }
            else
            {
                anim.SetInteger("State", 0); // Idle
            }
        }
        else
        {
            // Đảm bảo boss dừng khi đang dùng chiêu
            anim.SetInteger("State", 0);
        }

        // ✅ Xử lý thời gian để ra đòn
        attackTimer += Time.deltaTime;

        if (attackTimer >= attackInterval && IsInAttackRange() && !isAttacking)
        {
            TriggerNextAttack();
            attackTimer = 0f;
        }
    }


    private void TriggerNextAttack()
    {
        if (impalerSkills == null || impalerSkills.Length == 0) return;

        currentSkill = impalerSkills[currentSkillIndex];
        Debug.LogWarning($"🔢 Dùng kỹ năng index: {currentSkillIndex}, tên skill: {currentSkill.name}", this);

        int skillNumber = GetSkillNumberByIndex(currentSkillIndex);

        if (skillNumber != -1)
        {
            isAttacking = true;
            anim.SetTrigger($"DoAttack{skillNumber}");
        }
        else
        {
            Debug.LogWarning($"⚠️ Không tìm thấy trigger tương ứng cho skill index {currentSkillIndex}");
        }

        // Tăng index
        currentSkillIndex = (currentSkillIndex + 1) % impalerSkills.Length;
    }

    // Gọi từ animation event sau khi ra skill
    public void OnSkillUsedFromAnimation()
    {
        skillUseCount++;
        Debug.Log($"📊 Skill từ animation! {skillUseCount}/{skillUseBeforeRest}", this);

        if (skillUseCount >= skillUseBeforeRest)
        {
            Debug.Log("😮 Boss mệt! Bắt đầu nghỉ và hiệu ứng lửa.", this);
            skillUseCount = 0;
            StartExhaustedState();
        }
    }


    public void StartExhaustedState()
    {
        if (isExhausted) return;
        StartCoroutine(ExhaustedCoroutine());
    }

    private IEnumerator ExhaustedCoroutine()
    {
        isExhausted = true;
        // Spawn hiệu ứng lửa quanh boss
        if (fireEffectSpawnPoint != null)
        {
            activeFireEffect = ObjectPool.Instance.SpawnFromPool("FireEffect", fireEffectSpawnPoint.position, Quaternion.identity);

            if (activeFireEffect != null)
            {
                activeFireEffect.transform.SetParent(transform); // gắn theo boss

                // Reset Particle nếu cần
                ParticleSystem ps = activeFireEffect.GetComponent<ParticleSystem>();
                if (ps != null)
                {
                    ps.Clear(true);
                    ps.Play();
                }
            }
            else
            {
                Debug.LogWarning("❌ Không thể spawn lửa từ ObjectPool!", this);
            }
        }

        // Dừng animation đi bộ, tấn công...
        anim.SetInteger("State", 0);
        isAttacking = false;
        canMove = false;
        canAttackByRange = false;

        yield return new WaitForSeconds(5f);

        // Tắt hiệu ứng lửa
        if (activeFireEffect != null)
        {
            activeFireEffect.SetActive(false);  
            activeFireEffect = null;
        }

        // Cho phép tiếp tục hành động
        isExhausted = false;
        canMove = true;
        canAttackByRange = true;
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
        if (IsDead) return;
        base.HandleDeath();
        anim.SetTrigger("Die");
        StartCoroutine(DestroyAfterDeath());
    }


}
