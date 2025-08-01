using UnityEngine;

public class PlayerCombat : MonoBehaviour
{
    [Header("Components")]
    private Animator anim;
    private PlayerMovement movement;
    private HealthSystem healthSystem;

    [Header("Attack Settings")]
    [SerializeField] private int lightAttackDamage = 10;
    [SerializeField] private int heavyAttackDamage = 20;
    [SerializeField] private float holdThreshold = 0.3f; // Ngưỡng giữ để tính heavy attack

    [Header("Hitboxes")]
    [SerializeField] private GameObject[] attackHitboxes;
    public bool isDead { get; private set; } = false;


    // Combo System
    private int comboCounter = 0;
    private bool heavyAttackTriggered = false; // Cờ để kiểm tra xem heavy attack đã được kích hoạt chưa

    // Input States
    private float holdTimer = 0f;
    private bool isHoldingAttack = false;

    void Awake()
    {
        anim = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
        healthSystem = GetComponent<HealthSystem>();

        DisableAllHitboxes();
    }

    private void OnEnable()
    {
        if (healthSystem != null) healthSystem.OnDeath += HandleDeath;
    }

    private void OnDisable()
    {
        if (healthSystem != null) healthSystem.OnDeath -= HandleDeath;
    }

    void Update()
    {
        if (isDead) return;
        // === LOGIC MỚI CHO HEAVY ATTACK ===
        // Nếu người chơi đang giữ nút tấn công
        if (isHoldingAttack)
        {
            // Tăng bộ đếm thời gian
            holdTimer += Time.deltaTime;

            // Nếu thời gian giữ đã vượt ngưỡng VÀ heavy attack chưa được kích hoạt trong lần nhấn này
            if (holdTimer >= holdThreshold && !heavyAttackTriggered)
            {
                // Đánh dấu là đã kích hoạt heavy attack
                heavyAttackTriggered = true;
                // Thực hiện đòn đánh ngay lập tức!
                PerformHeavyAttack();
            }
        }

        anim.SetBool("IsGrounded", movement.isGrounded);
    }

    // ===== INPUT HANDLING =====
    public void OnAttackButtonDown()
    {
        isHoldingAttack = true;
        holdTimer = 0f;
        heavyAttackTriggered = false; // Reset cờ mỗi khi nhấn nút
    }

    public void OnAttackButtonUp()
    {
        if (isDead) return;
        isHoldingAttack = false;

        // Nếu người chơi nhả nút VÀ một đòn heavy attack chưa từng được kích hoạt
        // thì đó mới là một đòn light attack.
        if (!heavyAttackTriggered)
        {
            PerformLightAttack();
        }
    }

    // ===== ATTACK LOGIC =====
    private void PerformLightAttack()
    {
        if (!movement.isGrounded)
        {
            anim.SetInteger("AttackID", 3); // ID 3: Air Light Attack
            anim.SetTrigger("LightAttack");
            return;
        }

        if (comboCounter < 2)
        {
            comboCounter++;
            anim.SetInteger("AttackID", comboCounter); // ID 1, 2
            anim.SetTrigger("LightAttack");
        }
    }

    private void PerformHeavyAttack()
    {
        // Hủy combo nhẹ nếu đang thực hiện để ưu tiên đòn nặng
        comboCounter = 0; 
        
        int attackId = movement.isGrounded ? 4 : 5; // ID 4: Ground Heavy, ID 5: Air Heavy
        anim.SetInteger("AttackID", attackId);
        anim.SetTrigger("HeavyAttack");
    }

    // ===== METHODS CALLED BY ANIMATION EVENTS =====
    public void ResetCombo()
    {
        comboCounter = 0;
        anim.SetInteger("AttackID", 0);
    }

    public void EnableHitbox(int hitboxIndex)
    {
        if (hitboxIndex < 0 || hitboxIndex >= attackHitboxes.Length) return;
        attackHitboxes[hitboxIndex].SetActive(true);
        
        HitboxController controller = attackHitboxes[hitboxIndex].GetComponent<HitboxController>();
        if (controller != null)
        {
            int currentAttackId = anim.GetInteger("AttackID");
            controller.damage = (currentAttackId == 4 || currentAttackId == 5) ? heavyAttackDamage : lightAttackDamage;
        }
    }

    public void DisableAllHitboxes()
    {
        foreach (var hitbox in attackHitboxes)
        {
            if(hitbox != null) hitbox.SetActive(false);
        }
    }

    // ===== DEATH HANDLING =====
    private void HandleDeath()
    {
        if (isDead) return; // Tránh gọi nhiều lần
        isDead = true;
        anim.SetTrigger("Death");
        movement.enabled = false;
        this.enabled = false;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }
}