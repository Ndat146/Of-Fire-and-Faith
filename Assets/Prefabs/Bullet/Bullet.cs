using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(Collider2D))]
public class Bullet : MonoBehaviour
{
    [Tooltip("Tốc độ của đạn")]
    public float speed = 15f;

    [Tooltip("Thời gian tồn tại của đạn (giây)")]
    public float lifeTime = 5f;

    private IAttackResponder owner;
    private Rigidbody2D rb;
    private float lifeTimer;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        GetComponent<Collider2D>().isTrigger = true;
    }

    void OnEnable()
    {
        lifeTimer = 0f;
        rb.linearVelocity = Vector2.zero;

        // 👇 Gắn lại parent là ObjectPoolManager (nếu cần)
        if (transform.parent != ObjectPool.Instance.transform)
        {
            transform.SetParent(ObjectPool.Instance.transform);
        }
    }

    public void Fire(Vector2 shotDirection, IAttackResponder shooter)
    {
        this.owner = shooter;
        rb.linearVelocity = shotDirection.normalized * speed;
        Debug.Log($"[Bullet] Đã Fire bởi {shooter} với hướng {shotDirection}");
    }

    void Update()
    {
        lifeTimer += Time.deltaTime;
        if (lifeTimer >= lifeTime)
        {
            Deactivate();
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log($"Bullet collided with {other.name}");
        if (owner == null) return;  

        Hurtbox hurtbox = other.GetComponent<Hurtbox>();
        MonoBehaviour ownerMono = owner as MonoBehaviour;

        if (hurtbox != null && hurtbox.healthSystem.gameObject != ownerMono.gameObject)
        {
            Debug.Log($"[Bullet] Gọi owner.OnHitboxCollision với: {hurtbox.healthSystem.gameObject.name}");
            owner.OnHitboxCollision(hurtbox);
            Deactivate();
        }
    }

    void Deactivate()
    {
        rb.linearVelocity = Vector2.zero;
        gameObject.SetActive(false);
    }
}
