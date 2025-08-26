using UnityEngine;

public class BossJumpSmash : StateMachineBehaviour
{
    public float jumpVelocity = 10f;
    public float airTimeBeforeFall = 1f;
    public float fallVelocity = -15f;

    private Transform bossTransform;
    private Rigidbody2D rb;
    private Vector3 targetPosition;
    private bool isWaiting = false;
    private bool isFalling = false;
    private float airTimer = 0f;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        rb = animator.GetComponent<Rigidbody2D>();
        bossTransform = animator.transform;

        // Nhảy lên
        rb.linearVelocity = new Vector2(0, jumpVelocity);

        // Lấy vị trí player để dịch chuyển X khi bắt đầu rơi
        Transform player = GameObject.FindGameObjectWithTag("Player")?.transform;
        if (player != null)
        {
            targetPosition = new Vector3(player.position.x, bossTransform.position.y, 0f);
        }
        else
        {
            targetPosition = bossTransform.position;
        }

        isWaiting = false;
        isFalling = false;
        airTimer = 0f;
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Khi đang bay lên và bắt đầu rơi xuống
        if (!isWaiting && rb.linearVelocity.y <= 0f)
        {
            bossTransform.position = new Vector3(targetPosition.x, bossTransform.position.y, 0f);
            rb.linearVelocity = Vector2.zero;
            rb.simulated = false;

            isWaiting = true;
            airTimer = 0f;
            return;
        }

        // Delay khi boss đang lơ lửng
        if (isWaiting && !isFalling)
        {
            airTimer += Time.deltaTime;
            if (airTimer >= airTimeBeforeFall)
            {
                rb.simulated = true;
                rb.linearVelocity = new Vector2(0, fallVelocity);
                isFalling = true;

                // 👉 Đánh dấu sẽ đợi tiếp đất mới spawn
                BossWalkerController walker = animator.GetComponent<BossWalkerController>();
                if (walker != null)
                {
                    walker.isSmashLanding = true;
                    walker.isInSmashJump = true;
                }
            }

            return;
        }

        // ✂️ Không cần kiểm tra Raycast tại đây nữa
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (rb != null)
        {
            rb.simulated = true; // đảm bảo luôn bật lại
            rb.linearVelocity = Vector2.zero;
        }

        BossWalkerController walker = animator.GetComponent<BossWalkerController>();
        if (walker != null)
        {
            walker.ResetSmashSpawn();
        }
    }

}
