// File: Projectile.cs
using UnityEngine;

public class Projectile : MonoBehaviour
{
    public float speed;
    public int damage;
    public float knockbackForce;

    private void Start()
    {
        // Hủy kiếm khí sau 3 giây nếu không va vào đâu
        Destroy(gameObject, 3f);
    }

    private void Update()
    {
        // Di chuyển kiếm khí theo hướng nó đang quay mặt
        transform.Translate(Vector2.right * speed * Time.deltaTime);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        // Chỉ gây sát thương lên đối tượng có tag "Enemy"
        if (other.CompareTag("Enemy"))
        {
            HealthSystem health = other.GetComponentInParent<HealthSystem>();
            if (health != null)
            {
                health.TakeDamage(damage);
            }

            Rigidbody2D targetRb = other.GetComponentInParent<Rigidbody2D>();
            if (targetRb != null && knockbackForce > 0)
            {
                Vector2 knockbackDirection = (targetRb.transform.position - transform.position).normalized;
                targetRb.AddForce(knockbackDirection * knockbackForce, ForceMode2D.Impulse);
            }

            // Hủy kiếm khí ngay sau khi va chạm
            Destroy(gameObject);
        }
    }
}