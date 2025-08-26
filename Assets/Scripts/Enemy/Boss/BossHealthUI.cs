using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Canvas))]
public class BossHealthUI : MonoBehaviour
{
    [Tooltip("Slider là con của GameObject này. Sẽ được tự động tìm nếu để trống.")]
    [SerializeField] private Slider healthSlider;

    private Canvas healthBarCanvas;

    void Awake()
    {
        healthBarCanvas = GetComponent<Canvas>();

        // Tự động tìm Slider nếu chưa có
        if (healthSlider == null)
        {
            healthSlider = GetComponentInChildren<Slider>();
        }

        if (healthSlider == null)
        {
            Debug.LogError("Không tìm thấy Slider nào là con của " + gameObject.name, this.gameObject);
            return;
        }

        // Đảm bảo Canvas đang ở chế độ Screen Space - Overlay
        healthBarCanvas.renderMode = RenderMode.ScreenSpaceOverlay;

        // Tìm HealthSystem trong game
        HealthSystem healthSystem = Object.FindFirstObjectByType<HealthSystem>();
        if (healthSystem != null)
        {
            Debug.Log($"<color=cyan>[UI] Thanh máu của boss đã đăng ký sự kiện OnHealthChanged.</color>");
            healthSystem.OnHealthChanged += UpdateHealth;
            UpdateHealth(healthSystem.currentHealth, healthSystem.GetMaxHealth());
        }
        else
        {
            Debug.LogError("Không tìm thấy HealthSystem trong game!", this.gameObject);
            gameObject.SetActive(false);
        }
    }

    private void UpdateHealth(int currentHealth, int maxHealth)
    {
        Debug.Log($"<color=cyan>[UI] Cập nhật thanh máu: {currentHealth}/{maxHealth}</color>");
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
    }

    
}
