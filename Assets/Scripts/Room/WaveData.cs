// File: WaveData.cs
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WaveData
{
    [Tooltip("Tên của đợt tấn công để dễ nhận biết")]
    public string waveName;

    // ✨ THAY ĐỔI TỪ List<SpawnPointInfo> THÀNH List<MonsterSpawnInfo>
    [Tooltip("Danh sách các loại quái và số lượng của chúng trong đợt này")]
    public List<MonsterSpawnInfo> monstersInWave;
}