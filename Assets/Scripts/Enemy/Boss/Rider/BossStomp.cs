using UnityEngine;

public class BossStomp : StateMachineBehaviour
{
    [Header("Cấu hình kỹ năng")]
    public int bulletCount = 16;
    public float bulletSpeed = 5f;
    public float fireInterval = 2f;
    public int totalShots = 5;

    private int shotCount = 0;
    private float fireTimer = 0f;
    private bool initialized = false;

    // Tham chiếu
    private BossRiderController BossRiderController;
    private IAttackResponder bossResponder;

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        BossRiderController = animator.GetComponent<BossRiderController>();
        bossResponder = animator.GetComponent<IAttackResponder>();

        if (BossRiderController == null || BossRiderController.bulletPrefab == null || BossRiderController.shootPoint == null)
        {
            Debug.LogError("❌ BossStomp: Chưa gán đủ thông tin từ BossController!");
            initialized = false;
            return;
        }

        if (bossResponder == null)
        {
            Debug.LogError("❌ Boss không implement IAttackResponder!");
            initialized = false;
            return;
        }

        shotCount = 0;
        fireTimer = 0f;
        initialized = true;
    }

    public override void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (!initialized) return;

        fireTimer += Time.deltaTime;

        if (fireTimer >= fireInterval && shotCount < totalShots)
        {
            FireCircle();
            fireTimer = 0f;
            shotCount++;
        }

        if (shotCount >= totalShots)
        {
            animator.SetTrigger("StompDone");
            initialized = false;
        }
    }

    private void FireCircle()
    {
        float angleStep = 360f / bulletCount;

        for (int i = 0; i < bulletCount; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));

            GameObject bullet = ObjectPool.Instance.SpawnFromPool("Bullet", BossRiderController.shootPoint.position, Quaternion.identity);
            Bullet bulletScript = bullet.GetComponent<Bullet>();

            if (bulletScript != null)
            {
                bulletScript.Fire(dir, bossResponder); // Gán hướng + chủ nhân
            }
            else
            {
                Debug.LogWarning("⚠️ Bullet prefab thiếu component Bullet!");
            }
        }

        //Debug.Log($"💥 Boss Stomp - Bắn đạn vòng tròn lần {shotCount + 1}");
    }
}
