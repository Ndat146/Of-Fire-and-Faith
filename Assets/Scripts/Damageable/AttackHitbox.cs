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
        if (attackResponder == null)
        {
            Debug.LogError("Hitbox không tìm thấy component IAttackResponder (PlayerCombat/EnemyBase) ở đối tượng cha!", this.gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Nếu không có chủ nhân thì không làm gì cả
        if (attackResponder == null) return;

        Hurtbox hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox != null)
        {
            // Báo cáo lại cho chủ nhân rằng đã đánh trúng một hurtbox
            attackResponder.OnHitboxCollision(hurtbox);
        }
    }

    public void SetActive(bool active)
    {
        GetComponent<Collider2D>().enabled = active;
    }
}