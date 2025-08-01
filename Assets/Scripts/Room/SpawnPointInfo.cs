using UnityEngine;

[System.Serializable]
public class SpawnPointInfo
{
    // THAY ĐỔI: Bỏ 'Vector3 position' và thay bằng 'int spawnPointIndex'
    [Tooltip("Chỉ số của điểm spawn trong danh sách 'Room Spawn Points' của RoomManager. Bắt đầu từ 0.")]
    public int spawnPointIndex;

    [Tooltip("Loại quái sẽ được spawn tại điểm này")]
    public MonsterData monsterToSpawn;
}