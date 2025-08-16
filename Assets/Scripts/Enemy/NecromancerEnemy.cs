// File: NecromancerEnemy.cs
using UnityEngine;
using System.Collections;

public class NecromancerEnemy : EnemyBase
{
    [Header("Necromancer Skills")]
    [Tooltip("Kỹ năng Triệu hồi Sói")]
    [SerializeField] private SkillData summonSkill;
    [Tooltip("Kỹ năng Tấn công cận chiến gây chậm")]
    [SerializeField] private SkillData meleeAttackSkill;
    [Tooltip("Điểm để triệu hồi Sói")]
    [SerializeField] private Transform summonPoint;

    // Ghi đè (override) hàm Update của EnemyBase để tạo ra logic AI riêng
    protected override void Update()
    {
        if (IsDead || player == null || (playerHealthSystem != null && playerHealthSystem.isDead))
        {
            currentState = AIState.Idle;
            SwitchState(currentState);
            return;
        }
        if (isAttacking) // Vẫn giữ lại để tránh bị trượt khi đang ra đòn
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        // --- BỘ NÃO QUYẾT ĐỊNH CỦA NECROMANCER ---
        bool isPlayerInVision = CheckPlayerInVision();
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (!isPlayerInVision)
        {
            currentState = AIState.Idle;
        }
        else // Nếu thấy người chơi...
        {
            // Sử dụng fleeDistance từ lớp cha
            if (distanceToPlayer < this.fleeDistance)
            {
                if (!IsSkillOnCooldown(meleeAttackSkill))
                {
                    currentState = AIState.Attack;
                }
                else
                {
                    currentState = AIState.Flee;
                }
            }
            // Sử dụng attackRange từ lớp cha
            else if (distanceToPlayer <= this.attackRange)
            {
                currentState = AIState.Summon;
            }
            else 
            {
                currentState = AIState.Chase;
            }
        }
        
        SwitchState(currentState);
    }

    // Ghi đè lại hàm SwitchState để thêm trạng thái SUMMON
    protected new void SwitchState(AIState newState)
    {
        // Dừng di chuyển khi vào các state hành động
        if (newState == AIState.Attack || newState == AIState.Summon)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
        }

        // Gọi hàm SwitchState của cha để xử lý các state chung
        if (newState == AIState.Idle || newState == AIState.Chase || newState == AIState.Flee)
        {
            base.SwitchState(newState);
            return;
        }
        
        // Xử lý các state đặc biệt của Necromancer
        switch (newState)
        {
            case AIState.Attack:
                ExecuteSkill(meleeAttackSkill);
                if (IsSkillOnCooldown(meleeAttackSkill)) anim.SetInteger("State", 0);
                break;
            
            case AIState.Summon:
                ExecuteSkill(summonSkill);
                if (IsSkillOnCooldown(summonSkill)) anim.SetInteger("State", 0);
                break;
        }
    }
    
    // ✨ HÀM NÀY SẼ ĐƯỢC GỌI BẰNG ANIMATION EVENT từ animation triệu hồi
    public void AnimationEvent_SummonWolf()
    {
        if (summonSkill == null || summonSkill.effectPrefab == null || player == null) return;

        // Vị trí triệu hồi là ở gần người chơi
        Vector3 spawnPos = player.position;
        // Có thể thêm một chút offset ngẫu nhiên
        spawnPos.x += Random.Range(-1f, 1f);

        // Tạo ra con sói từ prefab được gán trong SkillData
        Instantiate(summonSkill.effectPrefab, spawnPos, Quaternion.identity);
    }
}