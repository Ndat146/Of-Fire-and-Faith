using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthBarUI : MonoBehaviour
{
    // Kéo Slider UI của Player vào đây trong Inspector
    [SerializeField] private Slider healthSlider;
    // (Tùy chọn) Kéo Text để hiển thị số máu dạng "100/100"
    [SerializeField] private TextMeshProUGUI healthText;

    // File: PlayerHealthBarUI.cs
    void Start()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj == null)
        {
            Debug.LogError("PlayerHealthBarUI: Không tìm thấy đối tượng có tag 'Player'!");
            return;
        }

        // --- BẮT ĐẦU ĐOẠN CODE DEBUG MỚI ---
        Debug.Log($"--- Bắt đầu kiểm tra tất cả component trên đối tượng '{playerObj.name}' ---", playerObj);
        foreach (Component comp in playerObj.GetComponents<Component>())
        {
            Debug.Log("Tìm thấy component: " + comp.GetType().Name, playerObj);
        }
        Debug.Log("--- Kết thúc kiểm tra ---", playerObj);
        // --- KẾT THÚC ĐOẠN CODE DEBUG MỚI ---
    
        HealthSystem playerHealthSystem = playerObj.GetComponent<HealthSystem>();
        if (playerHealthSystem == null)
        {
            Debug.LogError("PlayerHealthBarUI: Vẫn không thể GetComponent<HealthSystem>!", playerObj);
            return;
        }

        playerHealthSystem.OnHealthChanged += UpdateHealthUI;
        UpdateHealthUI(playerHealthSystem.currentHealth, playerHealthSystem.GetMaxHealth());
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