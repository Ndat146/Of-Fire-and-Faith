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
        GetComponent<Collider2D>().enabled = true;

    }

    public void Fire(Vector2 shotDirection, IAttackResponder shooter)
    {
        if (shooter == null)
        {
            Debug.LogError("[Bullet] Không có shooter, đạn sẽ không gây damage!");
        }

        this.owner = shooter;
        Vector2 velocity = shotDirection.normalized * speed;
        rb.linearVelocity = velocity;

        // 👉 Xoay theo hướng bay
        float angle = Mathf.Atan2(velocity.y, velocity.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle, Vector3.forward);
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
        //Debug.Log("💥 Bullet chạm vào: " + other.name);

        var hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox == null)
        {
            //Debug.Log("⛔ Không tìm thấy Hurtbox trên " + other.name);
            return;
        }

        var ownerMono = owner as MonoBehaviour;
        if (hurtbox.healthSystem.gameObject == ownerMono.gameObject)
        {
            //Debug.Log("⚠️ Bullet chạm vào chính chủ -> Bỏ qua");
            return;
        }

        //Debug.Log("✅ Bullet gây damage vào: " + hurtbox.healthSystem.gameObject.name);
        owner.OnHitboxCollision(hurtbox);
        Deactivate();
    }

    void Deactivate()
    {
        rb.linearVelocity = Vector2.zero;
        gameObject.SetActive(false);
    }
}
