// File: NecromancerEnemy.cs
using UnityEngine;
using System.Collections;

public class NecromancerEnemy : EnemyBase
{
    [Header("Necromancer AI")]
    [Tooltip("Khoảng cách mà Necromancer bắt đầu bỏ chạy")]
    [SerializeField] private float fleeDistance = 3f;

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
            anim.SetInteger("State", 0);
            return;
        }
        if (isAttacking)
        {
            // Dừng di chuyển trong lúc đang ra đòn để tránh bị trượt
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
            if (distanceToPlayer < fleeDistance)
            {
                // Nếu player quá gần, có 2 trường hợp
                // Chúng ta dùng hàm CanCurrentlyAttack() có sẵn trong EnemyBase
                if (!IsSkillOnCooldown(meleeAttackSkill))
                {
                    // Trường hợp 1: Tấn công trước rồi mới chạy
                    currentState = AIState.Attack;
                }
                else
                {
                    // Trường hợp 2: Đang cooldown, chạy ngay lập tức
                    currentState = AIState.Flee;
                }
            }
            else if (distanceToPlayer <= attackRange)
            {
                // Nếu ở trong tầm tấn công (nhưng ngoài tầm bỏ chạy), thì TRIỆU HỒI
                currentState = AIState.Summon;
            }
            else // Nếu ở ngoài tầm tấn công nhưng trong tầm nhìn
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

        switch (newState)
        {
            case AIState.Idle:
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                anim.SetInteger("State", 0); // Animation Idle
                break;

            case AIState.Chase:
                MoveTowardsPlayer();
                anim.SetInteger("State", 1); // Animation Chạy/Chase
                break;
            
            case AIState.Attack:
                // Hàm ExecuteSkill đã tự kiểm tra cooldown bên trong.
                // Nó sẽ chỉ kích hoạt animation một lần, các lần gọi sau sẽ bị bỏ qua
                // cho đến khi hết cooldown.
                ExecuteSkill(meleeAttackSkill);
                
                // Trong lúc chờ cooldown của skill cận chiến, chúng ta cho nó chạy animation Idle.
                // AI sẽ tự chuyển sang Flee trong frame tiếp theo nếu player vẫn ở gần.
                if (IsSkillOnCooldown(meleeAttackSkill))
                {
                    anim.SetInteger("State", 0); // Chạy anim idle trong lúc chờ
                }
                break;
            
            // ♻️ SỬA LẠI CASE NÀY
            case AIState.Summon:
                // Tương tự, ExecuteSkill sẽ xử lý cooldown của việc triệu hồi.
                ExecuteSkill(summonSkill);

                // ✨ ĐÂY LÀ THAY ĐỔI QUAN TRỌNG NHẤT
                // Thay vì `!CanCurrentlyAttack()`, chúng ta kiểm tra cooldown của chính skill đó.
                // Nếu skill triệu hồi đang trong thời gian hồi...
                if (IsSkillOnCooldown(summonSkill))
                {
                    // ...thì cho nó chạy animation Idle để đứng chờ.
                    anim.SetInteger("State", 0);
                }
                break;

            case AIState.Flee:
                MoveAwayFromPlayer();
                anim.SetInteger("State", 2); // Animation Bỏ chạy
                break;
        }
    }

    // Hàm di chuyển ra xa khỏi người chơi
    private void MoveAwayFromPlayer()
    {
        if (player == null) return;
        Vector2 direction = (transform.position - player.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * stats.moveSpeed, rb.linearVelocity.y);
        FaceDirection(direction.x);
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

    // Vẽ Gizmos để dễ dàng debug trong Editor
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected(); // Giữ lại gizmos của tầm nhìn và tầm đánh

        // Vẽ thêm vòng tròn của tầm bỏ chạy (fleeDistance)
        Gizmos.color = Color.magenta;
        Gizmos.DrawWireSphere(transform.position, fleeDistance);
    }
}