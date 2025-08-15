using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class SmashEffect : MonoBehaviour
{
    public float lifeTime = 2f;

    private float timer;
    private IAttackResponder owner;

    void OnEnable()
    {
        timer = 0f;
        GetComponent<Collider2D>().enabled = true;

        
    }

    public void Activate(IAttackResponder attacker)
    {
        owner = attacker;
        
        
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
        var hurtbox = other.GetComponent<Hurtbox>();
        if (hurtbox == null || hurtbox.healthSystem == null) return;

        var ownerMono = owner as MonoBehaviour;
        if (ownerMono != null && hurtbox.healthSystem.gameObject == ownerMono.gameObject)
        {
            return; // Va chạm chính chủ
        }

        if (owner != null)
        {
            owner.OnHitboxCollision(hurtbox);
        }
    }

    void Deactivate()
    {
        gameObject.SetActive(false);
    }
}
