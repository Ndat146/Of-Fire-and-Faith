using UnityEngine;

public class EnemyBase : MonoBehaviour,IAttackResponder
{
    #region Components and Variables
    [Header("Data")]
    public MonsterData monsterData;

    [Header("Components")]
    private Animator animator;
    private Rigidbody2D rb;
    private HealthSystem healthSystem;
    private CharacterStats characterStats;
    private Transform player;
    private RoomManager roomManager;
    
    [Header("Debug")]
    [SerializeField] private bool debugMode = true;

    [Header("AI Settings")]
    [SerializeField] private float detectionRange = 10f;
    [SerializeField] private float attackRange = 2f;
    
    [Header("Combat")]
    [SerializeField] private AttackHitbox[] attackHitboxes;


    // State Variables
    private bool isDead = false;
    private float moveSpeed;
    private AttackData attackData;
    #endregion

    #region Unity Lifecycle Methods
    protected virtual void Awake()
    {
        if (debugMode)
        {
            Debug.Log($"Hitboxes count: {attackHitboxes?.Length ?? 0}");
            for (int i = 0; i < (attackHitboxes?.Length ?? 0); i++)
            {
                Debug.Log($"Hitbox {i}: {(attackHitboxes[i] != null ? attackHitboxes[i].name : "NULL")}");
            }
        }
        animator = GetComponent<Animator>();
        rb = GetComponent<Rigidbody2D>();
        healthSystem = GetComponent<HealthSystem>();
        characterStats = GetComponent<CharacterStats>();

        player = GameObject.FindGameObjectWithTag("Player")?.transform;
        
        healthSystem.OnDeath += HandleDeath;
        DisableAllHitboxes();
    }

    protected virtual void OnDestroy()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDeath -= HandleDeath;
        }
    }

    protected virtual void Start()
    {
        if (monsterData != null)
        {
            InitializeFromData();
        }
        if (player == null)
        {
            Debug.LogError("AI của Enemy không tìm thấy Player trong Scene!", this);
            this.enabled = false;
        }
    }

    // UPDATE GIỜ LÀ BỘ NÃO CỦA AI
    
    protected virtual void Update()
    {
        if (isDead || player == null) return;

        // 1. Tính khoảng cách đến người chơi
        float distance = Vector2.Distance(transform.position, player.position);

        // 2. Tự so sánh và lấy kết quả True/False
        bool inAttackRange = distance <= this.attackRange;
        bool inDetectionRange = distance <= this.detectionRange;

        // 3. "Bơm" các kết quả True/False này vào Animator
        animator.SetBool("isPlayerInAttackRange", inAttackRange);
        animator.SetBool("isPlayerInDetectionRange", inDetectionRange);
    }
    
    
    protected virtual void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, detectionRange);
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
    #endregion

    #region Setup
    public virtual void InitializeFromData()
    {
        this.moveSpeed = monsterData.speed;
        this.attackData = monsterData.attackData;
        characterStats.baseAttackDamage = monsterData.baseAttackDamage;
        healthSystem.Initialize((int)monsterData.health);
    }

    public void SetRoomManager(RoomManager manager)
    {
        roomManager = manager;
    }
    #endregion

    #region Action Methods (Called by Behaviours or Events)
    public void MoveTowardsPlayer()
    {
        if (isDead || player == null)
        {
            rb.linearVelocity = new Vector2(0, rb.linearVelocity.y);
            return;
        }

        Vector2 direction = (player.position - transform.position).normalized;
        rb.linearVelocity = new Vector2(direction.x * moveSpeed, rb.linearVelocity.y);

        // Lật mặt
        if (direction.x > 0 && transform.localScale.x < 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
        else if (direction.x < 0 && transform.localScale.x > 0)
        {
            transform.localScale = new Vector3(-transform.localScale.x, transform.localScale.y, transform.localScale.z);
        }
    }
    
    public void OnHitboxCollision(Hurtbox hurtbox)
    {
        if (isDead) return;

        // ✨ THAY ĐỔI: Kiểm tra tag của GameObject chứa HealthSystem, tức là đối tượng gốc.
        if (hurtbox.healthSystem.gameObject.CompareTag("Player"))
        {
            if (attackData == null) return;

            float calculatedDamage = characterStats.baseAttackDamage * attackData.damageMultiplier;
            int finalDamage = Mathf.RoundToInt(calculatedDamage);
        
            hurtbox.healthSystem.TakeDamage(finalDamage);
            DisableAllHitboxes();
        }
    }
    // Animation Event sẽ bật/tắt Hitbox
    public void EnableHitbox(int hitboxIndex)
    {
        if (isDead || attackHitboxes == null || hitboxIndex < 0 || hitboxIndex >= attackHitboxes.Length)
        {
            Debug.LogWarning($"[EnableHitbox] Lỗi: Index không hợp lệ hoặc mảng hitbox null. Index: {hitboxIndex}", this);
            return;
        }

        if (attackHitboxes[hitboxIndex] == null)
        {
            Debug.LogWarning($"[EnableHitbox] Hitbox tại index {hitboxIndex} là null!", this);
            return;
        }
        attackHitboxes[hitboxIndex].SetActive(true);
    }

    public void DisableAllHitboxes()
    {
        if (attackHitboxes == null) return;
        foreach (var hitbox in attackHitboxes)
        {
            if (hitbox != null) hitbox.SetActive(false);
        }
    }
    #endregion

    #region Death Handling
    protected virtual void HandleDeath()
    {
        if (isDead) return;
        isDead = true;

        animator.SetBool("isDead", true); 
        GetComponent<Collider2D>().enabled = false;
        rb.simulated = false;

        if (roomManager != null)
        {
            roomManager.OnMonsterDefeated(this.gameObject);
        }
        
        Destroy(gameObject, 2f);
    }
    #endregion
}