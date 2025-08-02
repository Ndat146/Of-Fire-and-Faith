// File: Bullet.cs (Phiên bản nâng cấp)
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Bullet : MonoBehaviour
{
    [Tooltip("Tốc độ của đạn")]
    public float speed = 15f;

    [Tooltip("Thời gian tồn tại của đạn (giây)")]
    public float lifeTime = 5f;

    // Tham chiếu đến "chủ nhân" đã bắn ra viên đạn
    private IAttackResponder owner;

    private Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        GetComponent<Collider2D>().isTrigger = true;
    }

    void Start()
    {
        // Tự hủy sau một khoảng thời gian để dọn dẹp scene
        Destroy(gameObject, lifeTime);
    }

    /// <summary>
    /// Hàm khởi tạo, được gọi bởi BossController ngay sau khi tạo ra đạn.
    /// </summary>
    /// <param name="shotDirection">Hướng bắn</param>
    /// <param name="shooter">Người đã bắn (BossController)</param>
    public void Fire(Vector2 shotDirection, IAttackResponder shooter)
    {
        this.owner = shooter;
        rb.linearVelocity = shotDirection.normalized * speed;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Nếu không có chủ nhân hoặc chưa được Fire(), không làm gì cả
        if (owner == null)

        {
            return;
        }
        // Lấy Hurtbox của đối tượng va chạm
        Hurtbox hurtbox = other.GetComponent<Hurtbox>();

        // Chuyển IAttackResponder về MonoBehaviour để có thể lấy gameObject của chủ nhân
        MonoBehaviour ownerMono = owner as MonoBehaviour;

        // Nếu va phải một hurtbox VÀ đó không phải là hurtbox của chính người bắn
        if (hurtbox != null && hurtbox.healthSystem.gameObject != ownerMono.gameObject)
        {
            // Báo cáo va chạm về cho chủ nhân (BossController) để tính sát thương
            owner.OnHitboxCollision(hurtbox);

            // Hủy viên đạn ngay khi trúng mục tiêu hợp lệ
            Destroy(gameObject);
        }
    }
}