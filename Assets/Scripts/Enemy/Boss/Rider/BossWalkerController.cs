using UnityEngine;

public class BossWalkerController : BossController
{
    [Header("Skill Phase 2")]
    [SerializeField] private SkillData[] walkerSkills;

    [Header("Attack")]
    [SerializeField] private float attackInterval = 5f;
    private float attackTimer = 0f;
    private int attackIndex = 0;

    [Header("Spawn Horse")]
    [SerializeField] private Transform[] horseSpawnPoints; // Con của Boss trong Prefab

    [Header("Tọa độ spawn trên trục X")]
    [SerializeField] private float leftSpawnX = -10f;  // Tùy chỉnh trong Inspector
    [SerializeField] private float rightSpawnX = 10f;  // Tùy chỉnh trong Inspector

    private Vector3[] horseSpawnPositions;
    private int currentSpawnIndex = 0;
    private bool spawnPointsInitialized = false;

    protected override void Start()
    {
        base.Start();
        skills = walkerSkills;
        if (skills == null || skills.Length == 0)
            Debug.LogWarning("❗ Walker chưa có skill nào được gán!");

        foreach (var spawnPoint in horseSpawnPoints)
        {
            spawnPoint.SetParent(null);
        }

        InitializeHorseSpawnPoints();
    }

    protected override void Update()
    {
        base.Update();

        if (IsDead || player == null) return;

        attackTimer += Time.deltaTime;
        if (attackTimer >= attackInterval)
        {
            currentSkill = walkerSkills[attackIndex];
            if (attackIndex == 0)
            {
                currentSkill = walkerSkills[0];
                SpawnHorse();
            };
            // else anim.SetTrigger("Slash");

            //attackIndex = (attackIndex + 1) % skills.Length;  // Nếu muốn vòng lại
            attackTimer = 0f;
        }
    }

    private void InitializeHorseSpawnPoints()
    {
        if (spawnPointsInitialized || horseSpawnPoints == null || horseSpawnPoints.Length < 2)
        {
            Debug.LogWarning("⚠️ Không đủ điểm spawn ngựa.");
            return;
        }

        horseSpawnPositions = new Vector3[horseSpawnPoints.Length];

        // Gán vị trí spawn dựa trên X chỉnh trong Inspector, Y lấy theo boss, Z = 0
        for (int i = 0; i < horseSpawnPoints.Length; i++)
        {
            // 👉 Lưu đúng vị trí của các điểm spawn trong Editor
            horseSpawnPositions[i] = horseSpawnPoints[i].position;

            // 👉 Tách khỏi boss sau khi đã lưu vị trí để không bị boss di chuyển kéo theo
            horseSpawnPoints[i].SetParent(null);
        }

        spawnPointsInitialized = true;
    }
    public override void OnHitboxCollision(Hurtbox hurtbox)
    {
        base.OnHitboxCollision(hurtbox);
    }
    private void SpawnHorse()
    {
        if (horseSpawnPositions == null || horseSpawnPositions.Length == 0)
        {
            Debug.LogError("❌ Không có điểm spawn ngựa được thiết lập!");
            return;
        }

        Vector3 spawnPos = horseSpawnPositions[currentSpawnIndex];
        currentSpawnIndex = (currentSpawnIndex + 1) % horseSpawnPositions.Length;

        GameObject horse = ObjectPool.Instance.SpawnFromPool("Horse", spawnPos, Quaternion.identity);
        Debug.Log("🐎 BossWalker spawning horse via pool now.");

        if (horse != null)
        {

            var horseProj = horse.GetComponent<HorseProjectile>();
            if (horseProj != null)
            {
                Vector2 direction = (player.position.x > spawnPos.x) ? Vector2.right : Vector2.left;

                // Xác định boss đang quay mặt sang trái hay phải
                bool bossFacingLeft = (transform.localScale.x < 0);

                // Truyền trạng thái bossFacingLeft xuống HorseProjectile
                horseProj.Launch(direction, this);
            }
            else
            {
                Debug.LogWarning("⚠️ Prefab ngựa thiếu component HorseProjectile!");
            }
        }
        else
        {
            Debug.LogError("❌ Không tìm thấy Horse trong ObjectPool!");
        }
    }
}
