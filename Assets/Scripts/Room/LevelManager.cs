using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Header("Room Data")]
    [Tooltip("Danh sách các 'công thức' phòng cho màn chơi này")]
    public List<RoomData> levelRooms;

    // THAY ĐỔI 1: Thêm danh sách để chứa các nhóm điểm spawn
    [Header("Room Scene Setup")]
    [Tooltip("Danh sách các GameObject cha chứa các điểm spawn. PHẢI CÙNG THỨ TỰ VÀ SỐ LƯỢNG với 'Level Rooms'")]
    public List<Transform> roomSpawnPointGroups;

    [Header("Prefabs")]
    [Tooltip("Prefab chứa script RoomManager để tạo ra mỗi phòng")]
    public GameObject roomManagerPrefab;

    private int currentRoomIndex = -1;
    private RoomManager currentRoomManager;

    void Start()
    {
        RoomManager.OnRoomCompleted += GoToNextRoom;

        // THAY ĐỔI 2: Thêm một bước kiểm tra để đảm bảo thiết lập đúng
        if (levelRooms.Count != roomSpawnPointGroups.Count)
        {
            Debug.LogError("LỖI CẤU HÌNH: Số lượng 'Level Rooms' và 'Room Spawn Point Groups' trong LevelManager không bằng nhau!");
            return;
        }

        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.Stop("Background Main Menu");
            AudioManager.Instance.Play("Background Gameplay");
        }

        // Đăng ký lắng nghe sự kiện hoàn thành phòng.
        RoomManager.OnRoomCompleted += GoToNextRoom;

        // Bắt đầu màn chơi với phòng đầu tiên.
        GoToNextRoom();
    }

    void OnDestroy()
    {
        RoomManager.OnRoomCompleted -= GoToNextRoom;
    }

    public void GoToNextRoom()
    {
        if (currentRoomManager != null)
        {
            Destroy(currentRoomManager.gameObject);
        }

        currentRoomIndex++;

        if (currentRoomIndex >= levelRooms.Count)
        {
            CompleteLevel();
            return;
        }

        // Tạo ra RoomManager từ prefab
        GameObject roomManagerObj = Instantiate(roomManagerPrefab, transform.position, Quaternion.identity);
        currentRoomManager = roomManagerObj.GetComponent<RoomManager>();
        
        if (currentRoomManager != null)
        {
            // THAY ĐỔI 3: Lấy thông tin phòng VÀ nhóm điểm spawn tương ứng
            RoomData nextRoomData = levelRooms[currentRoomIndex];
            Transform spawnGroupForThisRoom = roomSpawnPointGroups[currentRoomIndex];

            // Giao cả hai thông tin này cho RoomManager
            currentRoomManager.InitializeRoom(nextRoomData, spawnGroupForThisRoom);
        }
        else
        {
            Debug.LogError("Prefab của RoomManager không chứa script RoomManager!");
        }
    }

    private void CompleteLevel()
    {
        Debug.Log("CHÚC MỪNG! BẠN ĐÃ HOÀN THÀNH MÀN CHƠI!");
    }
}