using UnityEngine;
using UnityEngine.UI;

// ✨ THAY ĐỔI 1: Xóa dòng [RequireComponent] ở đây. Chúng ta không cần nó nữa.
// [RequireComponent(typeof(Slider))] 
[RequireComponent(typeof(Canvas))]
public class SimpleEnemyHealthUI : MonoBehaviour
{
    // Trường này vẫn giữ nguyên, nhưng giờ nó chỉ mang tính tham khảo,
    // script sẽ tự tìm slider ở dưới.
    [Tooltip("Slider là con của GameObject này. Sẽ được tự động tìm nếu để trống.")]
    [SerializeField] private Slider healthSlider;

    private Transform mainCameraTransform;
    private Canvas healthBarCanvas;

    void Awake()
    {
        healthBarCanvas = GetComponent<Canvas>();
        
        // ✨ THAY ĐỔI 2: Thay đổi cách tìm Slider
        // Nếu healthSlider chưa được kéo vào Inspector, hãy tự tìm nó ở các con
        if (healthSlider == null)
        {
            healthSlider = GetComponentInChildren<Slider>();
        }

        // Kiểm tra lại lần nữa để chắc chắn
        if (healthSlider == null)
        {
            Debug.LogError("Không tìm thấy Slider nào là con của " + gameObject.name, this.gameObject);
            return;
        }

        // Tự động tìm và gán Event Camera nếu chưa có
        if (healthBarCanvas.worldCamera == null)
        {
            healthBarCanvas.worldCamera = Camera.main;
        }

        // Tự động tìm HealthSystem của đối tượng cha (kẻ thù)
        HealthSystem healthSystem = GetComponentInParent<HealthSystem>();
        if (healthSystem != null)
        {
            Debug.Log($"<color=cyan>[UI] Thanh máu của '{healthSystem.gameObject.name}' đã đăng ký sự kiện OnHealthChanged.</color>");
            healthSystem.OnHealthChanged += UpdateHealth;
            UpdateHealth(healthSystem.currentHealth, healthSystem.GetMaxHealth());
        }
        else
        {
            Debug.LogError("Không tìm thấy HealthSystem ở đối tượng cha!", this.gameObject);
            gameObject.SetActive(false);
        }
    }

    void Start()
    {
        if (Camera.main != null)
        {
            mainCameraTransform = Camera.main.transform;
        }
    }

    private void UpdateHealth(int currentHealth, int maxHealth)
    {
        Debug.Log($"<color=cyan>[UI] ĐÃ NHẬN ĐƯỢC SỰ KIỆN! Cập nhật thanh máu: {currentHealth}/{maxHealth}</color>");
        healthSlider.maxValue = maxHealth;
        healthSlider.value = currentHealth;
    }

    void LateUpdate()
    {
        if (mainCameraTransform != null)
        {
            transform.LookAt(transform.position + mainCameraTransform.rotation * Vector3.forward,
                mainCameraTransform.rotation * Vector3.up);
        }
    }
}