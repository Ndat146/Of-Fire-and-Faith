using System.Collections.Generic;
using UnityEngine;
[System.Serializable]
public class WaveData
{
    [Tooltip("Tên của đợt tấn công để dễ nhận biết")]
    public string waveName;
    
    [Tooltip("Danh sach các điểm spawn và loại qui cho đợt này")]
    public List<SpawnPointInfo> spawnPointsInWave;
}
