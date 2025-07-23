using System.Collections.Generic;
using UnityEngine;

public class LevelManager : MonoBehaviour
{
    [Tooltip("Danh sách 50 phòng cho màn chơi này")]
    public List<RoomData> levelRooms;

    [Tooltip("Prefab chứa script RoomManager để tạo ra mỗi phòng")]
    public GameObject roomManagerPrefab;

    private int currentRoomIndex = -1;
    private RoomManager currentRoomManager;

    void Start()
    {
        // Đăng ký lắng nghe sự kiện hoàn thành phòng.
        RoomManager.OnRoomCompleted += GoToNextRoom;
        
        // Bắt đầu màn chơi với phòng đầu tiên.
        GoToNextRoom();
    }

    void OnDestroy()
    {
        // Hủy đăng ký sự kiện để tránh lỗi.
        RoomManager.OnRoomCompleted -= GoToNextRoom;
    }

    public void GoToNextRoom()
    {
        // Hủy phòng cũ nếu có.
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

        // Tạo và bắt đầu phòng tiếp theo.
        RoomData nextRoomData = levelRooms[currentRoomIndex];
        GameObject roomManagerObj = Instantiate(roomManagerPrefab, transform.position, Quaternion.identity);
        currentRoomManager = roomManagerObj.GetComponent<RoomManager>();
        
        if (currentRoomManager != null)
        {
            currentRoomManager.StartRoom(nextRoomData);
        }
        else
        {
            Debug.LogError("Prefab của RoomManager không chứa script RoomManager!");
        }
    }

    private void CompleteLevel()
    {
        Debug.Log("CHÚC MỪNG! BẠN ĐÃ HOÀN THÀNH MÀN CHƠI!");
        // TODO: Xử lý khi hoàn thành màn chơi (hiện bảng điểm, chuyển sang màn tiếp theo, ...).
    }
}