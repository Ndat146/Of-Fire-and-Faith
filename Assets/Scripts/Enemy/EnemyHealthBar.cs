using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))] // Đảm bảo luôn có component Slider
public class EnemyHealthBar : MonoBehaviour
{
    private HealthSystem healthSystem;
    private Slider healthSlider;

    // Dùng cho việc di chuyển theo enemy
    private Transform targetTransform;
    private Vector3 offset = new Vector3(0, 1.2f, 0); // Khoảng cách trên đầu

    void Awake()
    {
        healthSlider = GetComponent<Slider>();
    }

    // Hàm này sẽ được gọi từ Enemy để thiết lập
    public void Initialize(HealthSystem ownerHealthSystem)
    {
        this.healthSystem = ownerHealthSystem;
        this.targetTransform = ownerHealthSystem.transform; // Lấy transform của enemy

        // Đăng ký lắng nghe sự kiện
        healthSystem.OnHealthChanged += UpdateHealthBar;

        // Cập nhật giá trị lần đầu
        UpdateHealthBar(healthSystem.currentHealth, (int)ownerHealthSystem.GetComponent<EnemyBase>().monsterData.health); // Cần lấy maxHealth từ data
    }

    private void OnDestroy()
    {
        // Hủy đăng ký để tránh lỗi
        if (healthSystem != null)
        {
            healthSystem.OnHealthChanged -= UpdateHealthBar;
        }
    }

    private void UpdateHealthBar(int currentHealth, int maxHealth)
    {
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
    }

    void LateUpdate()
    {
        if (targetTransform != null)
        {
            transform.position = Camera.main.WorldToScreenPoint(targetTransform.position + offset);
        }
    }
}