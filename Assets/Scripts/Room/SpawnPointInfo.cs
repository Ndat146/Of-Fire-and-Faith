using UnityEngine;
[System.Serializable]
    public class SpawnPointInfo
    {
        [Tooltip("Vị trí sẽ spawn quái trong phòng (tọa độ local)")]
        public Vector3 position;

        [Tooltip("Loại quái sẽ được spawn tại điểm này")]
        public MonsterData monsterToSpawn;
    }
