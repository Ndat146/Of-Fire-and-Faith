// File: Projectile.cs

using System.Collections.Generic;
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed;
    public int damage;
    public float knockbackForce;
    public float lifetime = 3f; // ✨ THÊM BIẾN NÀY
    public float knockbackAngle = 45f;
    public ProjectileBehaviour behaviour; // Biến để quyết định hành vi
    private Rigidbody2D rb;
    private List<Rigidbody2D> pushedEnemies = new List<Rigidbody2D>(); // Danh sách các kẻ địch đang bị đẩy

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    private void Start()
    {
        // Hủy kiếm khí sau 3 giây nếu không va vào đâu
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return; // Nếu không phải Enemy thì bỏ qua

        // Sử dụng switch để chọn hành vi dựa trên giá trị được truyền vào
        switch (behaviour)
        {
            // ===== TRƯỜNG HỢP 1: TÁC ĐỘNG TỨC THỜI (GIỐNG NHƯ CŨ) =====
            case ProjectileBehaviour.Impact:
                HandleImpact(other);
                Destroy(gameObject); // Hủy projectile ngay sau khi va chạm
                break;

            // ===== TRƯỜNG HỢP 2: ĐẨY ĐI THEO ĐƯỜNG BAY =====
            case ProjectileBehaviour.Push:
                HandlePush(other);
                // Không hủy projectile, để nó tiếp tục bay
                break;
        }
    }

    // Hàm xử lý va chạm kiểu Impact
    private void HandleImpact(Collider2D other)
    {
        other.GetComponentInParent<HealthSystem>()?.TakeDamage(damage);

        Rigidbody2D targetRb = other.GetComponentInParent<Rigidbody2D>();
        if (targetRb != null && knockbackForce > 0)
        {
            Vector2 horizontalDirection = (targetRb.transform.position.x > transform.position.x) ? Vector2.right : Vector2.left;
            Vector2 knockbackDirection = Quaternion.Euler(0, 0, knockbackAngle) * horizontalDirection;
            targetRb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
        }
    }

    // Hàm xử lý va chạm kiểu Push
    private void HandlePush(Collider2D other)
    {
        other.GetComponentInParent<HealthSystem>()?.TakeDamage(damage);

        Rigidbody2D targetRb = other.GetComponentInParent<Rigidbody2D>();
        if (targetRb != null && !pushedEnemies.Contains(targetRb))
        {
            // Gắn kẻ địch vào danh sách đang bị đẩy
            pushedEnemies.Add(targetRb);
            
            // Đồng bộ vận tốc của kẻ địch với vận tốc của projectile
            // Điều này sẽ làm cho kẻ địch bị "dính" và đẩy đi theo
            targetRb.linearVelocity = this.rb.linearVelocity;
        }
    }

    // Hàm này được gọi mỗi frame vật lý
    private void FixedUpdate()
    {
        // Nếu là hành vi Push, liên tục cập nhật vận tốc của các kẻ địch bị đẩy
        if (behaviour == ProjectileBehaviour.Push)
        {
            foreach (var enemyRb in pushedEnemies)
            {
                if (enemyRb != null)
                {
                    enemyRb.linearVelocity = this.rb.linearVelocity;
                }
            }
        }
    }

    // Tùy chọn: Xử lý khi projectile va vào tường
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Nếu va vào tường (layer "Ground") thì tự hủy
        if (collision.gameObject.CompareTag("Ground"))
        {
            Destroy(gameObject);
        }
    }
}