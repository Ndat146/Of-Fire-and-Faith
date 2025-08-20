using System.Collections;
using UnityEngine;

public class FantasyWarriorController : BossController
{
    [Header("Kỹ năng Fantasy Warrior")]
    [SerializeField] private SkillData[] fantasySkills;

    [Header("Tấn công")]
    private int currentSkillIndex = 0;
    [SerializeField] private float attackCooldownAfterTrigger = 3f;
    private float attackCooldownTimer = 0f;
    private bool waitingForCooldown = false;
    [SerializeField] public Transform shootPoint;


    [Header("Teleport Settings")]
    [SerializeField] private Vector2 teleportOffset = new Vector2(2f, 0f);
    [SerializeField] private GameObject teleportEffectPrefab;
    [SerializeField] private float teleportEffectLifetime = 0.2f;
    [SerializeField] private int numberOfTeleportEffects = 6;
    [SerializeField] private float teleportEffectSpawnRadius = 0.2f;
    private int lastUsedSkillIndex = 0;
    // Thêm biến này để lưu vị trí gốc của shoot point
    private Vector2 initialShootPointPosition;


    protected override void Start()
    {
        base.Start();

        canMove = true;
        canAttackByRange = true;
        initialShootPointPosition = shootPoint.localPosition;
        Debug.Log($"ShootPoint đã lưu tại vị trí: {initialShootPointPosition}");


        skills = fantasySkills;

        if (fantasySkills == null || fantasySkills.Length == 0)
        {
            Debug.LogWarning("⚠️ FantasyWarrior chưa có kỹ năng!", this);
        }

        InitializeFromData();
    }

    protected override void Update()
    {
        base.Update();

        if (IsDead || player == null) return;

        // Nếu không đang tấn công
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
            anim.SetInteger("State", 0); // Idle khi đang tấn công
        }



        if (waitingForCooldown)
        {
            attackCooldownTimer += Time.deltaTime;
            if (attackCooldownTimer >= attackCooldownAfterTrigger)
            {
                waitingForCooldown = false;
                attackCooldownTimer = 0f;
            }
        }

