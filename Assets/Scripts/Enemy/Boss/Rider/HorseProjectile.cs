using UnityEngine;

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
    }

    public void Launch(Vector2 direction, IAttackResponder shooter)
    {
        owner = shooter;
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
            gameObject.SetActive(false);
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        var hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox == null || hurtbox.healthSystem == null) return;

        // Check nếu owner hợp lệ rồi mới so sánh
        if (owner != null && hurtbox.healthSystem.gameObject != (owner as MonoBehaviour).gameObject)
        {
            owner.OnHitboxCollision(hurtbox);
            gameObject.SetActive(false);
        }

        if (owner == null)
        {
            Debug.LogWarning("⚠️ HorseProjectile: owner is NULL!");
            return;
        }
    }
    void OnEnable()
    {
        // 👇 Gắn lại parent là ObjectPoolManager (nếu cần)
        if (transform.parent != ObjectPool.Instance.transform)
        {
            transform.SetParent(ObjectPool.Instance.transform);
        }
    }
}
