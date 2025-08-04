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
            //Debug.LogWarning($"Đã tìm thấy IAttackResponder trên: {mb.gameObject.name}");
            Debug.LogWarning($"[AttackHitbox] Đã tìm thấy IAttackResponder: {attackResponder} trên object: {((MonoBehaviour)attackResponder).gameObject.name}");

        }
        else
        {
            Debug.LogError("Hitbox không tìm thấy component IAttackResponder (PlayerCombat/EnemyBase) ở đối tượng cha!", this.gameObject);
        }
    }


    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"AttackHitbox detected collision with {other.name}");
        // Nếu không có chủ nhân thì không làm gì cả
        if (attackResponder == null)
        {
            Debug.LogWarning("[AttackHitbox] Không có attackResponder!");
            return;
        }

        Debug.LogWarning($"[AttackHitbox] attackResponder là: {attackResponder} trên object: {((MonoBehaviour)attackResponder).gameObject.name}");

        Hurtbox hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox != null)
        {
            // Báo cáo lại cho chủ nhân rằng đã đánh trúng một hurtbox
            attackResponder.OnHitboxCollision(hurtbox);
            Debug.LogWarning($"Đã đánh trúng hurt box của: {hurtbox.healthSystem.gameObject.name}");
        }
    }

    public void SetActive(bool active)
    {
        GetComponent<Collider2D>().enabled = active;
    }
}