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
        // ✨ DEBUG 1: KIỂM TRA XEM VA CHẠM CÓ ĐƯỢC GHI NHẬN KHÔNG?
        // Dòng này sẽ cho chúng ta biết tia sét đã va chạm với cái gì.
        Debug.Log($"<color=cyan>Tia sét đã va chạm với: {other.gameObject.name} (Tag: {other.tag})</color>");

        if (hasDamaged) return;

        // ✨ DEBUG 2: KIỂM TRA TAG
        // Chúng ta đang tìm kiếm tag "PlayerHurtbox". Hãy đảm bảo nó khớp 100%.
        if (other.CompareTag("PlayerHurtbox")) 
        {
            Debug.Log("<color=green>Đã tìm thấy đối tượng có tag 'PlayerHurtbox'!</color>");
            
            Hurtbox hurtbox = other.GetComponent<Hurtbox>();
            if (hurtbox != null)
            {
                Debug.Log("<color=green>Đã lấy được component Hurtbox!</color>");
                
                // Gây sát thương
                hurtbox.healthSystem.TakeDamage(damage);
                hasDamaged = true; 
                Debug.Log($"<color=red>ĐÃ GÂY {damage} SÁT THƯƠNG CHO PLAYER!</color>");
            }
            else
            {
                // ✨ DEBUG 3: NẾU KHÔNG TÌM THẤY SCRIPT HURTBOX
                Debug.LogError($"LỖI: Đối tượng '{other.gameObject.name}' có tag 'PlayerHurtbox' nhưng lại không có script Hurtbox.cs!", other.gameObject);
            }
        }
    }

    // ✨ HÀM NÀY SẼ ĐƯỢC GỌI BẰNG ANIMATION EVENT
    // Nó sẽ tự hủy đối tượng tia sét sau khi animation chạy xong.
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}