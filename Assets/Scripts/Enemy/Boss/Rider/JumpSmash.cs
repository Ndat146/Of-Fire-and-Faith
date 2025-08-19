using UnityEngine;

public class BossJumpSmash : StateMachineBehaviour
{
    public float jumpHeight = 5f;
    public float jumpDuration = 0.8f;
    public GameObject smashEffectPrefab; // Prefab kéo từ SkillData hoặc gán cứng

    private Vector3 targetPosition;
    private Rigidbody2D rb;
    private Transform bossTransform;
    private bool hasLanded = false;
    private float timer = 0f;
    private IAttackResponder responder;
    private bool effectSpawned = false;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        rb = animator.GetComponent<Rigidbody2D>();
        bossTransform = animator.transform;
        responder = animator.GetComponent<IAttackResponder>();

        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player != null)
        {
            targetPosition = new Vector3(player.position.x, bossTransform.position.y, 0f);
        }
        else
        {
            targetPosition = bossTransform.position + Vector3.right * 2f; // fallback
        }

        // Nhảy lên
        rb.linearVelocity = new Vector2(0, jumpHeight);
        hasLanded = false;
        timer = 0f;
        effectSpawned = false;
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        timer += Time.deltaTime;

        if (!hasLanded && timer >= jumpDuration)
        {
            hasLanded = true;

            bossTransform.position = new Vector3(targetPosition.x, bossTransform.position.y, 0f);
            rb.linearVelocity = Vector2.zero;

            // ✨ Gọi hàm từ BossWalkerController thay vì tự spawn
            if (!effectSpawned)
            {
                BossWalkerController walker = animator.GetComponent<BossWalkerController>();
                if (walker != null)
                {
                    walker.OnSmashLand(); // Gọi đúng hàm đã có trong BossWalkerController
                }
                else
                {
                    Debug.LogError("❌ BossWalkerController not found on animator!");
                }

                effectSpawned = true;
            }
        }

        if (hasLanded && timer >= jumpDuration + 0.5f)
        {
            animator.SetTrigger("SmashDone");
        }
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        rb.linearVelocity = Vector2.zero;
    }
}
