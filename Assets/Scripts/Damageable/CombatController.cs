// File: CombatController.cs

using System.Collections.Generic;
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
    public bool isHurt = false;
    protected bool isAttacking = false;
    protected readonly Dictionary<SkillData, float> skillCooldowns = new Dictionary<SkillData, float>();

    // Trong CombatController.cs
    [SerializeField] protected MonsterData monsterData;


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
        Debug.Log($"<color=red>[FINAL DAMAGE]</color> Sát thương cuối cùng được tính là: {finalDamage}. Gây sát thương cho '{hurtbox.healthSystem.gameObject.name}'.");

        // Gây sát thương
       
        hurtbox.healthSystem.TakeDamage(finalDamage, this.gameObject);
        if (currentSkill.knockbackForce > 0)
        {
            Rigidbody2D targetRb = hurtbox.GetComponentInParent<Rigidbody2D>();
            if (targetRb != null)
            {
                // 1. Xác định hướng đẩy ngang (trái hay phải)
                Vector2 horizontalDirection = (targetRb.transform.position.x > transform.position.x) ? Vector2.right : Vector2.left;

                // 2. Tạo vector lực đẩy cuối cùng bằng cách xoay vector ngang theo góc đã định
                // Quaternion.Euler(0, 0, angle) tạo ra một phép xoay quanh trục Z
                Vector2 knockbackDirection = Quaternion.Euler(0, 0, currentSkill.knockbackAngle) * horizontalDirection;

                // 3. Áp dụng lực
                // Sử dụng ForceMode2D.Impulse để tạo một cú đẩy tức thời
                targetRb.AddForce(knockbackDirection * currentSkill.knockbackForce, ForceMode2D.Impulse);
            }
        }
        // ✨ THÊM MỚI: Logic áp dụng Debuff
        if (currentSkill.slowMultiplier < 1f && currentSkill.slowDuration > 0)
        {
            // Thử lấy component PlayerMovement từ đối tượng bị đánh trúng
            PlayerMovement playerMovement = hurtbox.GetComponentInParent<PlayerMovement>();
            if (playerMovement != null)
            {
                // Nếu tìm thấy, áp dụng debuff
                playerMovement.ApplySpeedDebuff(currentSkill.slowMultiplier, currentSkill.slowDuration);
            }
        }
        if (this.gameObject.CompareTag("Player"))
        {
            // Vị trí va chạm là vị trí của hurtbox (của kẻ địch)
            Vector3 impactPosition = hurtbox.transform.position;

            // Gọi hiệu ứng từ Object Pool
            ObjectPool.Instance.SpawnFromPool("PlayerImpactEffect", impactPosition, Quaternion.identity);
        }

        // Tắt hitbox ngay sau khi đánh trúng để tránh gây sát thương nhiều lần trong một đòn
        DisableAllHitboxes();
    }

    // ✨ Logic thực hiện kỹ năng chung
    protected virtual void ExecuteSkill(SkillData skill)
    {
        if (IsDead || skill == null || isAttacking || isHurt) return;

        // ✨ LOGIC COOLDOWN MỚI NẰM Ở ĐÂY
        if (IsSkillOnCooldown(skill))
        {
            // Debug.Log($"Skill '{skill.skillName}' đang trong thời gian hồi chiêu!");
            return; // Skill đang cooldown, không thực hiện
        }
        isAttacking = true; 
        
        // Cập nhật thời gian hồi chiêu mới
        skillCooldowns[skill] = Time.time + skill.cooldown;
        
        currentSkill = skill;
        anim.SetTrigger(skill.animationTrigger);
    }


    protected virtual void AnimationEvent_ActionFinished()
    {
        isAttacking = false;
    }
    
    // ✨ THÊM MỚI: Hàm public để kiểm tra cooldown từ bên ngoài (cho AI)
    public bool IsSkillOnCooldown(SkillData skill)
    {
        // Nếu skill chưa bao giờ được dùng, nó không có trong dictionary -> không cooldown
        if (!skillCooldowns.ContainsKey(skill))
        {
            return false;
        }
        
        // Trả về true nếu thời gian hiện tại vẫn nhỏ hơn thời gian hồi chiêu đã lưu
        return Time.time < skillCooldowns[skill];
    }
    
    #region Animation Events (Chung cho cả Player và Enemy)
    // Animation Event này sẽ được gọi từ animation clip
    // File: CombatController.cs

    public void EnterHurtState()
    {
        if (isHurt || IsDead) return;

        // ✨ LOGIC MỚI BẮT ĐẦU TỪ ĐÂY
        // 1. HỦY TẤT CẢ CÁC TRIGGER HÀNH ĐỘNG ĐANG CHỜ
        // Vòng lặp này sẽ quét qua tất cả các Parameter trong Animator của bạn.
        foreach (AnimatorControllerParameter parameter in anim.parameters)
        {
            // Nếu Parameter đó là một Trigger...
            if (parameter.type == AnimatorControllerParameterType.Trigger)
            {
                // ...hãy dập tắt nó.
                anim.ResetTrigger(parameter.name);
            }
        }

        // 2. CÁC LOGIC CŨ GIỮ NGUYÊN
        isHurt = true;
        isAttacking = false; 

        // Ép buộc tắt Layer Tấn công
        anim.SetLayerWeight(1, 0f);

        // 3. BÂY GIỜ MỚI KÍCH HOẠT TRIGGER HURT
        // Vì tất cả các trigger khác đã bị hủy, chỉ có Hurt được thực thi.
        anim.SetTrigger("Hurt"); 
    }

    // ✨ HÀM NÀY SẼ ĐƯỢC GỌI BẰNG ANIMATION EVENT
    public void AnimationEvent_ExitHurtState()
    {
        isHurt = false;
    }
    public void AnimationEvent_EnableHitbox()
    {
        if (IsDead || currentSkill == null) return;

        int index = currentSkill.hitboxIndex;
        if (attackHitboxes != null && index >= 0 && index < attackHitboxes.Length)
        {
            if (attackHitboxes[index] != null)
            {
                Debug.Log($"✅ Hitbox [{index}] đã được bật cho skill: {currentSkill.skillName}");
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
    public virtual void HandleDeath()
    {
        if (IsDead) return;
        IsDead = true;
        anim.SetBool("isDead", true); // Hoặc SetTrigger("Death") tùy vào Animator của bạn
        GetComponent<Collider2D>().enabled = false;

        var rb = GetComponent<Rigidbody2D>();
        if(rb != null) rb.simulated = false;

        // Lấy exp từ monsterData nếu có
        int expToGive = 0;
        if (monsterData != null)
        {
            expToGive = monsterData.expReward;
        }

        // Cộng EXP cho Player
        PlayerExperience playerExp = FindFirstObjectByType<PlayerExperience>();
        if (playerExp != null && expToGive > 0)
        {
            playerExp.AddExperience(expToGive);
            Debug.Log($"Player nhận được {expToGive} EXP từ {monsterData.monsterName}");

            Popup.Create(expToGive, transform.position, transform, PopupType.Exp);
        }
        // Vô hiệu hóa script này để dừng các hành động
        this.enabled = false;


    }
    #endregion
}