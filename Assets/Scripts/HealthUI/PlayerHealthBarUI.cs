using TMPro;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PlayerHealthBarUI : MonoBehaviour
{
    // Kéo Slider UI của Player vào đây trong Inspector
    [SerializeField] private Slider healthSlider;
    // (Tùy chọn) Kéo Text để hiển thị số máu dạng "100/100"
    [Tooltip("(Tùy chọn) Kéo Text để hiển thị số máu")]
    [SerializeField] private TextMeshProUGUI healthText;

    [Header("Animation Settings")]
    [Tooltip("Thời gian chờ trước khi thanh máu trễ bắt đầu tụt")]
    [SerializeField] private float delayDuration = 0.25f;

    [Tooltip("Thời gian để thanh máu trễ tụt xuống bằng thanh máu chính")]
    [SerializeField] private float animationDuration = 0.5f;
    [SerializeField] private Slider delayedHealthSlider;
    private Sequence delayedHealthSequence;

    // File: PlayerHealthBarUI.cs
    void Start()
    {
        // Bước 1: Tìm đối tượng Player bằng tag
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

        // Bước 2: Kiểm tra xem có tìm thấy Player không. Nếu không, báo lỗi và dừng lại.
        if (playerObj == null)
        {
            Debug.LogError("PlayerHealthBarUI: Không tìm thấy đối tượng nào có tag 'Player' trong Scene!");
            return; // Dừng hàm Start() tại đây
        }

        // (Tùy chọn) Đoạn code debug này sẽ chỉ chạy trong Unity Editor và không có trong bản build cuối cùng.
#if UNITY_EDITOR
        Debug.Log($"--- Bắt đầu kiểm tra component trên đối tượng '{playerObj.name}' ---", playerObj);
        foreach (Component comp in playerObj.GetComponents<Component>())
        {
            Debug.Log("Tìm thấy component: " + comp.GetType().Name, playerObj);
        }
        Debug.Log("--- Kết thúc kiểm tra ---", playerObj);
#endif

        // Bước 3: Lấy component HealthSystem từ Player (chỉ một lần)
        HealthSystem playerHealthSystem = playerObj.GetComponent<HealthSystem>();

        // Bước 4: Kiểm tra xem có HealthSystem không. Nếu không, báo lỗi và dừng lại.
        if (playerHealthSystem == null)
        {
            Debug.LogError($"PlayerHealthBarUI: Đối tượng '{playerObj.name}' có tag 'Player' nhưng thiếu component HealthSystem!", playerObj);
            return; // Dừng hàm Start() tại đây
        }

        // Bước 5: Nếu mọi thứ đều ổn, đăng ký sự kiện và cập nhật UI lần đầu
        playerHealthSystem.OnHealthChanged += UpdateHealthUI;
        InitializeHealthUI(playerHealthSystem.currentHealth, playerHealthSystem.GetMaxHealth());

        Debug.Log("PlayerHealthBarUI đã kết nối thành công với HealthSystem của Player.");
    }
    private void InitializeHealthUI(int currentHealth, int maxHealth)
    {
        // <<< PHẦN SỬA LỖI BẮT ĐẦU TỪ ĐÂY >>>
        if (healthSlider != null)
        {
            // Thiết lập giá trị tối đa cho thanh máu chính
            healthSlider.maxValue = maxHealth;
            // Gán giá trị máu hiện tại
            healthSlider.value = currentHealth;
        }

        if (delayedHealthSlider != null)
        {
            // Thiết lập giá trị tối đa cho thanh máu trễ
            delayedHealthSlider.maxValue = maxHealth;
            // Gán giá trị máu hiện tại
            delayedHealthSlider.value = currentHealth;
        }

        if (healthText != null)
        {
            healthText.text = $"{currentHealth} / {maxHealth}";
        }
    }
    private void UpdateHealthUI(int currentHealth, int maxHealth)
    {
        // 1. CẬP NHẬT THANH MÁU CHÍNH NGAY LẬP TỨC
        if (healthSlider != null)
        {
            // Gán trực tiếp giá trị máu hiện tại, KHÔNG chia phần trăm
            healthSlider.value = currentHealth;
        }

        // Cập nhật text (nếu có)
        if (healthText != null)
        {
            healthText.text = $"{currentHealth} / {maxHealth}";
        }

        // 2. TẠO ANIMATION CHO THANH MÁU TRỄ
        if (delayedHealthSlider != null)
        {
            delayedHealthSequence?.Kill();
            delayedHealthSequence = DOTween.Sequence();
            delayedHealthSequence.AppendInterval(delayDuration);
            // Animation đến giá trị máu hiện tại, KHÔNG chia phần trăm
            delayedHealthSequence.Append(delayedHealthSlider.DOValue(currentHealth, animationDuration));
        }
    }
}
