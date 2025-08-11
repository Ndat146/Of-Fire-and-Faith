// File: PlayerCombat.cs

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : CombatController // ✨ Kế thừa từ CombatController
{
    [Header("Player Skills")]
    [SerializeField] private SkillData groundLightAttack1;
    [SerializeField] private SkillData groundLightAttack2;
    [SerializeField] private SkillData groundComboFinisher; // Đòn đánh thứ 3
    [SerializeField] private SkillData airLightAttack;
    [SerializeField] private SkillData groundHeavyAttack;
    [SerializeField] private SkillData airHeavyAttack;
    [Header("Special Skills")]
    [Tooltip("Gán asset SkillData cho LightCut khí vào đây")]
    [SerializeField] private SkillData projectileSkill;
    [Tooltip("Gán asset SkillData cho HolySlash khí vào đây")]
    [SerializeField] private SkillData holySlashSkill; // ✨ Thêm biến cho Holy Slash nếu cần
    [Tooltip("Gán asset SkillData cho chiêu hồi máu vào đây")]
    [SerializeField] private SkillData healSkill;
    [Tooltip("Gán asset SkillData cho chiêu buff vào đây")]
    [SerializeField] private SkillData buffSkill;
    private Dictionary<SkillData, float> skillCooldowns = new Dictionary<SkillData, float>();
    [Header("Skill Specifics")]
    [SerializeField] private Transform projectileSpawnPoint;
    
    // Components
    private PlayerMovement movement;

    // State
    private int comboCounter = 0;
    private int originalAttackDamage; // Biến để lưu lại sát thương gốc
    

    protected override void Awake()
    {
        base.Awake(); // ✨ Gọi hàm Awake của lớp cha
        movement = GetComponent<PlayerMovement>();
    }

    void Update()
    {
        if (IsDead) return;

        // Cập nhật trạng thái trên không cho Animator
        anim.SetBool("IsGrounded", movement.isGrounded);
    }
    
    private void OnEnable()
    {
        PlayerInputManager.OnLightAttackPressed += OnLightAttack; // Sửa tên hàm nếu cần
        PlayerInputManager.OnHeavyAttackPressed += OnHeavyAttack;
        PlayerInputManager.OnSkill1Pressed += UseProjectileSkill;
        PlayerInputManager.OnSkill2Pressed += UseHealSkill;
        PlayerInputManager.OnSkill3Pressed += UseBuffSkill;
        PlayerInputManager.OnSkill4Pressed += UseHolySlashSkill; // ✨ Thêm sự kiện cho Holy Slash
    }

    private void OnDisable()
    {
        PlayerInputManager.OnLightAttackPressed -= OnLightAttack;
        PlayerInputManager.OnHeavyAttackPressed -= OnHeavyAttack;
        PlayerInputManager.OnSkill1Pressed -= UseProjectileSkill;
        PlayerInputManager.OnSkill2Pressed -= UseHealSkill;
        PlayerInputManager.OnSkill3Pressed -= UseBuffSkill;
        PlayerInputManager.OnSkill4Pressed -= UseHolySlashSkill; // ✨ Thêm sự kiện cho Holy Slash
    }
    
    // ♻️ Sửa đổi OnHitboxCollision để chỉ gây sát thương lên "Enemy"
    public override void OnHitboxCollision(Hurtbox hurtbox)
    {
        if (hurtbox.healthSystem.gameObject.CompareTag("Enemy"))
        {
            base.OnHitboxCollision(hurtbox); // Gọi logic tính sát thương của lớp cha
        }
    }
    private IEnumerator ApplyAttackBuffCoroutine(SkillData buffSkill)
    {
        Debug.Log("Buff tăng tấn công được kích hoạt!");
        // Lưu lại sát thương gốc
        originalAttackDamage = stats.baseAttackDamage;
        // Tăng sát thương
        stats.baseAttackDamage = Mathf.RoundToInt(originalAttackDamage * buffSkill.attackBuffMultiplier);

        // TODO: Bật hiệu ứng hình ảnh cho buff ở đây

        // Chờ hết thời gian buff
        yield return new WaitForSeconds(buffSkill.buffDuration);

        // Trả lại sát thương về như cũ
        stats.baseAttackDamage = originalAttackDamage;
        Debug.Log("Buff kết thúc, sát thương trở lại bình thường.");
        // TODO: Tắt hiệu ứng hình ảnh của buff ở đây
    }
    public void UseProjectileSkill()
    {
        if (!PlayerInputManager.isInputEnabled) return;
        // ExecuteSkill sẽ tự động kiểm tra cooldown và các điều kiện khác
        ExecuteSkill(projectileSkill);
    }
    
    public void UseHolySlashSkill()
    {
        if (!PlayerInputManager.isInputEnabled) return;
        // ExecuteSkill sẽ tự động kiểm tra cooldown và các điều kiện khác
        ExecuteSkill(holySlashSkill);
    }
    
    public void UseHealSkill()
    {
        if (!PlayerInputManager.isInputEnabled) return;
        ExecuteSkill(healSkill);
    }

    public void UseBuffSkill()
    {
        if (!PlayerInputManager.isInputEnabled) return;
        ExecuteSkill(buffSkill);
    }
    
    public void AnimationEvent_SpawnProjectile()
    {
        if (currentSkill == null || currentSkill.projectilePrefab == null || projectileSpawnPoint == null) return;

        // Tạo kiếm khí từ prefab
        GameObject projGO = Instantiate(currentSkill.projectilePrefab, projectileSpawnPoint.position, projectileSpawnPoint.rotation);
    
        // Lật hình ảnh của kiếm khí (giữ lại để hình ảnh đúng hướng)
        projGO.transform.localScale = new Vector3(
            this.transform.localScale.x,
            projGO.transform.localScale.y,
            projGO.transform.localScale.z
        );

        // ✨ LOGIC MỚI BẮT ĐẦU TỪ ĐÂY
    
        // 1. Xác định hướng bắn dựa trên hướng của Player
        Vector2 moveDirection = transform.localScale.x > 0 ? Vector2.right : Vector2.left;

        // 2. Lấy Rigidbody2D của kiếm khí
        Rigidbody2D projRb = projGO.GetComponent<Rigidbody2D>();

        // 3. Truyền vận tốc ban đầu cho kiếm khí
        if (projRb != null)
        {
            projRb.linearVelocity = moveDirection * currentSkill.projectileSpeed;
        }

        // 4. Truyền các thông số khác vào script Projectile
        Projectile projectile = projGO.GetComponent<Projectile>();
        if (projectile != null)
        {
            // Không cần truyền speed nữa vì chúng ta đã dùng velocity
            // projectile.speed = currentSkill.projectileSpeed; 
        
            projectile.damage = Mathf.RoundToInt(stats.baseAttackDamage * currentSkill.damageMultiplier);
            projectile.knockbackForce = currentSkill.knockbackForce;
            projectile.lifetime = currentSkill.projectileLifetime;
            projectile.knockbackAngle = currentSkill.knockbackAngle;
            projectile.behaviour = currentSkill.behaviour;
        }
    }
    #region Input Handling
    // Gọi hàm này từ Input System khi bấm nút Đánh Thường
    public void OnLightAttack()
    {
        if (!PlayerInputManager.isInputEnabled) return;
        if (IsDead) return;
        
        if (isAttacking) return;
        
        if (movement.isGrounded)
        {
            PerformGroundLightCombo();
        }
        else
        {
            ExecuteSkill(airLightAttack);
        }
    }

    // Gọi hàm này từ Input System khi bấm nút Đánh Nặng
    public void OnHeavyAttack()
    {
        if (!PlayerInputManager.isInputEnabled) return;
        if (IsDead || isAttacking) return;
        
        if (movement.isGrounded)
        {
            ExecuteSkill(groundHeavyAttack);
        }
        else
        {
            ExecuteSkill(airHeavyAttack);
        }
    }
    #endregion

    #region Attack Logic
    protected override void ExecuteSkill(SkillData skill)
    {
        if (IsDead || skill == null || isAttacking) return;
        if (skillCooldowns.ContainsKey(skill))
        {
            if (Time.time < skillCooldowns[skill])
            {
                Debug.Log($"Skill '{skill.skillName}' đang trong thời gian hồi chiêu!");
                return; // Skill đang cooldown, không thực hiện
            }
        }

        // Cập nhật thời gian hồi chiêu mới
        skillCooldowns[skill] = Time.time + skill.cooldown;
        
        // Khóa input ngay khi bắt đầu tấn công
        isAttacking = true; 
        anim.SetLayerWeight(1, 1f);
        currentSkill = skill;
        anim.SetTrigger(skill.animationTrigger);
        HandleSpecialSkillEffects(skill);
    }
    
    private void HandleSpecialSkillEffects(SkillData skill)
    {
        // Skill hồi máu
        if (skill.healAmount > 0)
        {
            healthSystem.Heal(skill.healAmount);
        }
        // Skill buff
        if (skill.attackBuffMultiplier > 0 && skill.buffDuration > 0)
        {
            StartCoroutine(ApplyAttackBuffCoroutine(skill));
        }
    }
    private void PerformGroundLightCombo()
    {
        comboCounter++;
        SkillData skillToUse = null;
        switch (comboCounter)
        {
            case 1: skillToUse = groundLightAttack1; break;
            case 2: skillToUse = groundLightAttack2; break;
            case 3: skillToUse = groundComboFinisher; break;
            default:
                comboCounter = 1;
                skillToUse = groundLightAttack1;
                break;
        }
        
        if (skillToUse != null)
        {
            ExecuteSkill(skillToUse);
        }
    }
    #endregion
    
    #region Animation Events
    
    // ✨ EVENT MỚI: Được gọi giữa animation để cho phép combo tiếp theo
    // Tên cũ là AnimationEvent_AttackFinished
    public void AnimationEvent_ActionFinished()
    {
        isAttacking = false;
    }
    public void AnimationEvent_OpenComboWindow()
    {
        // Mở khóa, cho phép nhận input cho đòn tiếp theo
        isAttacking = false;
    }

    // ✨ EVENT MỚI: Được gọi ở cuối animation để reset combo nếu người chơi không bấm tiếp
    // Tên cũ là AnimationEvent_ResetCombo
    public void AnimationEvent_ResetState()
    {
        // Đảm bảo rằng nhân vật được reset về trạng thái sẵn sàng
        isAttacking = false; 
        comboCounter = 0;
    }

    #endregion
    
    #region Death Handling
    protected override void HandleDeath()
    {
        base.HandleDeath();
        movement.enabled = false;
        // Phương pháp 1: Đổi Tag
        this.gameObject.tag = "Untagged"; 

        // Phương pháp 2: Đổi Layer
        this.gameObject.layer = LayerMask.NameToLayer("Dead");

        // Logic game
        anim.SetTrigger("Death");
        movement.enabled = false;
        GetComponent<Collider2D>().enabled = false; // Tắt va chạm chính
    
        // Tắt tất cả các Hurtbox
        foreach(Hurtbox hurtbox in GetComponentsInChildren<Hurtbox>())
        {
            hurtbox.GetComponent<Collider2D>().enabled = false;
        }

    }
    #endregion
    // Thêm hàm này vào bất kỳ đâu bên trong lớp PlayerCombat
    public void PlaySound(string soundName)
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Play(soundName);
        }
    }
}