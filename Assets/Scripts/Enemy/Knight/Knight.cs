using UnityEngine;

public class Knight : EnemyBase
{
    protected override void Start()
    {
        base.Start();
    }

    protected override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.M))
        {
            TakeDamageEnemy(currentHealth);  // Test quái chết
        }
    }

    public override void MoveTowardsPlayer()
    {
        base.MoveTowardsPlayer();
    }

    public override void AttackPlayer()
    {
        base.AttackPlayer();
    }

    public override void StopAttack()
    {
        base.StopAttack();
    }

    public override void TakeDamageEnemy(float damage)
    {
        base.TakeDamageEnemy(damage);

        Debug.Log("Knight took " + damage + " damage.");

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected override void Die()
    {
        base.Die();
        Debug.Log("Knight died!");
    }
}
