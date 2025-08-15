// File: AttackHitbox.cs (Phiên bản "Thông minh")
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class AttackHitbox : MonoBehaviour
{
    // "Bộ não" hay "chủ nhân" của hitbox này
    private IAttackResponder attackResponder;

    private void Awake()
    {
        // Tự động tìm "chủ nhân" của nó ở cấp cha
        attackResponder = GetComponentInParent<IAttackResponder>();
        if (attackResponder != null)
        {
            MonoBehaviour mb = attackResponder as MonoBehaviour;
        }
        else
        {
            Debug.LogError("Hitbox không tìm thấy component IAttackResponder (PlayerCombat/EnemyBase) ở đối tượng cha!", this.gameObject);
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        // Nếu không có chủ nhân thì không làm gì cả
        if (attackResponder == null)
        {
            return;
        }

        Debug.Log($"<color=cyan>[HITBOX DEBUG]</color> Hitbox của '{attackResponder}' va chạm với '{other.name}' (Tag: {other.tag})");

        Hurtbox hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox != null)
        {
            Debug.Log($"<color=green>[HITBOX DEBUG]</color> Đã tìm thấy Hurtbox! Báo cáo cho chủ nhân.");
            attackResponder.OnHitboxCollision(hurtbox);
        }
        else
        {
            Debug.LogWarning($"[HITBOX DEBUG] Đối tượng '{other.name}' không có component Hurtbox.");
        }
    }

    public void SetActive(bool active)
    {
        if (active)
        {
            // Màu xanh lá cho lệnh BẬT
            Debug.LogWarning($"<color=lime>!!! LỆNH BẬT HITBOX !!! được thực thi trên '{this.gameObject.name}'</color>", this.gameObject);
        }
        else
        {
            // Màu đỏ cho lệnh TẮT
            Debug.LogWarning($"<color=red>--- LỆNH TẮT HITBOX --- được thực thi trên '{this.gameObject.name}'</color>", this.gameObject);
        }        GetComponent<Collider2D>().enabled = active;
    }
}