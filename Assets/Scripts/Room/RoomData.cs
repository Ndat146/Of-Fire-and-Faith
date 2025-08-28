using System.Collections.Generic;
using UnityEngine;

// Scriptable Object để lưu trữ thiết kế của một phòng.
// Tạo các asset này từ menu: Assets -> Create -> GameData -> Room Data
[CreateAssetMenu(fileName = "NewRoomData", menuName = "GameData/Room Data")]
[System.Serializable]
public class MusicTriggerRule
{
    [Tooltip("Tên bản nhạc trong AudioManager sẽ được phát")]
    public string musicNameToPlay;
    [Tooltip("Wave sẽ kích hoạt bản nhạc này")]
    public int waveToTrigger;
}
public class RoomData : ScriptableObject
{
    [Tooltip("Tên của phòng để dễ nhận biết")]
    public string roomName;

    [Tooltip("Danh sách các đợt tấn công trong phòng")]
    public List<WaveData> waves;

    [Header("Music Settings")]
    [Tooltip("Bản nhạc nền mặc định cho màn chơi này")]
    public string defaultGameplayMusic = "Background Gameplay";

    [Tooltip("Danh sách các quy tắc chuyển nhạc cho các wave đặc biệt")]
    public List<MusicTriggerRule> musicTriggers;

}
