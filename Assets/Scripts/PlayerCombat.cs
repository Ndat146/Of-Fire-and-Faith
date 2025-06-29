using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class PlayerCombat : MonoBehaviour, IDamageable
{
    [Header("Health System")]
    public int maxHealth = 100;
    public int currentHealth;
    [Tooltip("Thanh Slider chính hiển thị máu hiện tại.")]
    public Slider healthSlider; 
    [Tooltip("Thanh Slider nền, hiển thị lượng máu vừa mất.")]
    public Slider delayedHealthSlider; 
    [Tooltip("Tốc độ thanh máu trễ đuổi kịp thanh máu chính.")]
    public float healthChangeSpeed = 0.5f;

    [Header("Damage Effect")]
    public float invincibilityTime = 1f;
    [Tooltip("Màu nhân vật nháy sang khi trúng đòn.")]
    public Color flashColor = Color.white;
    private bool isInvincible = false;
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Coroutine delayedHealthCoroutine;

    [Header("Combat Settings")]
    public GameObject hitbox; 
    public int lightAttackDamage = 10;
    public int heavyAttackDamage = 25;
    private int currentDamage;

    [Header("Tap vs Hold Attack")]
    public float holdThreshold = 0.3f;
    private float holdTimer = 0f;
    private bool isHoldingAttack = false;
    private bool heavyAttackTriggered = false;
    
    private Animator anim;
    private PlayerMovement movement; 
    private bool canAirAttack = true; 
    
    void Awake()
    {
        anim = GetComponent<Animator>();
        movement = GetComponent<PlayerMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer.color;

        currentHealth = maxHealth;
        // Cài đặt các thanh máu
        if(healthSlider) 
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = maxHealth;
        }
        if(delayedHealthSlider)
        {
            delayedHealthSlider.maxValue = maxHealth;
            delayedHealthSlider.value = maxHealth;
        }
        
        hitbox.SetActive(false);
    }

    void Update()
    {
        if (isHoldingAttack)
        {
            holdTimer += Time.deltaTime;
            if (holdTimer >= holdThreshold && !heavyAttackTriggered)
            {
                heavyAttackTriggered = true;
                PerformHeavyAttack();
            }
        }
    }

    // ===== HỆ THỐNG NHẬN SÁT THƯƠNG =====
    public void TakeDamage(int damage)
    {
        if (isInvincible) return;

        currentHealth = Mathf.Max(0, currentHealth - damage);
        
        // Cập nhật thanh máu chính ngay lập tức
        if (healthSlider) healthSlider.value = currentHealth;

        // Bắt đầu hiệu ứng nháy trắng và bất tử
        StartCoroutine(InvincibilityFlashCoroutine());
        
        // Bắt đầu hiệu ứng thanh máu trễ
        if (delayedHealthCoroutine != null) StopCoroutine(delayedHealthCoroutine);
        delayedHealthCoroutine = StartCoroutine(DelayedHealthBarUpdateCoroutine());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private IEnumerator InvincibilityFlashCoroutine()
    {
        isInvincible = true;
        float flashDuration = invincibilityTime / 6; // Chia nhỏ thời gian để nháy 3 lần
        for (int i = 0; i < 3; i++)
        {
            spriteRenderer.color = flashColor;
            yield return new WaitForSeconds(flashDuration);
            spriteRenderer.color = originalColor;
            yield return new WaitForSeconds(flashDuration);
        }
        isInvincible = false;
    }
    
    private IEnumerator DelayedHealthBarUpdateCoroutine()
    {
        // Chờ một chút trước khi thanh máu trễ bắt đầu chạy
        yield return new WaitForSeconds(0.5f);

        float elapsedTime = 0f;
        float startValue = delayedHealthSlider.value;
        
        while(elapsedTime < healthChangeSpeed)
        {
            elapsedTime += Time.deltaTime;
            delayedHealthSlider.value = Mathf.Lerp(startValue, currentHealth, elapsedTime / healthChangeSpeed);
            yield return null;
        }
        // Đảm bảo giá trị cuối cùng chính xác
        delayedHealthSlider.value = currentHealth;
    }

    private void Die()
    {
        anim.SetTrigger("Death");
        movement.LockMovement(true);
        this.enabled = false;
        Debug.Log("Player Died!");
    }

    // ===== HỆ THỐNG GÂY SÁT THƯƠNG & INPUT (Giữ nguyên) =====
    public void OnAttackButtonDown()
    {
        isHoldingAttack = true;
        holdTimer = 0f;
        heavyAttackTriggered = false;
    }

    public void OnAttackButtonUp()
    {
        isHoldingAttack = false;
        if (holdTimer < holdThreshold)
        {
            PerformLightAttack();
        }
    }
    
    private void PerformLightAttack()
    {
        if (movement.isGrounded || canAirAttack)
        {
            currentDamage = lightAttackDamage;
            anim.SetTrigger("LightAttack");
            if (!movement.isGrounded) canAirAttack = false;
        }
    }

    private void PerformHeavyAttack()
    {
        if (movement.isGrounded || canAirAttack)
        {
            currentDamage = heavyAttackDamage;
            anim.SetTrigger("HeavyAttack");
            if (!movement.isGrounded) canAirAttack = false;
        }
    }
    
    public void ResetAirAttack()
    {
        canAirAttack = true;
    }
    
    public void EnableHitbox()
    {
        hitbox.SetActive(true);
        HitboxController controller = hitbox.GetComponent<HitboxController>();
        if (controller != null) controller.damage = currentDamage;
    }

    public void DisableHitbox()
    {
        hitbox.SetActive(false);
    }
}