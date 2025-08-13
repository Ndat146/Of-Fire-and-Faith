using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ArcaneArcherEnemy : EnemyBase
{
    [Header("Archer AI Behaviour")]
    [Tooltip("Archer sẽ cố gắng giữ khoảng cách này với người chơi")]
    [SerializeField] private float preferredDistance = 8f;
    [Tooltip("Archer sẽ bắt đầu bỏ chạy nếu người chơi lại quá gần")]
    [SerializeField] private float fleeDistance = 4f;

    [Header("Archer Specifics")]
    [Tooltip("Điểm mà mũi tên sẽ được tạo ra từ đó")]
    [SerializeField] private Transform projectileSpawnPoint;

    // Enum để định nghĩa các trạng thái AI rõ ràng
    public enum AIState
    {
        Idle,
        Chase,
        Flee,
        Attack
    }
    public AIState currentState;

    // Ghi đè (override) hàm Update của EnemyBase để tạo ra logic AI riêng cho Archer
    protected override void Update()
    {
        // Các kiểm tra cơ bản: Chết, không có người chơi, hoặc người chơi đã chết
        if (IsDead || player == null || (playerHealthSystem != null && playerHealthSystem.isDead))
        {
            currentState = AIState.Idle;
            SwitchState(currentState);
            // Cập nhật Animator để đảm bảo trạng thái visuaal đúng
            anim.SetInteger("State", 0);
            return;
        }

        // Cập nhật trạng thái isGrounded cho Animator nếu cần cho các animation khác
        // bool isGrounded = Physics2D.OverlapCircle(...);
        // anim.SetBool("isGrounded", isGrounded);

        // --- BỘ NÃO QUYẾT ĐỊNH CỦA ARCHER ---
        bool isPlayerInVision = CheckPlayerInVision();
        float distanceToPlayer = Vector2.Distance(transform.position, player.position);

        if (!isPlayerInVision)
        {
            currentState = AIState.Idle; // Mất dấu thì đứng yên
        }
        else // Nếu thấy người chơi...
        {
            if (distanceToPlayer < fleeDistance)
            {
                // Nếu người chơi quá gần, BỎ CHẠY!
                currentState = AIState.Flee;
            }
            else if (distanceToPlayer > preferredDistance)
            {
                // Nếu người chơi ở xa, ĐUỔI THEO để vào khoảng cách đẹp
                currentState = AIState.Chase;
            }
            else
            {
                // Nếu ở khoảng cách lý tưởng, TẤN CÔNG
                currentState = AIState.Attack;
            }
        }
        
        // Sau khi quyết định, thực thi hành động
        SwitchState(currentState);
    }

    // Hàm thực thi hành động dựa trên trạng thái đã quyết định
    private void SwitchState(AIState newState)
    {
        switch (newState)
        {
            case AIState.Idle:
                rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
                anim.SetInteger("State", 0); // Animation Idle
                break;

            case AIState.Chase:
                MoveTowardsPlayer();
                anim.SetInteger("State", 1); // Animation Chạy
                break;
            
            case AIState.Flee:
                MoveAwayFromPlayer();
                anim.SetInteger("State", 2); // Animation Bỏ chạy (có thể dùng lại anim chạy)
                break;

            case AIState.Attack:
                AttemptToAttack();
                // Nếu đang cooldown, Archer sẽ đứng yên (logic trong AttemptToAttack)
                // và chúng ta cho nó chạy animation Idle trong lúc chờ.
                if (!CanCurrentlyAttack())
                {
                    anim.SetInteger("State", 0);
                }
                break;
        }
    }

    // Hàm di chuyển ra xa khỏi người chơi
    private void MoveAwayFromPlayer()
    {
        if (player == null) return;

        // Tính toán hướng ngược lại với người chơi
        Vector2 direction = (transform.position - player.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * stats.moveSpeed, rb.linearVelocity.y);
        FaceDirection(direction.x); // Quay mặt cho đúng (thường là quay lưng lại)
    }

    // Hàm này sẽ được gọi bằng Animation Event từ animation bắn cung
    public void AnimationEvent_FireArrow()
    {
        if (currentSkill == null || currentSkill.projectilePrefab == null || projectileSpawnPoint == null || player == null) return;
    
        // Quay mặt về phía người chơi lần cuối trước khi bắn để đảm bảo chính xác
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
        // QUAN TRỌNG: Gọi lại hàm của lớp cha trước
        // để giữ lại các vòng Gizmos cũ (tầm đánh, tầm phát hiện)
        base.OnDrawGizmosSelected();

        // --- Vẽ các vòng tròn khoảng cách mới cho Archer ---

        // Đặt màu cho vòng "bỏ chạy" (fleeDistance)
        Gizmos.color = Color.magenta; // Màu tím cho vùng "quá gần"
        // Vẽ một vòng tròn tại vị trí của Archer với bán kính là fleeDistance
        Gizmos.DrawWireSphere(transform.position, fleeDistance);

        // Đặt màu cho vòng "khoảng cách lý tưởng" (preferredDistance)
        Gizmos.color = Color.cyan; // Màu xanh lam cho vùng "lý tưởng"
        // Vẽ một vòng tròn tại vị trí của Archer với bán kính là preferredDistance
        Gizmos.DrawWireSphere(transform.position, preferredDistance);
    }
}