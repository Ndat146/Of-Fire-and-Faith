using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    // Kéo Slider UI của Player vào đây trong Inspector
    [SerializeField] private Slider healthSlider;
    // (Tùy chọn) Kéo Text để hiển thị số máu dạng "100/100"
    [SerializeField] private TextMeshProUGUI healthText;

    void Start()
    {
        // Bước 1: Tìm GameObject của Player trong Scene bằng Tag "Player"
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        if (playerObj == null)
        {
            Debug.LogError("PlayerHealthBarUI: Không tìm thấy đối tượng có tag 'Player' trong Scene!");
            // Vô hiệu hóa thanh máu nếu không tìm thấy người chơi
            if(healthSlider != null) healthSlider.gameObject.SetActive(false);
            return;
        }

        // Bước 2: Lấy component HealthSystem từ Player
        HealthSystem playerHealthSystem = playerObj.GetComponent<HealthSystem>();
        if (playerHealthSystem == null)
        {
            Debug.LogError("PlayerHealthBarUI: Đối tượng Player không có component HealthSystem!");
            if(healthSlider != null) healthSlider.gameObject.SetActive(false);
            return;
        }

        // Bước 3: Đăng ký lắng nghe sự kiện OnHealthChanged
        playerHealthSystem.OnHealthChanged += UpdateHealthUI;

        // Bước 4: Thiết lập giá trị ban đầu cho thanh máu
        int initialMaxHealth = playerHealthSystem.GetMaxHealth();
        UpdateHealthUI(playerHealthSystem.currentHealth, initialMaxHealth);
    }

    // Hàm này sẽ được gọi tự động mỗi khi máu của Player thay đổi
    private void UpdateHealthUI(int currentHealth, int maxHealth)
    {
        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (healthText != null)
        {
            healthText.text = $"{currentHealth} / {maxHealth}";
        }
    }
}