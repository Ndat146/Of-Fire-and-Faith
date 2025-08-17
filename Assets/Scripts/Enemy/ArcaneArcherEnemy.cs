using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArcaneArcherEnemy : EnemyBase
{
    [Header("Archer AI Behaviour")]
    [Tooltip("Archer sẽ cố gắng giữ khoảng cách này với người chơi")]
    [SerializeField] private float preferredDistance = 8f;

    [Header("Archer Specifics")]
    [Tooltip("Điểm mà mũi tên sẽ được tạo ra từ đó")]
    [SerializeField] private Transform projectileSpawnPoint;
    
    // Ghi đè (override) hàm Update của EnemyBase để tạo ra logic AI riêng cho Archer
    protected override void Update()
    {
        // --- Điều kiện tiên quyết: Nếu chết hoặc không có người chơi ---
        if (IsDead || player == null || (playerHealthSystem != null && playerHealthSystem.isDead))
        {
            currentState = AIState.Idle;
            SwitchState(currentState);
            return;
        }

        // --- Thu thập thông tin ---
        bool isPlayerInVision = CheckPlayerInVision();
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);
        
        // Giả sử Archer chỉ có 1 kỹ năng tấn công chính ở vị trí đầu tiên trong mảng skills
        SkillData mainAttackSkill = (skills != null && skills.Length > 0) ? skills[0] : null;

        // --- BỘ NÃO QUYẾT ĐỊNH TRẠNG THÁI ---

        // Quy tắc 1: Nếu mất dấu người chơi, luôn quay về Idle
        if (!isPlayerInVision)
        {
            currentState = AIState.Idle;
        }
        else // Nếu thấy người chơi...
        {
            // Quy tắc 2: Nếu người chơi quá gần, luôn ưu tiên bỏ chạy (Flee)
            if (distanceToPlayer < this.fleeDistance)
            {
                currentState = AIState.Flee;
            }
            // Quy tắc 3: Nếu người chơi quá xa, đuổi theo (Chase)
            else if (distanceToPlayer > preferredDistance)
            {
                currentState = AIState.Chase;
            }
            // Quy tắc 4: Nếu người chơi ở khoảng cách lý tưởng (giữa flee và preferred)
            else
            {
                // Đây là logic cốt lõi bạn muốn:
                // Nếu skill KHÔNG trong cooldown -> Tấn công (Attack)
                if (!IsSkillOnCooldown(mainAttackSkill))
                {
                    currentState = AIState.Attack;
                }
                // Nếu skill ĐANG trong cooldown -> Đứng chờ (Idle)
                else
                {
                    currentState = AIState.Idle;
                }
            }
        }

        // --- Ra lệnh thực thi ---
        // Sau khi bộ não đã quyết định, ra lệnh cho SwitchState của lớp cha thực hiện hành động
        SwitchState(currentState);
    }

    public void AnimationEvent_FireArrow()
    {
        if (currentSkill == null || currentSkill.projectilePrefab == null || projectileSpawnPoint == null || player == null) return;
    
        FaceDirection(player.position.x - transform.position.x);

        GameObject arrowGO = Instantiate(currentSkill.projectilePrefab, projectileSpawnPoint.position, projectileSpawnPoint.rotation);
        SpriteRenderer arrowRenderer = arrowGO.GetComponent<SpriteRenderer>();
        if (arrowRenderer != null)
        {
            // Nếu enemy đang quay mặt sang trái (localScale.x < 0) thì lật sprite theo chiều ngang
            arrowRenderer.flipX = (transform.localScale.x < 0);
        }
    
        // Gán vận tốc cho mũi tên
        Rigidbody2D arrowRb = arrowGO.GetComponent<Rigidbody2D>();
        if (arrowRb != null)
        {
            Vector2 moveDirection = transform.localScale.x > 0 ? Vector2.right : Vector2.left;
            arrowRb.linearVelocity = moveDirection * currentSkill.projectileSpeed;
        }
    
        // Truyền các thông số khác vào script Projectile
        Projectile projectile = arrowGO.GetComponent<Projectile>();
        if (projectile != null)
        {
            projectile.owner = this.gameObject;
            projectile.damage = Mathf.RoundToInt(stats.baseAttackDamage * currentSkill.damageMultiplier);
            projectile.knockbackForce = currentSkill.knockbackForce;
            projectile.knockbackAngle = currentSkill.knockbackAngle;
            projectile.lifetime = currentSkill.projectileLifetime;
            projectile.behaviour = currentSkill.behaviour;
        }
    }
    protected override void OnDrawGizmosSelected()
    {
        base.OnDrawGizmosSelected();
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, preferredDistance);
    }
}