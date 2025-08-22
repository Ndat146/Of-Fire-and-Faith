// File: LevelManager.cs
using UnityEngine;
using System.Collections.Generic;

public class LevelManager : MonoBehaviour
{
    [Header("Room Prefabs")]
    [Tooltip("Kéo các PREFAB phòng hoàn chỉnh của bạn vào đây theo đúng thứ tự")]
    public List<GameObject> levelRoomPrefabs;

    [Header("Spawn Settings")]
    [Tooltip("Vị trí mà các phòng sẽ được tạo ra trong Scene")]
    public Transform roomSpawnAnchor;

    private int currentRoomIndex = -1;
    private GameObject currentRoomInstance;

    void Start()
    {
        // if (AudioManager.Instance != null)
        // {
        //     AudioManager.Instance.Stop("Background Main Menu");
        //     AudioManager.Instance.Play("Background Gameplay");
        // }
        RoomManager.OnRoomCompleted += GoToNextRoom;
        // Bắt đầu với phòng đầu tiên
        //GoToNextRoom();
    }
    public void StartLevel()
    {
        Debug.Log("<color=green>LevelManager nhận lệnh bắt đầu từ PlayerSpawner!</color>");
        // Bắt đầu với phòng đầu tiên
        GoToNextRoom();
    }

    void OnDestroy()
    {
        // Luôn hủy đăng ký sự kiện để tránh lỗi
        RoomManager.OnRoomCompleted -= GoToNextRoom;
    }

    public void GoToNextRoom()
    {
        // 1. Nếu có một phòng cũ, hãy phá hủy nó
        if (currentRoomInstance != null)
        {
            Destroy(currentRoomInstance);
        }

        currentRoomIndex++;

        // 2. Kiểm tra xem đã hoàn thành tất cả các phòng chưa
        if (currentRoomIndex >= levelRoomPrefabs.Count)
        {
            CompleteLevel();
            return;
        }

        // 3. Lấy prefab của phòng tiếp theo từ danh sách
        GameObject nextRoomPrefab = levelRoomPrefabs[currentRoomIndex];

        // 4. Tạo ra một thực thể của phòng đó tại vị trí đã định
        if (nextRoomPrefab != null)
        {
            Vector3 spawnPosition = roomSpawnAnchor != null ? roomSpawnAnchor.position : Vector3.zero;
            currentRoomInstance = Instantiate(nextRoomPrefab, spawnPosition, Quaternion.identity);
            Debug.Log($"<color=green>Đã tạo phòng: {currentRoomInstance.name}</color>");
        }
        else
        {
            Debug.LogError($"Prefab phòng tại vị trí {currentRoomIndex} trong LevelManager bị thiếu!");
        }
    }

    private void CompleteLevel()
    {
        Debug.Log("CHÚC MỪNG! BẠN ĐÃ HOÀN THÀNH MÀN CHƠI!");
        // Ở đây bạn có thể gọi màn hình chiến thắng, v.v.
        if (RunManager.Instance != null)
        {
            // Gọi hàm EndRun của RunManager và truyền vào "true" để báo hiệu đây là một chiến thắng
            RunManager.Instance.EndRun(true); 
        }
        // Tắt event đi để tránh lỗi khi restart
        RoomManager.OnRoomCompleted -= GoToNextRoom;
    }
}