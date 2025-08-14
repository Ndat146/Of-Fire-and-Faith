using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class HorseProjectile : MonoBehaviour
{
    public float speed = 8f;
    public float lifeTime = 5f;

    private IAttackResponder owner;
    private Rigidbody2D rb;
    private float timer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnEnable()
    {
        timer = 0f;
        rb.linearVelocity = Vector2.zero;
        GetComponent<Collider2D>().enabled = true;

        // 👉 Set parent về ObjectPool (nếu cần tổ chức hierarchy)
        if (transform.parent != ObjectPool.Instance.transform)
        {
            transform.SetParent(ObjectPool.Instance.transform);
        }
    }

    public void Launch(Vector2 direction, IAttackResponder shooter)
    {
        owner = shooter;
        Debug.Log($"✅ Launch() called! Owner = {owner}");
        if (shooter == null)
        {
            Debug.Log("[HorseProjectile] Đang chạy mà không có owner (không gây damage).");
        }

        Debug.Log($"🐎 Launch called! Owner = {owner}");
        rb.linearVelocity = direction.normalized * speed;
        timer = 0f;

        // 👉 Xoay mặt theo hướng chạy
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.flipX = direction.x < 0;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= lifeTime)
        {
            Deactivate();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("💥 OnTriggerEnter2D called");
        var hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox == null || hurtbox.healthSystem == null) return;

        var ownerMono = owner as MonoBehaviour;
        if (owner != null && hurtbox.healthSystem.gameObject == ownerMono.gameObject)
        {
            // Va chạm với chính chủ
            return;
        }

        if (owner != null)
        {
            owner.OnHitboxCollision(hurtbox);
            Deactivate();
        }
        else
        {
            Debug.LogWarning("⚠️ HorseProjectile: owner is NULL!");
        }
    }

    void Deactivate()
    {
        rb.linearVelocity = Vector2.zero;
        gameObject.SetActive(false);
    }
}
