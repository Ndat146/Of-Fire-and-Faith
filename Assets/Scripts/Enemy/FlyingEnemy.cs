// File: FlyingEnemy.cs
using UnityEngine;

public class FlyingEnemy : EnemyBase
{
    // Enum để quản lý các trạng thái con bên trong state Attack
    private enum AttackSubState { Repositioning, Diving, Firing }
    private AttackSubState attackSubState;

    [Header("Flying AI Settings")]
    [Tooltip("Vị trí bay lượn an toàn so với Player.")]
    [SerializeField] private Vector2 hoverOffset = new Vector2(5f, 4f);
    [Tooltip("Vị trí lao xuống tấn công, gần Player hơn.")]
    [SerializeField] private Vector2 diveOffset = new Vector2(2f, 1f);
    [Tooltip("Phạm vi 'an toàn' quanh điểm mục tiêu. Nếu kẻ địch ở trong phạm vi này, nó sẽ dừng lại.")]
    [SerializeField] private float stopRadius = 0.5f;
    
    [Header("Flying Constraints")]
    [Tooltip("Khoảng cách tối thiểu mà kẻ địch phải giữ so với mặt đất.")]
    [SerializeField] private float minGroundClearance = 2.5f;
    [Tooltip("Khoảng cách tối đa mà kẻ địch có thể bay lên so với mặt đất.")]
    [SerializeField] private float maxGroundClearance = 10f;
    [Tooltip("Layer của mặt đất để kẻ địch có thể 'nhìn thấy'.")]
    [SerializeField] private LayerMask groundLayer;
    protected override void Awake()
    {
        base.Awake();
        if (rb != null)
        {
            rb.gravityScale = 0;
        }
        // Khởi tạo trạng thái tấn công ban đầu
        attackSubState = AttackSubState.Repositioning;
    }

    protected override void Update()
    {
        if (IsDead || player == null || isAttacking || isHurt || (playerHealthSystem != null && playerHealthSystem.isDead))
        {
            if (currentState != AIState.Chase)
            {
                 rb.linearVelocity = Vector2.zero;
            }
            return;
        }

        bool isPlayerInVision = CheckPlayerInVision();
        if (!isPlayerInVision)
        {
            currentState = AIState.Idle;
        }
        else
        {
            // Nếu có thể tấn công, luôn ưu tiên vào trạng thái tấn công
            if (skills.Length > 0 && !IsSkillOnCooldown(skills[0]))
            {
                currentState = AIState.Attack;
            }
            else // Nếu đang cooldown, bay lượn ở vị trí an toàn
            {
                currentState = AIState.Chase; 
            }
        }
         
        SwitchState(currentState);
    }
    
    protected new void SwitchState(AIState newState)
    {
        anim.SetInteger("State", newState == AIState.Chase ? 1 : 0);

        switch (newState)
        {
            case AIState.Idle:
                rb.linearVelocity = Vector2.zero;
                break;
            case AIState.Chase: // Bay lượn ở vị trí an toàn
                // Khi đang bay lượn, luôn reset lại chuỗi tấn công về trạng thái chuẩn bị
                attackSubState = AttackSubState.Repositioning;
                MoveToTarget(hoverOffset);
                break;
            case AIState.Attack: // Thực hiện chuỗi hành vi "lao xuống - bắn - bay lên"
                HandleAttackSequence();
                break;
        }
    }

    // Hàm quản lý chuỗi hành vi tấn công
    private void HandleAttackSequence()
    {
        // Khi bắt đầu một đòn tấn công mới, luôn bắt đầu bằng việc lao xuống
        if (attackSubState == AttackSubState.Repositioning)
        {
            attackSubState = AttackSubState.Diving;
        }

        // Lao xuống vị trí tấn công
        if (attackSubState == AttackSubState.Diving)
        {
            MoveToTarget(diveOffset);
            // Nếu đã đến đủ gần vị trí lao xuống, chuyển sang bắn
            if (IsAtTargetPosition(diveOffset))
            {
                attackSubState = AttackSubState.Firing;
                rb.linearVelocity = Vector2.zero; // Dừng lại để bắn
                AttemptToAttack(); // Gọi hàm tấn công
            }
        }
        
        // Sau khi bắn xong (isAttacking sẽ trở về false), quay lại trạng thái bay lượn an toàn
        if (attackSubState == AttackSubState.Firing && !isAttacking)
        {
            attackSubState = AttackSubState.Repositioning; // Reset cho lần tấn công sau
            currentState = AIState.Chase; // Quay về trạng thái bay lượn
        }
    }

    // Hàm di chuyển chung
    private void MoveToTarget(Vector2 offset)
    {
        if (player == null) return;
        
        Vector3 targetPosition = CalculateTargetPosition(offset);

        if (Vector2.Distance(transform.position, targetPosition) > stopRadius)
        {
            Vector2 directionToTarget = (targetPosition - transform.position).normalized;
            rb.linearVelocity = directionToTarget * stats.moveSpeed;
        }
        else
        {
            rb.linearVelocity = Vector2.zero;
        }
        
        FaceDirection(player.position.x - transform.position.x);
    }

