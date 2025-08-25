using UnityEngine;
using System;

public class HealthSystem : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 100;
    public int currentHealth { get; private set; }
    public bool isDead { get; private set; } = false;
    public event Action<int, int> OnHealthChanged;
    public event Action OnDeath;
    private CombatController combatController;
    public event Action OnTakeDamageFeedback;

    public int expReward = 20; // EXP khi giết enemy
    private bool suppressPopup = false;

    public int GetMaxHealth()
    {
        return maxHealth;
    }
    public void Initialize(int initialMaxHealth)
    {
        maxHealth = initialMaxHealth;
        currentHealth = maxHealth;
        // Phát tín hiệu lần đầu để UI cập nhật giá trị ban đầu
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private void Awake()
    {
        if (currentHealth == 0)
        {
            currentHealth = maxHealth;
        }
        combatController = GetComponent<CombatController>();
    }

    public void TakeDamage(int damage)
    {
       
        if (isDead) return;

        // ✨ DEBUG: Ghi nhận việc hàm TakeDamage được gọi
        Debug.Log($"<color=red>[HealthSystem] Đối tượng '{gameObject.name}' nhận {damage} sát thương. Máu trước đó: {currentHealth}</color>");
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        currentHealth = Mathf.Max(0, currentHealth - damage);
        
        // ✨ DEBUG: Ghi nhận việc chuẩn bị phát tín hiệu
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        OnTakeDamageFeedback?.Invoke();

        if (!suppressPopup)
        {
            Popup.Create(damage, transform.position, transform, PopupType.Damage);
        }
        if (currentHealth > 0 && combatController != null)
        {
            combatController.EnterHurtState();
        }
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    public void TakeDamageSilent(int damage)
    {
        suppressPopup = true;
        TakeDamage(damage);
        suppressPopup = false;
    }

    public void HealSilent(int amount)
    {
        suppressPopup = true;
        Heal(amount);
        suppressPopup = false;
    }


    private void Die()
    {
        if (isDead) return;
        isDead = true;
        OnDeath?.Invoke();

        // Tìm Player và cộng EXP
        PlayerExperience playerExp = FindObjectOfType<PlayerExperience>();
        if (playerExp != null)
        {
            playerExp.AddExperience(expReward);
        }

        // Destroy(gameObject); // Xóa enemy
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        if (!suppressPopup)
        {
            Popup.Create(amount, transform.position, transform, PopupType.Heal);
        }
    }
}