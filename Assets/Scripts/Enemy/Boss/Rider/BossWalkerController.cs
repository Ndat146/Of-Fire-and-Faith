using System.Collections;
using System.Collections.Generic;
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
            }
            else if (attackIndex == 1)
            {
                currentSkill = walkerSkills[1];
                anim.SetTrigger("JumpSmash");
            }


            attackIndex = (attackIndex + 1) % skills.Length;  // Nếu muốn vòng lại
            attackTimer = 0f;
        }
    }

    public void OnSmashLand()
    {
        Vector2 centerPos = player.position; // hoặc bossTransform.position nếu cần
        float spacing = 0.5f;

        SpawnSmashEffectsArea(centerPos, spacing, this); // Gọi hàm chính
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

    public void SpawnSmashEffectsArea(Vector2 centerPos, float spacing, IAttackResponder owner)
    {
        StartCoroutine(SpawnSmashEffectsAreaGradual(centerPos, spacing, owner));
    }

    private IEnumerator SpawnSmashEffectsAreaGradual(Vector2 centerPos, float spacing, IAttackResponder owner)
    {
        List<GameObject> allEffects = ObjectPool.Instance?.GetAllObjectsFromPool("earthquake");
        if (allEffects == null || allEffects.Count == 0)
            yield break;

        int count = allEffects.Count;
        float startX = centerPos.x - spacing * (count - 1) / 2f;

        // Thứ tự spawn: bắt đầu từ giữa, rồi lần lượt sang hai bên
        int midIndex = count / 2;

        // Kích hoạt giữa trước
        ActivateEffectAtIndex(allEffects, midIndex, startX, spacing, centerPos, owner);
        yield return new WaitForSeconds(0.01f); // delay giữa mỗi lần spawn

        // Spawn ra 2 bên từ từ
        for (int offset = 1; offset <= midIndex; offset++)
        {
            // Bên phải
            int rightIndex = midIndex + offset;
            if (rightIndex < count)
            {
                ActivateEffectAtIndex(allEffects, rightIndex, startX, spacing, centerPos, owner);
                yield return new WaitForSeconds(0.01f);
            }

            // Bên trái
            int leftIndex = midIndex - offset;
            if (leftIndex >= 0)
            {
                ActivateEffectAtIndex(allEffects, leftIndex, startX, spacing, centerPos, owner);
                yield return new WaitForSeconds(0.1f);
            }
        }
    }

    private void ActivateEffectAtIndex(List<GameObject> effects, int i, float startX, float spacing, Vector2 centerPos, IAttackResponder owner)
    {
        float x = startX + i * spacing;
        Vector2 spawnPos = new Vector2(x, centerPos.y);

        GameObject obj = effects[i];
        obj.transform.position = spawnPos;
        obj.transform.rotation = Quaternion.identity;
        obj.SetActive(true);

        if (obj.TryGetComponent(out SmashEffect smashEffect))
        {
            smashEffect.Activate(owner);
        }
    }
}
