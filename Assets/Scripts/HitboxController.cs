using UnityEngine;

// ===== SCRIPT CHO HITBOX ĐỂ GÂY SÁT THƯƠNG =====
public class HitboxController : MonoBehaviour
{
    public int damage;

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Tìm component IDamageable trên đối tượng va chạm
        IDamageable damageableObject = other.GetComponent<IDamageable>();
        if (damageableObject != null)
        {
            // Tránh việc tự gây sát thương cho bản thân
            if (other.CompareTag("Player")) return;
            
            damageableObject.TakeDamage(damage);
        }
    }
}