        // 👉 CHO PHÉP TẤN CÔNG KHI KHÔNG TRONG COOLDOWN
        if (!isAttacking && !waitingForCooldown && IsInAttackRange())
        {
            isAttacking = true;
            waitingForCooldown = true;
            TriggerNextAttack();
        }


    }

    private void TriggerNextAttack()
    {
        if (fantasySkills == null || fantasySkills.Length == 0)
        {
            Debug.LogWarning("❌ Không có skill để dùng");
            return;
        }

        lastUsedSkillIndex = currentSkillIndex;
        currentSkill = fantasySkills[lastUsedSkillIndex];

        anim.SetTrigger("DoTeleport");

        currentSkillIndex = (currentSkillIndex + 1) % fantasySkills.Length;
    }




    /// <summary>
    /// Gọi từ BossTeleportState (sau khi biến mất), thực hiện dịch chuyển & attack
    /// </summary>
    public void HandleTeleport()
    {
        if (player == null || currentSkill == null) return;

        SpawnTeleportEffect();

        float direction = (transform.position.x > player.position.x) ? -1f : 1f;
        Vector3 newPos = new Vector3(
            player.position.x + teleportOffset.x * direction,
            transform.position.y,
            transform.position.z
        );

        transform.position = newPos;

        // Xoay mặt đúng hướng
        transform.localScale = new Vector3(
            Mathf.Abs(transform.localScale.x) * -direction,
            transform.localScale.y,
            transform.localScale.z
        );

        // 👉 Gọi trigger kỹ năng sau khi dịch chuyển
        anim.SetTrigger(GetAttackTrigger(lastUsedSkillIndex));

        StartCoroutine(ResetAttackRangeAfterDelay(attackCooldownAfterTrigger));
    }

    private string GetAttackTrigger(int index)
    {
        switch (index)
        {
            case 0: return "Attack1";
            case 1: return "Attack2";
            case 2: return "Attack3";
            case 3: return "Attack4";
            default: return "Attack1";
        }
    }

    private bool IsInAttackRange()
    {
        if (player == null) return false;
        float distance = Vector2.Distance(transform.position, player.position);
        return distance <= attackRange;
    }

    protected override void HandleDeath()
    {
        base.HandleDeath();
        anim.SetTrigger("Die");
    }

    private IEnumerator ResetAttackRangeAfterDelay(float delay)
    {
        canAttackByRange = false;
        yield return new WaitForSeconds(delay);
        canAttackByRange = true;
    }

    public void SpawnTeleportEffect()
    {
        if (teleportEffectPrefab == null) return;

        for (int i = 0; i < numberOfTeleportEffects; i++)
        {
            // Vị trí ngẫu nhiên quanh boss trong bán kính nhỏ
            Vector2 offset = Random.insideUnitCircle * teleportEffectSpawnRadius;
            Vector3 spawnPos = transform.position + new Vector3(offset.x, offset.y, 0f);

            GameObject effect = Instantiate(teleportEffectPrefab, spawnPos, Quaternion.identity);
            Destroy(effect, teleportEffectLifetime);
        }

        Debug.Log($"[⚡] Đã spawn {numberOfTeleportEffects} hiệu ứng teleport tại vị trí cũ!");
    }

    public void ResetShootPointPosition()
    {
        shootPoint.localPosition = initialShootPointPosition;
        Debug.Log($"ShootPoint đã được khôi phục về vị trí: {initialShootPointPosition}");
    }
    public void AdjustBulletPositionForAttack2()
    {
        // Chỉnh thấp vị trí của shootPoint cho Attack 2 (giảm trục Y)
        shootPoint.position = new Vector2(shootPoint.position.x, shootPoint.position.y - 0.2f);

        SpawnAttackEffect(5);  // Giả sử Attack 2 bắn 5 đạn
    }
    


    public void SpawnAttackEffect(int count)
    {
        if (shootPoint == null || currentSkill == null || count <= 0) return;

        Debug.Log($"[🎯] GỌI SpawnAttackEffect với count = {count}");
        
        float spreadAngle = 60f;
        float baseAngle = (transform.localScale.x > 0) ? 0f : 180f;

        for (int i = 0; i < count; i++)
        {
            float angleOffset = -spreadAngle / 2 + (spreadAngle / (count - 1)) * i;
            float angle = baseAngle + angleOffset;

            Quaternion rotation = Quaternion.Euler(0, 0, angle);
            Vector2 shotDirection = rotation * Vector2.right;

            // 👉 Thay vì Instantiate, dùng ObjectPool theo tag "Bullet"
            GameObject bulletObj = ObjectPool.Instance.SpawnFromPool("projectile", shootPoint.position, rotation);
            if (bulletObj == null)
            {
                Debug.LogWarning("❌ Không thể lấy đạn từ ObjectPool với tag 'Bullet'");
                continue;
            }

            Bullet bulletScript = bulletObj.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                bulletScript.speed = currentSkill.projectileSpeed;
                bulletScript.lifeTime = currentSkill.projectileLifetime;

                bulletScript.Fire(shotDirection, this);

                Debug.Log($"[⚔️] Spawn 1 đạn hình quạt (spread) cho skill {currentSkill.skillName}");
            }
            else
            {
                Debug.LogError("❌ Đạn được spawn không có script Bullet!", bulletObj);
            }
        }
    }
    public void EndAttack()
    {
        isAttacking = false;
        Debug.Log("[🔁] isAttacking = false → sẵn sàng dùng chiêu mới");
    }

    public void ResetAttackTriggers()
    {
        foreach (var param in anim.parameters)
        {
            if (param.type == AnimatorControllerParameterType.Trigger &&
                (param.name.StartsWith("Attack") || param.name == "DoTeleport"))
            {
                anim.ResetTrigger(param.name);
            }
        }
    }
    public void ForceMinimalDamage()
    {
        if (healthSystem != null)
        {
            Debug.LogWarning("[🛠] Force boss nhận sát thương nhỏ để reset trạng thái");
            healthSystem.TakeDamage(1);
            healthSystem.Heal(1);
            Debug.Log("Boss heal");

        }
    }


}




