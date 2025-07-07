using System.Collections.Generic;
using UnityEngine;

// Scriptable Object để lưu trữ thiết kế của một phòng.
// Tạo các asset này từ menu: Assets -> Create -> GameData -> Room Data
[CreateAssetMenu(fileName = "NewRoomData", menuName = "GameData/Room Data")]
public class RoomData : ScriptableObject
{
    [Tooltip("Tên của phòng để dễ nhận biết")]
    public string roomName;

    [Tooltip("Danh sách các điểm spawn và loại quái tương ứng trong phòng")]
    public List<SpawnPointInfo> spawnPoints;
}
