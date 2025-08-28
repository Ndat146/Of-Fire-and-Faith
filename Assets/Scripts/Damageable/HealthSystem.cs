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

    private bool suppressPopup = false;

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public void Initialize(int initialMaxHealth)
    {
        maxHealth = initialMaxHealth;
        currentHealth = maxHealth;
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

    public void TakeDamage(int damage, GameObject attacker)
    {
        if (this.gameObject.CompareTag("Enemy") && attacker != null)
        {
            Vector3 spawnPosition = transform.position;
            Vector3 direction = (transform.position - attacker.transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            Quaternion rotation = Quaternion.Euler(0, 0, angle);
            ObjectPool.Instance.SpawnFromPool("EnemyHurtEffect", spawnPosition, rotation);
        }
        TakeDamage(damage);
    }

    public void TakeDamage(int damage)
    {
        if (isDead) return;

        Debug.Log($"<color=red>[HealthSystem] Đối tượng '{gameObject.name}' nhận {damage} sát thương. Máu trước đó: {currentHealth}</color>");
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
        currentHealth = Mathf.Max(0, currentHealth - damage);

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
        else if (currentHealth <= 0)
        {
            Die();
        }

    }

    private void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log($"<color=purple>[HealthSystem] Đối tượng '{gameObject.name}' đã chết.</color>");

        // Gọi sự kiện chết nếu có (các lớp khác có thể lắng nghe OnDeath để xử lý thêm)
        OnDeath?.Invoke();

        // Nếu có CombatController, gọi HandleDeath để xử lý logic chung
        if (combatController != null)
        {
            combatController.HandleDeath();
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

    // ✨ MỚI: Phương thức để tăng maxHealth mà không reset currentHealth
    public void SetMaxHealth(int newMaxHealth)
    {
        if (newMaxHealth > maxHealth)
        {
            maxHealth = newMaxHealth;
            OnHealthChanged?.Invoke(currentHealth, maxHealth); // Cập nhật UI mà không thay đổi currentHealth
            Debug.Log($"SetMaxHealth: Tăng maxHealth lên {maxHealth}, currentHealth vẫn là {currentHealth}");
        }
    }
}