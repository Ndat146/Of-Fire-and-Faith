using System.Collections.Generic;
using UnityEngine;

public class RoomManager : MonoBehaviour
{
    // Danh sách các quái vật đang còn sống trong phòng.
    private List<GameObject> activeMonsters = new List<GameObject>();
    private bool isRoomActive = false;

    // Sự kiện được gọi khi phòng được hoàn thành.
    public static event System.Action OnRoomCompleted;

    // Bắt đầu và thiết lập phòng dựa trên RoomData được cung cấp.
    public void StartRoom(RoomData data)
    {
        isRoomActive = true;
        activeMonsters.Clear();

        Debug.Log($"Bắt đầu phòng: {data.roomName}");

        if (data.spawnPoints == null || data.spawnPoints.Count == 0)
        {
            Debug.LogWarning($"Phòng '{data.roomName}' không có điểm spawn nào. Hoàn thành ngay lập tức.");
            CompleteRoom();
            return;
        }

        // Sinh ra quái vật dựa trên dữ liệu của phòng.
        foreach (var spawnInfo in data.spawnPoints)
        {
            if (spawnInfo.monsterToSpawn != null && spawnInfo.monsterToSpawn.monsterPrefab != null)
            {
                // Spawn quái tại vị trí đã định, coi vị trí của RoomManager là gốc (0,0,0)
                GameObject monsterInstance = Instantiate(
                    spawnInfo.monsterToSpawn.monsterPrefab,
                    transform.position + spawnInfo.position,
                    Quaternion.identity,
                    transform // Đặt quái vật làm con của RoomManager để dễ quản lý
                );
                
                activeMonsters.Add(monsterInstance);

                // Giả sử quái vật có một script tên là 'MonsterHealth' để theo dõi khi nó chết.
                // MonsterHealth healthScript = monsterInstance.GetComponent<MonsterHealth>();
                // if (healthScript != null)
                // {
                //     healthScript.OnDeath += () => OnMonsterDefeated(monsterInstance);
                // }
            }
        }
    }

    // Hàm này được gọi khi một quái vật bị tiêu diệt.
    public void OnMonsterDefeated(GameObject monster)
    {
        if (activeMonsters.Contains(monster))
        {
            activeMonsters.Remove(monster);
            CheckRoomCompletion();
        }
    }

    // Kiểm tra xem tất cả quái vật đã bị tiêu diệt chưa.
    private void CheckRoomCompletion()
    {
        if (isRoomActive && activeMonsters.Count == 0)
        {
            CompleteRoom();
        }
    }

    // Xử lý khi phòng được hoàn thành.
    private void CompleteRoom()
    {
        isRoomActive = false;
        Debug.Log("ĐÃ HOÀN THÀNH PHÒNG! Chuyển sang phòng tiếp theo...");
        
        // TODO: Thêm hiệu ứng chuyển cảnh, thưởng cho người chơi, v.v.

        // Gọi sự kiện để LevelManager biết và xử lý.
        OnRoomCompleted?.Invoke();
    }

    // Dùng để debug, mô phỏng việc tiêu diệt quái.
    void Update()
    {
        // Nhấn phím 'K' để tiêu diệt một quái vật ngẫu nhiên.
        if (Input.GetKeyDown(KeyCode.K) && activeMonsters.Count > 0)
        {
            GameObject monsterToKill = activeMonsters[0];
            OnMonsterDefeated(monsterToKill);
            Destroy(monsterToKill);
            Debug.Log("Đã tiêu diệt 1 quái vật (debug).");
        }
    }
}