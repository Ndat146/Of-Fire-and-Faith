using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public class EnemyBase : MonoBehaviour
{
    [Header("Detection and Movement")]
    public float detectionRange = 10f;
    public float attackRange = 2f;
    public float moveSpeed = 3f;
    public Animator animator;

    [Header("Health and UI")]
    public float maxHealth = 100f;
    protected float currentHealth;
    public Slider healthSlider;

    [Header("Enemy State and References")]
    public Transform player;  
    public Camera mainCamera;

    [Header("Die and Damage")]
    protected bool isDead = false;

    private IEnemyState currentState;

    protected virtual void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        currentHealth = maxHealth;

        if (healthSlider != null)
        {
            healthSlider.maxValue = maxHealth;
            healthSlider.value = currentHealth;
        }

        if (mainCamera == null)
            mainCamera = Camera.main;

        SetState(new IdleState(this));
    }

    protected virtual void Update()
    {
        if (currentState != null)
        {
            currentState.UpdateState();
        }

        if (healthSlider != null)
        {
            Vector3 screenPosition = mainCamera.WorldToScreenPoint(transform.position + new Vector3(0, 0.5f, 0));
            healthSlider.transform.position = screenPosition;
        }
    }

    public void SetState(IEnemyState newState)
    {
        currentState?.ExitState();
        currentState = newState;
        currentState.EnterState();
    }

    public Transform GetPlayer()
    {
        return player; 
    }

    public virtual void TakeDamageEnemy(float damage)
    {
        if (isDead) return;

        currentHealth -= damage;
        if (healthSlider != null)
        {
            healthSlider.value = currentHealth;
        }

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    protected virtual void Die()
    {
        if (isDead) return;

        isDead = true;
        if (animator != null)
        {
            animator.SetTrigger("Die");
        }
        Destroy(gameObject, 1f);
    }

    public virtual void MoveTowardsPlayer()
    {
        Vector2 direction = (player.position - transform.position).normalized;
        transform.position = Vector2.MoveTowards(transform.position, player.position, moveSpeed * Time.deltaTime);

        float sign = Mathf.Sign(direction.x); 
        transform.localScale = new Vector3(Mathf.Abs(transform.localScale.x) * sign, transform.localScale.y, transform.localScale.z);

        animator.SetBool("IsWalking", true);
    }

    public virtual void AttackPlayer()
    {
        animator.SetTrigger("AttackTrigger");
        animator.SetBool("IsAttacking", true);
        //player.GetComponent<PlayerCombat>().TakeDamage(10);
    }

    public virtual void StopAttack()
    {
        animator.SetBool("IsAttacking", false);
        animator.SetBool("IsWalking", false);
    }

    protected virtual void OnDrawGizmos()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
    }
}

public interface IEnemyState
{
    void EnterState();
    void UpdateState();
    void ExitState();
}

public class ChaseState : IEnemyState
{
    private EnemyBase enemy;

    public ChaseState(EnemyBase enemy)
    {
        this.enemy = enemy;
    }

    public void EnterState()
    {
        enemy.animator.SetBool("IsWalking", true);
    }

    public void UpdateState()
    {
        if (Vector2.Distance(enemy.transform.position, enemy.player.position) <= enemy.attackRange)
        {
            enemy.SetState(new AttackState(enemy));  // Chuyển sang trạng thái Attack khi vào tầm tấn công
        }
        else if (Vector2.Distance(enemy.transform.position, enemy.player.position) > enemy.detectionRange)
        {
            enemy.SetState(new IdleState(enemy));  // Chuyển sang trạng thái Idle khi player ra khỏi tầm phát hiện
        }
        else
        {
            enemy.MoveTowardsPlayer();  // Quái tiếp tục đuổi theo player
        }
    }

    public void ExitState()
    {
        enemy.animator.SetBool("IsWalking", false);
    }
}

public class AttackState : IEnemyState
{
    private EnemyBase enemy;

    public AttackState(EnemyBase enemy)
    {
        this.enemy = enemy;
    }

    public void EnterState()
    {
        enemy.animator.SetBool("IsAttacking", true);
    }

    public void UpdateState()
    {

        // Không di chuyển trong trạng thái tấn công, chỉ thực hiện animation tấn công
        if (Vector2.Distance(enemy.transform.position, enemy.player.position) > enemy.attackRange)
        {
            enemy.SetState(new ChaseState(enemy));  // Quay lại trạng thái Chase nếu ra ngoài phạm vi tấn công
        }
        else
        {
            Debug.Log("Calling AttackPlayer!");
            enemy.AttackPlayer();  // Quái tiếp tục tấn công player khi trong tầm
        }
    }

    public void ExitState()
    {
        enemy.StopAttack();
    }
}

public class IdleState : IEnemyState
{
    private EnemyBase enemy;

    public IdleState(EnemyBase enemy)
    {
        this.enemy = enemy;
    }

    public void EnterState()
    {
        enemy.animator.SetBool("IsWalking", false);
    }

    public void UpdateState()
    {
        // Nếu có người chơi trong phạm vi detection range thì chuyển sang trạng thái Chase
        if (Vector2.Distance(enemy.transform.position, enemy.player.position) <= enemy.detectionRange)
        {
            enemy.SetState(new ChaseState(enemy));
        }
    }

    public void ExitState() { }
}
