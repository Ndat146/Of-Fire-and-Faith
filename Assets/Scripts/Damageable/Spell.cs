// File: LightningBolt.cs
using UnityEngine;

public class Spell : MonoBehaviour
{
    public int damage;
    private bool hasDamaged = false;
    private Collider2D damageCollider;
    private void Awake()
    {
        damageCollider = GetComponent<Collider2D>();
        
        // ✨ QUAN TRỌNG: VÔ HIỆU HÓA VÙNG SÁT THƯƠNG NGAY TỪ ĐẦU
        if (damageCollider != null)
        {
            damageCollider.enabled = false;
        }
    }
    public void ActivateDamage()
    {
        Debug.Log("Vùng sát thương của tia sét BẬT!");
        if (damageCollider != null)
        {
            damageCollider.enabled = true;
        }
    }
    
    // ✨ (Tùy chọn nhưng nên có) HÀM NÀY ĐỂ TẮT SÁT THƯƠNG SAU KHI ĐÁNH
    public void DeactivateDamage()
    {
        Debug.Log("Vùng sát thương của tia sét TẮT!");
        if (damageCollider != null)
        {
            damageCollider.enabled = false;
        }
    }
    // Hàm này sẽ được gọi khi có đối tượng khác đi vào Trigger
    private void OnTriggerEnter2D(Collider2D other)
    {
        // Nếu đã gây sát thương rồi thì không làm gì cả
        if (hasDamaged) return;

        // Kiểm tra xem có phải là Hurtbox của Player không
        Hurtbox hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox != null && hurtbox.gameObject.CompareTag("Player")) // Hoặc tag của Player
        {
            Debug.Log($"Tia sét đánh trúng Player, gây {damage} sát thương!");
            hurtbox.healthSystem.TakeDamage(damage);
            hasDamaged = true; // Đánh dấu là đã gây sát thương
        }
    }

    // ✨ HÀM NÀY SẼ ĐƯỢC GỌI BẰNG ANIMATION EVENT
    // Nó sẽ tự hủy đối tượng tia sét sau khi animation chạy xong.
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}