using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class EnemyBase : MonoBehaviour
{
    [Header("Data")]
    [Tooltip("Dữ liệu gốc của quái vật, được gán bởi RoomManager khi spawn")]
    public MonsterData monsterData;
    
    [Header("Detection and Movement")]
    public float detectionRange = 10f;
    public float attackRange = 2f;
    // THAY ĐỔI 2: Xóa 'public float moveSpeed' vì sẽ đọc từ monsterData
    protected float moveSpeed; // Dùng biến nội bộ;
    
    [Header("Components")] // Các component cần thiết
    public Animator animator;

    // THAY ĐỔI 1: Thêm tham chiếu đến HealthSystem
    private HealthSystem healthSystem;
    
    [Header("Health and UI")]
    // THAY ĐỔI 3: Xóa 'public float maxHealth'
    protected float maxHealth; // Dùng biến nội bộ
    protected float currentHealth;
    public GameObject healthBarPrefab;

    
    [Header("Enemy State and References")]
    public Transform player;  
    public Camera mainCamera;

    [Header("Die and Damage")]
    protected bool isDead = false;

    private IEnemyState currentState;
    private RoomManager roomManager;
    private GameObject healthBarInstance;


    public void SetRoomManager(RoomManager manager)
    {
        roomManager = manager;
    }
    // THAY ĐỔI 2: Dùng Awake để lấy các component và đăng ký sự kiện
    protected virtual void Awake()
    {
        // Lấy component HealthSystem trên cùng GameObject
        healthSystem = GetComponent<HealthSystem>();
        if (healthSystem == null)
        {
            Debug.LogError("Enemy " + gameObject.name + " thiếu component HealthSystem!");
            return;
        }

        // ĐÂY LÀ PHẦN QUAN TRỌNG NHẤT:
        // Đăng ký lắng nghe sự kiện OnDeath.
        // Dòng này có nghĩa là: "Khi HealthSystem phát tín hiệu OnDeath, hãy gọi hàm HandleDeath của tôi"
        healthSystem.OnDeath += HandleDeath;

        if (monsterData != null)
        {
            InitializeFromData();
        }
    }

    private void OnDestroy()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDeath -= HandleDeath;
        }
    }
    
    protected virtual void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        currentHealth = maxHealth;

        if (mainCamera == null)
            mainCamera = Camera.main;

        SetState(new IdleState(this));
    }
    
    // THAY ĐỔI 5: Hàm mới để thiết lập chỉ số từ ScriptableObject
    // THAY ĐỔI 3: Hàm InitializeFromData giờ sẽ thiết lập cho HealthSystem
    public virtual void InitializeFromData()
    {
        if (monsterData == null) return;
        
        this.moveSpeed = monsterData.speed;
        healthSystem.Initialize((int)monsterData.health);

        if (healthBarPrefab != null && FindObjectOfType<Canvas>() != null)
        {
            // THAY ĐỔI 2: Lưu lại instance của thanh máu vào biến vừa tạo
            healthBarInstance = Instantiate(healthBarPrefab, FindObjectOfType<Canvas>().transform);
            healthBarInstance.GetComponent<EnemyHealthBar>().Initialize(healthSystem);
        }
    }

    protected virtual void Update()
    {
        if (isDead) return;
        if (currentState != null)
        {
            currentState.UpdateState();
        }
    }

    public void SetState(IEnemyState newState)
    {
        currentState?.ExitState();
        currentState = newState;
        currentState.EnterState();
    }

    public Transform GetPlayer()
    {
        return player; 
    }
    
    // THAY ĐỔI 4: Xóa hoàn toàn hàm TakeDamage() và Die() cũ.
    // Thay vào đó, tạo một hàm xử lý sự kiện chết.
    protected virtual void HandleDeath()
    {
        if (isDead) return;
        isDead = true;
        currentState = null; // Ngừng State Machine

        Debug.Log("EnemyBase nhận được tín hiệu chết từ HealthSystem. Bắt đầu xử lý...");

        // Chứa tất cả logic xử lý khi chết ở đây
        if (roomManager != null)
        {
            roomManager.OnMonsterDefeated(this.gameObject);
        }

        if (animator != null) animator.SetTrigger("Die");
        
        if (healthBarInstance != null)
        {
            Destroy(healthBarInstance);
        }
        GetComponent<Collider2D>().enabled = false;
        Destroy(gameObject, 2f);
    }

    public virtual void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);

        float sign = Mathf.Sign(direction.x); 
        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * sign, transform.localScale.y, transform.localScale.z);

        animator.SetBool("IsWalking", true);
    }

    public virtual void AttackPlayer()
    {
        animator.SetTrigger("AttackTrigger");
        animator.SetBool("IsAttacking", true);
        // player.GetComponent<PlayerCombat>().TakeDamage(10);
    }

    public virtual void StopAttack()
    {
        animator.SetBool("IsAttacking", false);
        animator.SetBool("IsWalking", false);
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}

public interface IEnemyState
{
    void EnterState();
    void UpdateState();
    void ExitState();
}

public class ChaseState : IEnemyState
{
    private EnemyBase enemy;

    public ChaseState(EnemyBase enemy)
    {
        this.enemy = enemy;
    }

    public void EnterState()
    {
        enemy.animator.SetBool("IsWalking", true);
    }

    public void UpdateState()
    {
        if (Vector2.Distance(enemy.transform.position, enemy.player.position) <= enemy.attackRange)
        {
            enemy.SetState(new AttackState(enemy));  // Chuyển sang trạng thái Attack khi vào tầm tấn công
        }
        else if (Vector2.Distance(enemy.transform.position, enemy.player.position) > enemy.detectionRange)
        {
            enemy.SetState(new IdleState(enemy));  // Chuyển sang trạng thái Idle khi player ra khỏi tầm phát hiện
        }
        else
        {
            enemy.MoveTowardsPlayer();  // Quái tiếp tục đuổi theo player
        }
    }

    public void ExitState()
    {
        enemy.animator.SetBool("IsWalking", false);
    }
}

public class AttackState : IEnemyState
{
    private EnemyBase enemy;

    public AttackState(EnemyBase enemy)
    {
        this.enemy = enemy;
    }

    public void EnterState()
    {
        enemy.animator.SetBool("IsAttacking", true);
    }

    public void UpdateState()
    {

        // Không di chuyển trong trạng thái tấn công, chỉ thực hiện animation tấn công
        if (Vector2.Distance(enemy.transform.position, enemy.player.position) > enemy.attackRange)
        {
            enemy.SetState(new ChaseState(enemy));  // Quay lại trạng thái Chase nếu ra ngoài phạm vi tấn công
        }
        else
        {
            Debug.Log("Calling AttackPlayer!");
            enemy.AttackPlayer();  // Quái tiếp tục tấn công player khi trong tầm
        }
    }

    public void ExitState()
    {
        enemy.StopAttack();
    }
}

public class IdleState : IEnemyState
{
    private EnemyBase enemy;

    public IdleState(EnemyBase enemy)
    {
        this.enemy = enemy;
    }

    public void EnterState()
    {
        enemy.animator.SetBool("IsWalking", false);
    }

    public void UpdateState()
    {
        // Nếu có người chơi trong phạm vi detection range thì chuyển sang trạng thái Chase
        if (Vector2.Distance(enemy.transform.position, enemy.player.position) <= enemy.detectionRange)
        {
            enemy.SetState(new ChaseState(enemy));
        }
    }

    public void ExitState() { }
}