    // Hàm kiểm tra xem đã đến mục tiêu chưa
    private bool IsAtTargetPosition(Vector2 offset)
    {
        if (player == null) return false;
        Vector3 targetPosition = CalculateTargetPosition(offset);
        return Vector2.Distance(transform.position, targetPosition) <= stopRadius;
    }

    // Hàm tính toán vị trí mục tiêu
    private Vector3 CalculateTargetPosition(Vector2 offset)
    {
        float side = Mathf.Sign(transform.position.x - player.position.x);
        if (side == 0) side = 1;
        
        // 1. Tính toán vị trí mục tiêu ban đầu
        Vector3 targetPosition = player.position + new Vector3(offset.x * side, offset.y, 0);

        // 2. LOGIC GIỚI HẠN TẦM BAY
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, 100f, groundLayer);

        if (hit.collider != null)
        {
            // Tính toán độ cao tối thiểu và tối đa được phép bay so với mặt đất bên dưới
            float minAllowedY = hit.point.y + minGroundClearance;
            float maxAllowedY = hit.point.y + maxGroundClearance;

            // Dùng Mathf.Clamp để kẹp vị trí mục tiêu Y vào giữa giới hạn min và max
            targetPosition.y = Mathf.Clamp(targetPosition.y, minAllowedY, maxAllowedY);
        }
        
        return targetPosition;
    }
    protected override void OnDrawGizmosSelected()
    {
        // Gọi lại hàm của lớp cha để giữ lại các Gizmos cũ (tầm đánh, tầm nhìn)
        base.OnDrawGizmosSelected();

        // Nếu game chưa chạy hoặc không tìm thấy player, không vẽ gì thêm
        if (player == null) return;

        // Tính toán vị trí mục tiêu hiện tại để vẽ
        Vector3 targetPos;
        if (currentState == AIState.Attack)
        {
            targetPos = CalculateTargetPosition(diveOffset);
            Gizmos.color = Color.red; // Màu đỏ cho mục tiêu tấn công
        }
        else
        {
            targetPos = CalculateTargetPosition(hoverOffset);
            Gizmos.color = Color.green; // Màu xanh cho mục tiêu bay lượn
        }

        // Vẽ một đường thẳng từ kẻ địch đến vị trí mục tiêu
        Gizmos.DrawLine(transform.position, targetPos);

        // Vẽ một vòng tròn tại vị trí mục tiêu để thể hiện stopRadius
        Gizmos.DrawWireSphere(targetPos, stopRadius);
    }
    // Hàm này sẽ được gọi bằng Animation Event
    public void AnimationEvent_FireProjectile()
    {
        if (currentSkill == null || currentSkill.projectilePrefab == null || player == null) return;

        Transform spawnPoint = transform.Find("ProjectileSpawnPoint");
        if (spawnPoint == null)
        {
            Debug.LogError("Không tìm thấy 'ProjectileSpawnPoint' trên kẻ địch bay!", this.gameObject);
            return;
        }

        // 1. Tính toán hướng bắn
        Vector2 shotDirection = (player.position - spawnPoint.position).normalized;

        // 2. TÍNH TOÁN GÓC XOAY TỪ HƯỚNG BẮN
        float angle = Mathf.Atan2(shotDirection.y, shotDirection.x) * Mathf.Rad2Deg;
        Quaternion rotation = Quaternion.Euler(0, 0, angle);

        // 3. TẠO RA PROJECTILE VỚI GÓC XOAY ĐÃ TÍNH
        GameObject projectileGO = Instantiate(currentSkill.projectilePrefab, spawnPoint.position, rotation);
        
        // Lấy script Projectile và cấu hình cho nó
        Projectile projectile = projectileGO.GetComponent<Projectile>();
        if (projectile != null)
        {
            int finalDamage = Mathf.RoundToInt(stats.baseAttackDamage * currentSkill.damageMultiplier);
            
            projectile.damage = finalDamage;
            projectile.owner = this.gameObject;
            projectile.speed = currentSkill.projectileSpeed;
            projectile.knockbackForce = currentSkill.knockbackForce;
            projectile.knockbackAngle = currentSkill.knockbackAngle;
            projectile.lifetime = currentSkill.projectileLifetime;
            projectile.behaviour = currentSkill.behaviour;

            Rigidbody2D projRb = projectileGO.GetComponent<Rigidbody2D>();
            if (projRb != null)
            {
                // Vận tốc sẽ được tính từ hướng xoay của viên đạn
                projRb.linearVelocity = projectileGO.transform.right * projectile.speed;
            }
        }
    }
}