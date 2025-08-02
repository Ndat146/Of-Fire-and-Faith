using UnityEngine;

// Yêu cầu phải có Collider2D để hoạt động
[RequireComponent(typeof(Collider2D))]
public class Hurtbox : MonoBehaviour
{
    [Tooltip("Tham chiếu đến HealthSystem của chủ nhân (Player hoặc Enemy)")]
    public HealthSystem healthSystem;

    private void Awake()
    {
        // Tự động đặt Collider này thành Trigger để đảm bảo nó không gây va chạm vật lý
        GetComponent<Collider2D>().isTrigger = true;
    }
}