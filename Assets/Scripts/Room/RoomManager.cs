using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    // Danh sách các quái vật đang còn sống trong phòng.
    private List<GameObject> activeMonsters = new List<GameObject>();
    private bool isRoomActive = false;
    private RoomData currentRoomData;
    private int currentWaveIndex = -1;

    // Sự kiện được gọi khi phòng được hoàn thành.
    public static event System.Action OnRoomCompleted;

    // Bắt đầu và thiết lập phòng dựa trên RoomData được cung cấp.
    public void StartRoom(RoomData data)
    {
        currentRoomData = data;
        isRoomActive = true;
        currentWaveIndex = -1; 
        activeMonsters.Clear();

        Debug.Log($"Bắt đầu phòng: {data.roomName}");

        if (currentRoomData.waves == null || currentRoomData.waves.Count == 0)
        {
            Debug.LogWarning($"Phòng '{currentRoomData.roomName}' không có điểm spawn nào. Hoàn thành ngay lập tức.");
            CompleteRoom();
            return;
        }
        StartNextWave();
    }

    // Hàm này được gọi khi một quái vật bị tiêu diệt.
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
        // Chỉ kiểm tra khi không còn quái vật nào
        if (activeMonsters.Count == 0)
        {
            Debug.Log($"Đã xong Wave {currentWaveIndex + 1}!");
            // Bắt đầu coroutine để chuyển sang wave tiếp theo sau một khoảng trễ
            StartCoroutine(WaveTransitionCoroutine());
        }
    }
    private void StartNextWave()
    {
        currentWaveIndex++;
        
        if(currentWaveIndex >= currentRoomData.waves.Count)
        {
            Debug.Log("Tất cả các đợt tấn công đã hoàn thành. Hoàn thành phòng.");
            CompleteRoom();
            return;
        }
        WaveData currentWave = currentRoomData.waves[currentWaveIndex];
        Debug.Log($"Bắt đầu Wave {currentWaveIndex + 1}/{currentRoomData.waves.Count}: {currentWave.waveName}");

        foreach (var spawnInfo in currentWave.spawnPointsInWave)
        {
            if (spawnInfo.monsterToSpawn != null && spawnInfo.monsterToSpawn.monsterPrefab != null)
            {
                GameObject monsterInstance = Instantiate(
                    spawnInfo.monsterToSpawn.monsterPrefab,
                    transform.position + spawnInfo.position,
                    Quaternion.identity,
                    transform
                );
                activeMonsters.Add(monsterInstance);
            }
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
            Debug.Log("Chuẩn bị wave tiếp theo sau 5 giây...");
            yield return new WaitForSeconds(5f);
            StartNextWave();
        }
    }
    
    // Xử lý khi phòng được hoàn thành.
    private void CompleteRoom()
    {
        if (!isRoomActive) return; // Tránh gọi nhiều lần

        isRoomActive = false;
        Debug.Log($"ĐÃ HOÀN THÀNH PHÒNG '{currentRoomData.roomName}'! Chuyển sang phòng tiếp theo...");
        
        // Gọi sự kiện để LevelManager biết và xử lý
        OnRoomCompleted?.Invoke();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K) && activeMonsters.Count > 0)
        {
            GameObject monsterToKill = activeMonsters[0];
            // Phải gọi OnMonsterDefeated trước khi Destroy
            OnMonsterDefeated(monsterToKill); 
            Destroy(monsterToKill);
            Debug.Log("Đã tiêu diệt 1 quái vật (debug).");
        }
    }
}