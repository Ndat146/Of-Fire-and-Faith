using UnityEngine;
using System; // Cần thiết để sử dụng Action

public class HealthSystem : MonoBehaviour, IDamageable
{
    [Header("Health Settings")]
    [SerializeField] private int maxHealth = 100;
    public int currentHealth { get; private set; }

    // Event này sẽ được kích hoạt khi đối tượng chết
    // Các script khác (như PlayerCombat, EnemyAI) có thể "lắng nghe" event này
    public event Action OnDeath;

    private void Awake()
    {
        currentHealth = maxHealth;
    }

    // Implement hàm từ interface IDamageable
    public void TakeDamage(int damage)
    {
        // Đảm bảo máu không bao giờ âm
        currentHealth = Mathf.Max(0, currentHealth - damage);
        Debug.Log(gameObject.name + " took " + damage + " damage. Current health: " + currentHealth);

        // TODO: Thêm logic nháy đỏ hoặc âm thanh nhận sát thương ở đây

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        Debug.Log(gameObject.name + " has died.");
        // Kích hoạt event OnDeath. Bất kỳ script nào đã đăng ký sẽ nhận được thông báo.
        OnDeath?.Invoke();
    }

    // Hàm này dùng để hồi máu (nếu cần)
    public void Heal(int amount)
    {
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
    }
}