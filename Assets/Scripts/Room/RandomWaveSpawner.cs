// File: RandomWaveSpawner.cs
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class RandomWaveSpawner : MonoBehaviour
{
    [Header("Setup")]
    [SerializeField]
    [Tooltip("Kéo BoxCollider2D định nghĩa khu vực spawn vào đây")]
    private BoxCollider2D spawnArea;

    [SerializeField]
    [Tooltip("Layer của mặt đất để Raycast tìm vị trí")]
    private LayerMask groundLayer;

    [Header("Elite Settings")]
    [SerializeField] [Range(0f, 1f)]
    [Tooltip("Tỉ lệ một con quái trở thành Tinh anh (0 = 0%, 1 = 100%)")]
    private float eliteChance = 0.1f; // 10%

    [SerializeField] private float eliteHealthMultiplier = 2.5f;
    [SerializeField] private float eliteDamageMultiplier = 2.0f;
    [SerializeField] private float eliteScaleMultiplier = 1.25f;
    [SerializeField] private Color eliteColor = Color.red;
    
    private RoomManager roomManager; // Thêm biến này
    private Transform playerTransform; // ✨ THÊM BIẾN NÀY
    [Header("Flying Spawn Settings")]
    [Tooltip("Độ cao cộng thêm khi spawn quái bay (so với mặt đất)")]
    [SerializeField] private float flyingSpawnHeight = 5f;
    
    private void Awake()
    {
        roomManager = FindObjectOfType<RoomManager>(); // Tự tìm RoomManager
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            playerTransform = playerObj.transform;
        }
        else
        {
            Debug.LogError("RandomWaveSpawner không tìm thấy Player trong scene!", this);
        }
    }
    // Hàm public để RoomManager hoặc LevelManager có thể gọi
    public void StartSpawningWave(WaveData wave)
    {
        StartCoroutine(SpawnWaveCoroutine(wave));
    }

    private IEnumerator SpawnWaveCoroutine(WaveData wave)
    {
        List<MonsterData> spawnPool = new List<MonsterData>();
        foreach (var monsterInfo in wave.monstersInWave)
        {
            // ✨ Bắt đầu logic mới

            // Đảm bảo min không lớn hơn max một cách an toàn
            int min = monsterInfo.minCount;
            int max = Mathf.Max(monsterInfo.minCount, monsterInfo.maxCount);

            // Quyết định một số lượng ngẫu nhiên trong khoảng min-max
            int randomCount = Random.Range(min, max + 1);

            // Thêm quái vật vào bể với số lượng vừa được quyết định
            for (int i = 0; i < randomCount; i++)
            {
                spawnPool.Add(monsterInfo.monsterData);
            }
        }
        
        // 2. Bắt đầu spawn lần lượt
        while (spawnPool.Count > 0)
        {
            // Lấy ngẫu nhiên một con quái từ bể
            int randomIndex = Random.Range(0, spawnPool.Count);
            MonsterData monsterToSpawn = spawnPool[randomIndex];
            spawnPool.RemoveAt(randomIndex); // Xóa nó khỏi bể để không spawn lại

            // Spawn con quái đó
            SpawnMonster(monsterToSpawn);

            // Chờ một chút trước khi spawn con tiếp theo
            yield return new WaitForSeconds(Random.Range(0.5f, 1.2f));
        }

        Debug.Log("Đã spawn xong wave!");
    }

    private void SpawnMonster(MonsterData monsterData)
    {
        Vector2 spawnPosition = FindGroundPosition();
        if (spawnPosition == Vector2.zero)
        {
            Debug.LogError("Không thể tìm thấy vị trí hợp lệ trên mặt đất trong khu vực spawn!");
            return;
        }

        if (monsterData.isFlying)
        {
            spawnPosition.y += flyingSpawnHeight;
        }

        GameObject monsterInstance = Instantiate(monsterData.monsterPrefab, spawnPosition, Quaternion.identity);

        CharacterStats finalCoreData = monsterData.characterData; // mặc định

        // ✅ Nếu không phải Boss thì áp dụng logic Tinh Anh
        if (!monsterData.isBoss && Random.value < eliteChance)
        {
            Debug.Log($"<color=magenta>Quái Tinh Anh đã xuất hiện: {monsterData.monsterName}</color>");

            CharacterStats eliteData = Instantiate(monsterData.characterData);
            eliteData.maxHealth = (int)(eliteData.maxHealth * eliteHealthMultiplier);
            eliteData.baseAttackDamage = (int)(eliteData.baseAttackDamage * eliteDamageMultiplier);
            finalCoreData = eliteData;

            monsterInstance.transform.localScale *= eliteScaleMultiplier;
            monsterInstance.GetComponent<SpriteRenderer>().color = eliteColor;
        }

        // ✅ Phân biệt Boss và Enemy thường để gán đúng script
        if (monsterData.isBoss)
        {
            BossController bossScript = monsterInstance.GetComponent<BossController>();
            if (bossScript != null)
            {
                bossScript.scoreToGive = monsterData.scoreValue;
                bossScript.goldToGive = monsterData.goldValue;
                bossScript.SetRoomManager(this.roomManager);
                bossScript.Setup(playerTransform);
                bossScript.Initialize(finalCoreData, monsterData.skills);
                roomManager?.RegisterMonster(monsterInstance);
            }
        }
        else
        {
            EnemyBase enemyScript = monsterInstance.GetComponent<EnemyBase>();
            if (enemyScript != null)
            {
                enemyScript.scoreToGive = monsterData.scoreValue;
                enemyScript.goldToGive = monsterData.goldValue;
                enemyScript.SetRoomManager(this.roomManager);
                enemyScript.Setup(playerTransform);
                enemyScript.Initialize(finalCoreData, monsterData.skills);
                roomManager?.RegisterMonster(monsterInstance);
            }
        }
    }

    private Vector2 FindGroundPosition()
    {
        Bounds bounds = spawnArea.bounds;
        for (int i = 0; i < 30; i++) // Thử tìm 30 lần
        {
            float randomX = Random.Range(bounds.min.x, bounds.max.x);
            Vector2 rayStartPoint = new Vector2(randomX, bounds.max.y);

            RaycastHit2D hit = Physics2D.Raycast(rayStartPoint, Vector2.down, bounds.size.y, groundLayer);

            if (hit.collider != null)
            {
                // Thêm một offset nhỏ để quái không bị kẹt trong đất
                return hit.point + new Vector2(0, 0.1f);
            }
        }
        return Vector2.zero; // Trả về zero nếu không tìm thấy
    }
}