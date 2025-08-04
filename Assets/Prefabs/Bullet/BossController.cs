// // File: BossController.cs (Phiên bản hoàn thiện)
// using UnityEngine;
//
// // Yêu cầu Boss phải có các component này để hoạt động
// [RequireComponent(typeof(HealthSystem))]
// [RequireComponent(typeof(CharacterStats))]
// public class BossController : MonoBehaviour, IAttackResponder // <-- THÊM IAttackResponder
// {
//     [Header("Thiết lập bắn")]
//     public GameObject bulletPrefab;
//     public Transform shootPoint; // Nên đổi tên thành firePoint cho nhất quán
//
//     [Header("Mục tiêu")]
//     private Transform player;
//
//     private Animator animator;
//
//     [Header("Cooldown kỹ năng")]
//     public float attackInterval = 5f; // Đổi thành khoảng thời gian giữa các đòn tấn công
//     private float attackTimer = 0f;
//
//     private bool isDead = false;
//
//     [Header("Data")]
//     public MonsterData monsterData;
//
//     // Components
//     private HealthSystem healthSystem;
//     private CharacterStats characterStats;
//     private float moveSpeed;
//     private AttackData attackData;
//
//     private int attackIndex = 0; // 0 = Charge, 1 = Stomp
//
//     // SỬA ĐỔI: Sử dụng Awake để lấy Components
//     void Awake()
//     {
//         animator = GetComponent<Animator>();
//         healthSystem = GetComponent<HealthSystem>();
//         characterStats = GetComponent<CharacterStats>();
//
//         // Tìm người chơi trong scene
//         player = GameObject.FindGameObjectWithTag("Player")?.transform;
//
//         // Đăng ký sự kiện OnDeath
//         healthSystem.OnDeath += HandleDeath;
//     }
//
//     // SỬA ĐỔI: Gọi InitializeFromData trong Start
//     void Start()
//     {
//         if (monsterData != null)
//         {
//             InitializeFromData();
//         }
//         else
//         {
//             Debug.LogError("Chưa gán MonsterData cho Boss!", this);
//         }
//
//         if (player == null)
//         {
//             Debug.LogError("Boss không tìm thấy Player trong Scene!", this);
//             this.enabled = false;
//         }
//
//         // Khởi tạo timer để boss tấn công ngay khi bắt đầu
//         attackTimer = attackInterval;
//     }
//
//     // SỬA ĐỔI: Logic AI trong Update
//     void Update()
//     {
//         if (isDead || player == null) return;
//
//         // Hướng mặt về phía người chơi (Tùy chọn)
//         FacePlayer();
//
//         attackTimer += Time.deltaTime;
//
//         if (attackTimer >= attackInterval)
//         {
//             // Thực hiện đòn tấn công tiếp theo
//             if (attackIndex == 0)
//             {
//                 animator.SetTrigger("DoCharge"); // Animation này sẽ bắn đạn
//             }
//             else
//             {
//                 animator.SetTrigger("DoStomp");  // Animation này có thể làm gì đó khác
//             }
//
//             // Chuyển sang đòn tấn công kế và reset timer
//             attackIndex = (attackIndex + 1) % 2;
//             attackTimer = 0f;
//         }
//     }
//
//     // THÊM MỚI: Hàm để lật mặt về phía người chơi
//     void FacePlayer()
//     {
//         if (player.position.x > transform.position.x && transform.localScale.x < 0)
//         {
//             transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
//         }
//         else if (player.position.x < transform.position.x && transform.localScale.x > 0)
//         {
//             transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
//         }
//     }
//
//     // THÊM MỚI: Hàm bắn đạn, sẽ được gọi bởi Animation Event
//     public void FireBullet()
//     {
//         if (isDead || bulletPrefab == null || shootPoint == null || player == null) return;
//
//         GameObject bulletInstance = Instantiate(bulletPrefab, shootPoint.position, shootPoint.rotation);
//         Bullet bullet = bulletInstance.GetComponent<Bullet>();
//
//         if (bullet != null)
//         {
//             Vector2 direction = (player.position - shootPoint.position).normalized;
//             // "Đưa thông tin" cho viên đạn và khai hỏa
//             bullet.Fire(direction, this);
//         }
//     }
//
//     // THÊM MỚI: Triển khai hàm từ Interface IAttackResponder
//     public void OnHitboxCollision(Hurtbox hurtbox)
//     {
//         if (isDead) return;
//
//         // Chỉ gây sát thương lên Player
//         if (hurtbox.healthSystem.gameObject.CompareTag("Player"))
//         {
//             if (attackData == null) return;
//
//             float calculatedDamage = characterStats.baseAttackDamage * attackData.damageMultiplier;
//             int finalDamage = Mathf.RoundToInt(calculatedDamage);
//
//             hurtbox.healthSystem.TakeDamage(finalDamage);
//         }
//     }
//
//     // THÊM MỚI: Hàm xử lý cái chết
//     private void HandleDeath()
//     {
//         isDead = true;
//         animator.SetBool("isDead", true);
//         // Vô hiệu hóa các hành vi khác
//         this.enabled = false;
//         GetComponent<Collider2D>().enabled = false;
//         // Hủy đối tượng sau 3 giây
//         Destroy(gameObject, 3f);
//     }
//
//     private void OnDestroy()
//     {
//         if (healthSystem != null)
//         {
//             healthSystem.OnDeath -= HandleDeath;
//         }
//     }
//
//     // Giữ nguyên hàm này
//     public virtual void InitializeFromData()
//     {
//         this.moveSpeed = monsterData.speed;
//         this.attackData = monsterData.attackData;
//         characterStats.baseAttackDamage = monsterData.baseAttackDamage;
//         healthSystem.Initialize((int)monsterData.health);
//     }
// }