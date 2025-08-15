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

        // ✨ THÊM DÒNG KIỂM TRA NÀY VÀO AWAKE
        if (combatController == null)
        {
            Debug.LogError("--- LỖI NGHIÊM TRỌNG: HealthSystem không tìm thấy CombatController trên cùng GameObject! ---", this.gameObject);
        }
    }

    public void TakeDamage(int damage)
    {
        //Debug.LogError($"---!!! HEALTH SYSTEM !!!--- Đối tượng '{this.gameObject.name}' vừa nhận {damage} sát thương.", this.gameObject);
        Debug.Log($"<color=orange>TakeDamage được gọi, mất {damage} máu. combatController có null không? -> {combatController == null}</color>");
        Debug.Log($"<color=green>[HEALTH SYSTEM]</color> Đối tượng {gameObject.name} đã nhận {damage} sát thương!");
        if (isDead) return;

        // ✨ DEBUG: Ghi nhận việc hàm TakeDamage được gọi
        Debug.Log($"<color=red>[HealthSystem] Đối tượng '{gameObject.name}' nhận {damage} sát thương. Máu trước đó: {currentHealth}</color>");

        currentHealth = Mathf.Max(0, currentHealth - damage);
        
        // ✨ DEBUG: Ghi nhận việc chuẩn bị phát tín hiệu
        Debug.Log($"[HealthSystem] Máu sau khi nhận sát thương: {currentHealth}. Chuẩn bị phát sự kiện OnHealthChanged.");
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth > 0 && combatController != null)
        {
            combatController.EnterHurtState();
        }
        
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;
        OnDeath?.Invoke();
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }
}