using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    private List<Transform> roomSpawnPoints = new List<Transform>();
    
    private List<GameObject> activeMonsters = new List<GameObject>();
    private bool isRoomActive = false;
    private RoomData currentRoomData;
    private int currentWaveIndex = -1;

    public static event System.Action OnRoomCompleted;

    // THAY ĐỔI 2: Tạo hàm khởi tạo mới để nhận cả data và nhóm điểm spawn
    public void InitializeRoom(RoomData data, Transform spawnPointsContainer)
    {
        currentRoomData = data;

        // Lấy tất cả các con (là các điểm spawn) từ đối tượng cha được đưa vào
        // và tự xây dựng danh sách roomSpawnPoints
        roomSpawnPoints.Clear();
        foreach (Transform spawnPoint in spawnPointsContainer)
        {
            roomSpawnPoints.Add(spawnPoint);
        }

        Debug.Log($"Phòng '{data.name}' đã được khởi tạo với {roomSpawnPoints.Count} điểm spawn.");

        // ... Các logic còn lại của việc bắt đầu phòng ...
        isRoomActive = true;
        currentWaveIndex = -1; 
        activeMonsters.Clear();
        
        if (currentRoomData.waves == null || currentRoomData.waves.Count == 0)
        {
            CompleteRoom();
            return;
        }
        StartNextWave();
    }
    
    public void StartRoom(RoomData data)
    {
        // DEBUG: Kiểm tra xem phòng có bắt đầu và nhận được data không
        Debug.Log($"<color=cyan>ROOM_MANAGER: Cố gắng bắt đầu phòng. Nhận được RoomData: '{data?.name ?? "NULL"}'</color>");

        currentRoomData = data;
        isRoomActive = true;
        currentWaveIndex = -1;
        activeMonsters.Clear();

        if (currentRoomData.waves == null || currentRoomData.waves.Count == 0)
        {
            // DEBUG: Lỗi nếu phòng không có wave nào
            Debug.LogError($"<color=red>LỖI: Phòng '{currentRoomData.name}' không có wave nào được thiết lập trong danh sách 'Waves'. Hoàn thành phòng ngay lập tức.</color>");
            CompleteRoom();
            return;
        }

        // Nếu mọi thứ ổn, bắt đầu wave đầu tiên
        StartNextWave();
    }
    
    private void StartNextWave()
    {
        currentWaveIndex++;
        
        if(currentWaveIndex >= currentRoomData.waves.Count)
        {
            CompleteRoom();
            return;
        }

        WaveData currentWave = currentRoomData.waves[currentWaveIndex];
        Debug.Log($"Bắt đầu Wave {currentWaveIndex + 1}/{currentRoomData.waves.Count}");

        foreach (var spawnInfo in currentWave.spawnPointsInWave)
        {
            if (spawnInfo.monsterToSpawn == null || spawnInfo.monsterToSpawn.monsterPrefab == null)
            {
                Debug.LogError("Dữ liệu spawn không hợp lệ, MonsterData hoặc Prefab bị thiếu!");
                continue; // Bỏ qua điểm spawn này và tiếp tục
            }

            // --- THAY ĐỔI 2: Logic lấy vị trí spawn mới ---

            // A. Kiểm tra xem chỉ số spawn có hợp lệ không
            if (spawnInfo.spawnPointIndex < 0 || spawnInfo.spawnPointIndex >= roomSpawnPoints.Count)
            {
                Debug.LogError($"Lỗi! Chỉ số điểm spawn '{spawnInfo.spawnPointIndex}' không hợp lệ. RoomManager chỉ có {roomSpawnPoints.Count} điểm spawn. Vui lòng kiểm tra WaveData: '{currentWave.waveName}'");
                continue; // Bỏ qua, không spawn
            }

            // B. Lấy Transform của điểm spawn từ danh sách
            Transform spawnTransform = roomSpawnPoints[spawnInfo.spawnPointIndex];

            // C. Dùng vị trí và hướng của điểm spawn đó để tạo quái vật
            GameObject monsterInstance = Instantiate(
                spawnInfo.monsterToSpawn.monsterPrefab,
                spawnTransform.position, // Lấy vị trí từ Transform
                spawnTransform.rotation, // Lấy hướng xoay từ Transform
                transform
            );
            
            // ... Phần thiết lập cho quái vật giữ nguyên ...
            var enemyScript = monsterInstance.GetComponent<EnemyBase>();
            if (enemyScript != null)
            {
                enemyScript.monsterData = spawnInfo.monsterToSpawn;
                enemyScript.SetRoomManager(this);
            }
            activeMonsters.Add(monsterInstance);
        }
    }

    // ... các hàm còn lại giữ nguyên ...
    public void OnMonsterDefeated(GameObject monster)
    {
        if (!isRoomActive) return;
        if (activeMonsters.Contains(monster))
        {
            activeMonsters.Remove(monster);
            CheckWaveCompletion();
        }
    }
    private void CheckWaveCompletion()
    {
        if (activeMonsters.Count == 0)
        {
            StartCoroutine(WaveTransitionCoroutine());
        }
    }
    private IEnumerator WaveTransitionCoroutine()
    {
        if (currentWaveIndex >= currentRoomData.waves.Count - 1)
        {
            CompleteRoom();
        }
        else
        {
            yield return new WaitForSeconds(3f); // Giảm thời gian chờ để debug nhanh hơn
            StartNextWave();
        }
    }
    private void CompleteRoom()
    {
        if (!isRoomActive) return;
        isRoomActive = false;
        OnRoomCompleted?.Invoke();
    }
}