// File: CombatController.cs
using UnityEngine;

// Lớp trừu tượng làm nền tảng cho PlayerCombat và EnemyBase
[RequireComponent(typeof(Animator), typeof(HealthSystem))]
public abstract class CombatController : MonoBehaviour, IAttackResponder
{
    [Header("Core Character Data")]
    [Tooltip("Kéo ScriptableObject chứa chỉ số cơ bản vào đây")]
    public CharacterStats stats;

    [Header("Combat Setup")]
    [Tooltip("Kéo các GameObject chứa script AttackHitbox vào đây")]
    [SerializeField] protected AttackHitbox[] attackHitboxes;
    
    // Components
    protected Animator anim;
    protected HealthSystem healthSystem;

    // State
    public bool IsDead { get; protected set; } = false;
    protected SkillData currentSkill; // ✨ Biến lưu lại kỹ năng đang thực hiện

    protected virtual void Awake()
    {
        anim = GetComponent<Animator>();
        healthSystem = GetComponent<HealthSystem>();
        
        // Đăng ký sự kiện chết
        if (healthSystem != null)
        {
            healthSystem.OnDeath += HandleDeath;
        }
        else
        {
            Debug.LogError($"Không tìm thấy HealthSystem trên {gameObject.name}");
        }
    }

    protected virtual void Start()
    {
        // Khởi tạo chỉ số từ ScriptableObject
        if (stats != null)
        {
            healthSystem.Initialize(stats.maxHealth);
        }
        else
        {
             Debug.LogError($"Chưa gán CharacterCoreData cho {gameObject.name}");
        }

        DisableAllHitboxes();
    }

    protected virtual void OnDestroy()
    {
        if (healthSystem != null)
        {
            healthSystem.OnDeath -= HandleDeath;
        }
    }

    // ✨ Logic xử lý va chạm chung
    public virtual void OnHitboxCollision(Hurtbox hurtbox)
    {
        if (IsDead || currentSkill == null) return;
        
        // Tính sát thương
        float calculatedDamage = stats.baseAttackDamage * currentSkill.damageMultiplier;
        int finalDamage = Mathf.RoundToInt(calculatedDamage);
        
        // Gây sát thương
        hurtbox.healthSystem.TakeDamage(finalDamage);

        // Tắt hitbox ngay sau khi đánh trúng để tránh gây sát thương nhiều lần trong một đòn
        DisableAllHitboxes();
    }

    // ✨ Logic thực hiện kỹ năng chung
    protected virtual void ExecuteSkill(SkillData skill)
    {
        if (IsDead || skill == null) return;
        currentSkill = skill;
        anim.SetTrigger(skill.animationTrigger);
    }
    
    #region Animation Events (Chung cho cả Player và Enemy)
    // Animation Event này sẽ được gọi từ animation clip
    public void AnimationEvent_EnableHitbox()
    {
        if (IsDead || currentSkill == null) return;
        
        int index = currentSkill.hitboxIndex;
        if (attackHitboxes != null && index >= 0 && index < attackHitboxes.Length)
        {
            if (attackHitboxes[index] != null)
            {
                attackHitboxes[index].SetActive(true);
            }
        }
    }

    // Animation Event này sẽ được gọi từ animation clip
    public void AnimationEvent_DisableAllHitboxes()
    {
        DisableAllHitboxes();
    }

    // Hàm public để tắt hitbox bên ngoài
    public void DisableAllHitboxes()
    {
        if (attackHitboxes == null) return;
        foreach (var hitbox in attackHitboxes)
        {
            if (hitbox != null) hitbox.SetActive(false);
        }
    }
    #endregion

    #region Death
    protected virtual void HandleDeath()
    {
        if (IsDead) return;
        IsDead = true;
        anim.SetBool("isDead", true); // Hoặc SetTrigger("Death") tùy vào Animator của bạn
        GetComponent<Collider2D>().enabled = false;

        var rb = GetComponent<Rigidbody2D>();
        if(rb != null) rb.simulated = false;

        // Vô hiệu hóa script này để dừng các hành động
        this.enabled = false;
    }
    #endregion
}