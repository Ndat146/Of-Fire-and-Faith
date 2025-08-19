using UnityEngine;
using static UnityEngine.UI.Image;

public class BossChargeAndShoot : StateMachineBehaviour
{
    [Header("Hành vi")]
    public float speed = 3f;
    public float shootInterval = 1f;
    public float moveDistance = 5f;

    // SỬA ĐỔI: Không cần public các biến này nữa, sẽ lấy từ BossController
    private GameObject bulletPrefab;
    private Transform shootPoint;

    private float shootTimer;
    private Rigidbody2D rb;
    private Transform bossTransform;
    private Transform player;
    [SerializeField] private LayerMask groundLayer; // ✨ Layer chứa tường/ground

    // THÊM MỚI: Biến để lưu trữ tham chiếu đến "chủ nhân"
    private IAttackResponder bossResponder;

    private float targetX;
    private int moveDirection; // -1 trái, 1 phải
    private bool initialized = false;

    private BossRiderController BossRiderController;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        rb = animator.GetComponent<Rigidbody2D>();
        BossRiderController = animator.GetComponent<BossRiderController>();
        bossTransform = animator.transform;
        animator.SetBool("Run", true);
        player = GameObject.FindGameObjectWithTag("Player")?.transform;

        // THÊM MỚI: Lấy và lưu trữ tham chiếu đến IAttackResponder
        bossResponder = animator.GetComponent<IAttackResponder>();
        if (bossResponder == null)
        {
            Debug.LogError("BossController không implement IAttackResponder hoặc không tồn tại!", animator.gameObject);
            initialized = false;
            return;
        }

        if (player == null)
        {
            Debug.LogWarning("Không tìm thấy nhân vật (Player)");
            initialized = false;
            return;
        }

        // SỬA ĐỔI: Lấy thông tin từ BossController
        var bossCtrl = animator.GetComponent<BossRiderController>();
        if (bossCtrl != null)
        {
            bulletPrefab = bossCtrl.bulletPrefab;
            shootPoint = bossCtrl.shootPoint;
        }

        // Xác định hướng di chuyển (giữ nguyên logic cũ)
        moveDirection = (player.position.x > bossTransform.position.x) ? 1 : -1;
        targetX = bossTransform.position.x + moveDirection * moveDistance;

        shootTimer = 0f;
        initialized = true;
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!initialized) return;

        // Kiểm tra va chạm phía trước
        float checkDistance = 0.5f;
        Vector2 origin = bossTransform.position + (Vector3.right * moveDirection * 0.6f); // 0.6f = nửa thân boss + khoảng cách
        Vector2 dir = Vector2.right * moveDirection;

        RaycastHit2D hit = Physics2D.Raycast(origin, dir, checkDistance, groundLayer);
        Debug.DrawRay(origin, dir * checkDistance, Color.red);
        if (hit.collider != null)
        {
            Debug.Log("⚠️ Boss charge chạm tường, dừng charge!");
            rb.linearVelocity = Vector2.zero;
            animator.SetTrigger("ChargeDone");
            return;
        }

        // Di chuyển bình thường
        float newX = bossTransform.position.x + moveDirection * speed * Time.deltaTime;
        if ((moveDirection == 1 && newX >= targetX) || (moveDirection == -1 && newX <= targetX))
        {
            rb.linearVelocity = Vector2.zero;
            animator.SetTrigger("ChargeDone");
            return;
        }
        rb.linearVelocity = new Vector2(moveDirection * speed, rb.linearVelocity.y);

        // Bắn đạn
        shootTimer += Time.deltaTime;
        if (shootTimer >= shootInterval)
        {
            ShootSpread();
            shootTimer = 0f;
        }

        // Lật mặt
        if (player != null)
        {
            Vector3 scale = bossTransform.localScale;
            scale.x = moveDirection * Mathf.Abs(scale.x);
            bossTransform.localScale = scale;
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
        }
        animator.SetBool("Run", false);
    }

    // =================================================================
    // SỬA ĐỔI QUAN TRỌNG NHẤT NẰM Ở ĐÂY
    // =================================================================
    private void ShootSpread()
    {
        if (shootPoint == null || bossResponder == null) return;

        int bulletCount = 5;
        float spreadAngle = 60f;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = -spreadAngle / 2 + (spreadAngle / (bulletCount - 1)) * i;
            float baseAngle = (bossTransform.localScale.x > 0) ? 0f : 180f;
            Quaternion rotation = Quaternion.Euler(0, 0, baseAngle + angle);

            // SỬ DỤNG OBJECT POOL
            GameObject bulletInstance = ObjectPool.Instance.SpawnFromPool("Bullet", shootPoint.position, Quaternion.identity);

            Bullet bulletScript = bulletInstance.GetComponent<Bullet>();
            if (bulletScript != null)
            {
                Vector2 shotDirection = rotation * Vector2.right;
                bulletScript.Fire(shotDirection, bossResponder);
            }
            else
            {
                Debug.LogError("Viên đạn từ ObjectPool không có script Bullet!", bulletInstance);
            }
        }
    }
}