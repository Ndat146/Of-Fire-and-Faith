using UnityEngine;
using System.Collections.Generic;

public class PlayerCombat : MonoBehaviour, IAttackResponder
{
    #region Components and Variables
    [Header("Components")]
    private Animator anim;
    private PlayerMovement movement;
    private HealthSystem healthSystem;
    private CharacterStats characterStats;

    [Header("Attack Data (Gán trong Inspector)")]
    [SerializeField] private AttackData groundLightAttack1Data;
    [SerializeField] private AttackData groundLightAttack2Data;
    [SerializeField] private AttackData airLightAttackData;
    [SerializeField] private AttackData groundHeavyAttackData;
    [SerializeField] private AttackData airHeavyAttackData;

    [Header("Attack Settings")]
    [SerializeField] private float holdThreshold = 0.3f;

    [Header("Hitboxes")]
    [Tooltip("Kéo các GameObject chứa script HitboxController vào đây")]
    [SerializeField] private AttackHitbox[] attackHitboxes; 
    [Header("Debug")]
    [SerializeField] private bool debugMode = true;

    // State Variables
    public bool isDead { get; private set; } = false;
    private int comboCounter = 0;
    private bool heavyAttackTriggered = false;
    private float holdTimer = 0f;
    private bool isHoldingAttack = false;
    #endregion

    #region Unity Lifecycle Methods
    void Awake()
    {
        if (debugMode)
        {
            Debug.Log($"Hitboxes count: {attackHitboxes?.Length ?? 0}");
            for (int i = 0; i < (attackHitboxes?.Length ?? 0); i++)
            {
                Debug.Log($"Hitbox {i}: {(attackHitboxes[i] != null ? attackHitboxes[i].name : "NULL")}");
            }
        }
        anim = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
        healthSystem = GetComponent<HealthSystem>();
        characterStats = GetComponent<CharacterStats>();

        DisableAllHitboxes();
    }
    
    public void OnHitboxCollision(Hurtbox hurtbox)
    {
        if (isDead) return;

        // ✨ THAY ĐỔI: Kiểm tra tag của GameObject chứa HealthSystem, tức là đối tượng gốc.
        if (hurtbox.healthSystem.gameObject.CompareTag("Enemy"))
        {
            AttackData currentAttackData = GetCurrentAttackData();
            if (currentAttackData == null) return;

            float calculatedDamage = characterStats.baseAttackDamage * currentAttackData.damageMultiplier;
            int finalDamage = Mathf.RoundToInt(calculatedDamage);
        
            hurtbox.healthSystem.TakeDamage(finalDamage);
            DisableAllHitboxes();
        }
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
        if (isDead || !this.enabled) return;

        // Xử lý giữ nút cho đòn đánh nặng
        if (isHoldingAttack)
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= holdThreshold && !heavyAttackTriggered)
            {
                heavyAttackTriggered = true;
                PerformHeavyAttack();
            }
        }
        // Cập nhật trạng thái trên không cho Animator
        anim.SetBool("IsGrounded", movement.isGrounded);
    }
    #endregion

    #region Input Handling
    public void OnAttackButtonDown()
    {
        if (isDead) return;
        isHoldingAttack = true;
        holdTimer = 0f;
        heavyAttackTriggered = false;
    }

    public void OnAttackButtonUp()
    {
        if (isDead) return;
        isHoldingAttack = false;
        if (!heavyAttackTriggered)
        {
            PerformLightAttack();
        }
    }
    #endregion

    #region Attack Logic
    private void PerformLightAttack()
    {
        if (!movement.isGrounded)
        {
            anim.SetInteger("AttackID", 3);
            anim.SetTrigger("LightAttack");
            return;
        }

        comboCounter++;
        if (comboCounter > 2) comboCounter = 1; 
        
        anim.SetInteger("AttackID", comboCounter); 
        anim.SetTrigger("LightAttack");
    }

    private void PerformHeavyAttack()
    {
        ResetCombo();
        int attackId = movement.isGrounded ? 4 : 5;
        anim.SetInteger("AttackID", attackId);
        anim.SetTrigger("HeavyAttack");
    }

    private AttackData GetCurrentAttackData()
    {
        int currentId = anim.GetInteger("AttackID");
        switch (currentId)
        {
            case 1: return groundLightAttack1Data;
            case 2: return groundLightAttack2Data;
            case 3: return airLightAttackData;
            case 4: return groundHeavyAttackData;
            case 5: return airHeavyAttackData;
            default:
                Debug.LogWarning("GetCurrentAttackData: Không tìm thấy AttackData cho AttackID " + currentId);
                return null;
        }
    }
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
        }        attackHitboxes[hitboxIndex].SetActive(true);
    }

    public void DisableAllHitboxes()
    {
        foreach (var hitbox in attackHitboxes)
        {
            if (hitbox != null) hitbox.SetActive(false);
        }
    }
    
    public void ResetCombo()
    {
        comboCounter = 0;
        anim.SetInteger("AttackID", 0);
    }
    #endregion

    #region Death Handling
    private void HandleDeath()
    {
        if (isDead) return;
        isDead = true;

        anim.SetTrigger("Death");
        movement.enabled = false;
        GetComponent<Collider2D>().enabled = false;
        GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Kinematic;
        GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
        this.enabled = false;
    }
    #endregion
}