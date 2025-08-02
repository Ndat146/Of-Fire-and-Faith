using UnityEngine;

public class ChargeAttackBehaviour : StateMachineBehaviour
{
    public float speed = 10f;
    public float chargeDuration = 2f;
    private float timer;
    private Transform player;
    private Rigidbody rb;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindWithTag("Player").transform;
        rb = animator.GetComponent<Rigidbody>();

        Vector3 direction = (player.position - animator.transform.position).normalized;
        rb.linearVelocity = direction * speed;

        timer = 0f;
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer += Time.deltaTime;
        if (timer >= chargeDuration)
        {
            rb.linearVelocity = Vector3.zero;
            animator.SetTrigger("FinishCharge");
        }
    }

    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
        }
    }
}
