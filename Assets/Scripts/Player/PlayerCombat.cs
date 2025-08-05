// File: PlayerCombat.cs

using System.Collections;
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

    // Components
    private PlayerMovement movement;

    // State
    private int comboCounter = 0;
    private bool isAttacking = false;
    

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
    }

    private void OnDisable()
    {
        PlayerInputManager.OnLightAttackPressed -= OnLightAttack;
        PlayerInputManager.OnHeavyAttackPressed -= OnHeavyAttack;
    }
    
    // ♻️ Sửa đổi OnHitboxCollision để chỉ gây sát thương lên "Enemy"
    public override void OnHitboxCollision(Hurtbox hurtbox)
    {
        if (hurtbox.healthSystem.gameObject.CompareTag("Enemy"))
        {
            base.OnHitboxCollision(hurtbox); // Gọi logic tính sát thương của lớp cha
        }
    }
    
    #region Input Handling
    // Gọi hàm này từ Input System khi bấm nút Đánh Thường
    public void OnLightAttack()
    {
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
        if (IsDead || skill == null) return;
        
        // Khóa input ngay khi bắt đầu tấn công
        isAttacking = true; 
        
        currentSkill = skill;
        anim.SetTrigger(skill.animationTrigger);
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