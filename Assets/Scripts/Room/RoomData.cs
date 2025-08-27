using System.Collections.Generic;
using UnityEngine;

// Scriptable Object để lưu trữ thiết kế của một phòng.
// Tạo các asset này từ menu: Assets -> Create -> GameData -> Room Data
[CreateAssetMenu(fileName = "NewRoomData", menuName = "GameData/Room Data")]
public class RoomData : ScriptableObject
{
    [Tooltip("Tên của phòng để dễ nhận biết")]
    public string roomName;

    [Tooltip("Danh sách các đợt tấn công trong phòng")]
    public List<WaveData> waves;

    [Tooltip("Wave nào sẽ phát nhạc boss (0-based index)")]
    public int waveIndexToTriggerBossMusic = -1;

}
