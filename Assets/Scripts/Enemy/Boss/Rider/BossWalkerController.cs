using System.Collections;
using System.Collections.Generic;
using UnityEditor.EditorTools;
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

    [Header("Punch Attack")]
    public Transform punchEffectPoint; // Gắn ở tay
    public Transform auraEffectPoint;  // Gắn gần thân
    public Transform PunchPoint;  
    public GameObject chargeEffectPrefab;
    public GameObject auraEffectPrefab;
    public GameObject firePunchPrefab; // Cú đấm lửa
    private GameObject activeChargeEffect;
    private GameObject activeAuraEffect;

    public float stepDistance = 1.5f;
    public float punchSpeed = 1f;


    private Vector3[] horseSpawnPositions;
    private int currentSpawnIndex = 0;
    private bool spawnPointsInitialized = false;
    private bool hasSpawnedSmash = false;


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
                // Chiêu 1: Gọi ngựa
                currentSkill = walkerSkills[0];
                SpawnHorse();
            }
            else if (attackIndex == 1)
            {
                // Chiêu 2: Jump Smash
                currentSkill = walkerSkills[1];
                anim.SetTrigger("JumpSmash");
            }
            else if (attackIndex == 2)
            {
                // Chiêu 3: Fire Punch (gồng đấm)
                currentSkill = walkerSkills[2];
                anim.SetTrigger("DoPunch");
            }

            attackIndex = (attackIndex + 1) % walkerSkills.Length; // Vòng lại sau 3 chiêu
            attackTimer = 0f;
        }

    }

    // ✊ Boss bước lên phía trước (gọi ở đầu animation)
    public void StepForward()
    {
        Vector3 direction = (player.position.x > transform.position.x) ? Vector3.right : Vector3.left;
        transform.position += direction * stepDistance;
    }

    // 💥 Sinh hiệu ứng gồng (tay)
    public void SpawnChargeEffect()
    {
        if (chargeEffectPrefab != null && punchEffectPoint != null)
        {
            if (activeChargeEffect != null)
            {
                Destroy(activeChargeEffect);
            }

            activeChargeEffect = Instantiate(chargeEffectPrefab, punchEffectPoint.position, Quaternion.identity, punchEffectPoint);
        }
    }

    // 🔥 Sinh hiệu ứng aura (quanh người)
    public void SpawnAuraEffect()
    {
        if (auraEffectPrefab != null && auraEffectPoint != null)
        {
            if (activeAuraEffect != null)
            {
                Destroy(activeAuraEffect);
            }

            //Quaternion rotation = Quaternion.Euler(0, 0, 270f);
            activeAuraEffect = Instantiate(auraEffectPrefab, auraEffectPoint.position, Quaternion.identity, auraEffectPoint);

            // Tắt hiệu ứng charge ở tay
            if (activeChargeEffect != null)
            {
                Destroy(activeChargeEffect);
                activeChargeEffect = null;
            }
        }
    }

    // 🚀 Bắn cú đấm lửa
    public void ShootFirePunch()
    {
        if (firePunchPrefab == null || punchEffectPoint == null) return;

        Vector2 dir = (player.position.x > transform.position.x) ? Vector2.right : Vector2.left;

        // Quay quả cầu lửa theo hướng
        Quaternion rotation = (dir == Vector2.right) ? Quaternion.identity : Quaternion.Euler(0, 180f, 0);

        GameObject punch = ObjectPool.Instance.SpawnFromPool("FirePunch", PunchPoint.position, rotation);

        SmashEffect smash = punch.GetComponent<SmashEffect>();
        if (smash != null)
        {
            smash.Activate(this); // Gán owner là boss
        }
        else
        {
            Debug.LogWarning("❗ FirePunch thiếu component SmashEffect!");
        }

        Rigidbody2D rb = punch.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = dir * punchSpeed;
        }

        // Tắt aura sau 1 giây
        StartCoroutine(DisableAuraAfterDelay(1f));
    }

    private IEnumerator DisableAuraAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);

        if (activeAuraEffect != null)
        {
            Destroy(activeAuraEffect);
            activeAuraEffect = null;
        }
    }

    public void OnSmashLand()
    {
        if (hasSpawnedSmash) return; 
        hasSpawnedSmash = true;

        Vector2 centerPos = new Vector2(transform.position.x, transform.position.y);
        float spacing = 0.5f;

        SpawnSmashEffectsArea(centerPos, spacing, this);
    }

    public void ResetSmashSpawn()
    {
        hasSpawnedSmash = false;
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

    public bool isSmashLanding = false;
    public bool isInSmashJump = false;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log($"Collision with: {collision.collider.name} ({collision.collider.gameObject.layer}), tag: {collision.collider.tag}");

        // Chỉ xử lý khi đang thực hiện SmashJump
        if (!isSmashLanding || !isInSmashJump) return;

        if (collision.collider.CompareTag("Ground"))
        {
            isSmashLanding = false;
            isInSmashJump = false;

            Debug.Log("✅ Boss đã chạm đất — giờ mới spawn Earthquake!");

            OnSmashLand(); // Gọi đúng lúc tiếp đất
            anim.SetTrigger("SmashDone");
        }
    }
    protected override void HandleDeath()
    {
        if (IsDead) return;
        base.HandleDeath();
        base.HandleDeath();

        if (roomManager != null)
        {
            roomManager.OnMonsterDefeated(gameObject);
            Debug.Log("✅ Boss phase 2 đã chết, báo RoomManager");
        }
        StartCoroutine(DestroyAfterDeath());
    }
}
