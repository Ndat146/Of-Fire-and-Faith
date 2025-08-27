// File: PlayerCombat.cs

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCombat : CombatController // ✨ Kế thừa từ CombatController
{
    [Header("Base Skill Assets")]
    [Tooltip("Kéo TẤT CẢ các file SkillData gốc của nhân vật vào đây")]
    public SkillData[] baseSkills;
    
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
    [Header("Skill Specifics")]
    [SerializeField] private Transform projectileSpawnPoint;
    [Header("Movement Skills")]
    [Tooltip("Kéo asset SkillData của Dash vào đây")]
    public SkillData dashSkillData; // Nơi để chứa asset DashSkill
    
    public Transform overheadSpawnPoint;

    // Components
    private PlayerMovement movement;

    // State
    private int comboCounter = 0;
    private int originalAttackDamage; // Biến để lưu lại sát thương gốc

    public float moveSpeed { get; internal set; }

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
        PlayerInputManager.OnSkill4Pressed += HandleHolySlashInput;
        PlayerInputManager.OnDashPressed += HandleDashInput;

    }

    private void OnDisable()
    {
        PlayerInputManager.OnLightAttackPressed -= OnLightAttack;
        PlayerInputManager.OnHeavyAttackPressed -= OnHeavyAttack;
        PlayerInputManager.OnSkill1Pressed -= UseProjectileSkill;
        PlayerInputManager.OnSkill2Pressed -= UseHealSkill;
        PlayerInputManager.OnSkill3Pressed -= UseBuffSkill;
        PlayerInputManager.OnSkill4Pressed -= HandleHolySlashInput;
        PlayerInputManager.OnDashPressed -= HandleDashInput;

    }
    private void HandleHolySlashInput()
    {
        if (holySlashSkill != null)
        {
            // Dùng hàm ExecuteSkill có sẵn, nó sẽ tự lo cooldown và animation
            ExecuteSkill(holySlashSkill);
        }
        else
        {
            Debug.LogWarning("Chưa gán SkillData cho Holy Slash trong PlayerCombat!");
        }
    }
    private void HandleDashInput()
    {
        if (IsDead || isAttacking || isHurt || dashSkillData == null || movement == null) return;

        // Dùng hệ thống cooldown có sẵn của CombatController
        if (IsSkillOnCooldown(dashSkillData))
        {
            return; // Skill đang hồi, không làm gì cả
        }
        
        // Đặt skill vào thời gian hồi chiêu
        skillCooldowns[dashSkillData] = Time.time + dashSkillData.cooldown;
        
        // Ra lệnh cho PlayerMovement thực hiện hành động
        movement.PerformDash(dashSkillData);
    }
    public void AnimationEvent_ApplyHealEffect()
    {
        if (currentSkill != null && currentSkill.healAmount > 0 && healthSystem != null)
        {
            healthSystem.Heal(currentSkill.healAmount);
            Debug.Log($"<color=green>Player đã hồi {currentSkill.healAmount} máu!</color>");
            // Bạn có thể thêm hiệu ứng hồi máu ở đây
        }
    }
    public void SetRuntimeSkills(Dictionary<SkillData, SkillData> runtimeSkills)
    {
        Debug.Log("PlayerCombat nhận và áp dụng các kỹ năng đã nâng cấp.");
        
        // Duyệt qua tất cả các kỹ năng gốc và tìm phiên bản runtime tương ứng
        foreach (var baseSkillSO in baseSkills)
        {
            if (runtimeSkills.TryGetValue(baseSkillSO, out SkillData upgradedSkill))
            {
                // Gán phiên bản đã nâng cấp vào các biến kỹ năng tương ứng
                // Dựa vào tên file asset của SkillData gốc
                switch (baseSkillSO.name)
                {
                    case "GroundLightAttack1_Data": // Tên file asset của bạn
                        groundLightAttack1 = upgradedSkill;
                        break;
                    case "GroundLightAttack2_Data":
                        groundLightAttack2 = upgradedSkill;
                        break;
                    case "GroundComboFinisher_Data":
                        groundComboFinisher = upgradedSkill;
                        break;
                    case "AirLightAttack_Data":
                        airLightAttack = upgradedSkill;
                        break;
                    case "GroundHeavyAttack_Data":
                        groundHeavyAttack = upgradedSkill;
                        break;
                    case "AirHeavyAttack_Data":
                        airHeavyAttack = upgradedSkill;
                        break;
                    case "LightCut_Data":
                        projectileSkill = upgradedSkill;
                        break;
                    case "Heal_Data":
                        healSkill = upgradedSkill;
                        break;
                    case "AttackBuff_Data":
                        buffSkill = upgradedSkill;
                        break;
                    case "HolySlash_Data":
                        holySlashSkill = upgradedSkill;
                        break;
                }
            }
        }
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
        ExecuteSkill(projectileSkill);
        HandleSpecialSkillEffects(projectileSkill);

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
            projectile.owner = this.gameObject;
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
        if (!PlayerInputManager.isInputEnabled || IsDead || isAttacking) return;
        
        if (movement.isGrounded)
        {
            PerformGroundLightCombo();
        }
        else
        {
            ExecuteSkill(airLightAttack);
            HandleSpecialSkillEffects(airLightAttack);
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
    
    
    private void HandleSpecialSkillEffects(SkillData skill)
    {
        if (skill == null) return;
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
            // Bây giờ ExecuteSkill là hàm của CombatController, đã có sẵn logic cooldown
            base.ExecuteSkill(skillToUse); 
            // Gọi thêm hàm xử lý hiệu ứng đặc biệt của Player
            HandleSpecialSkillEffects(skillToUse);
        }
    }
    //protected override void ExecuteSkill(SkillData skill)
    //{
    //    isAttacking = true; // <-- BẬT CỜ LÊN
    //}


    #region Animation Events

    // ✨ EVENT MỚI: Được gọi giữa animation để cho phép combo tiếp theo
    // Tên cũ là AnimationEvent_AttackFinished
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
        if (RunManager.Instance != null)
        {
            // Gọi hàm EndRun và truyền vào "false" để báo hiệu đây là một thất bại
            RunManager.Instance.EndRun(false); 
        }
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