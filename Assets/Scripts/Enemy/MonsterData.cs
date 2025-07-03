using UnityEngine;
using System.Collections.Generic;

// Scriptable Object để lưu trữ dữ liệu cho mỗi loại quái vật.
// Tạo các asset này từ menu: Assets -> Create -> GameData -> Monster Data
[CreateAssetMenu(fileName = "NewMonsterData", menuName = "GameData/Monster Data")]
public class MonsterData : ScriptableObject
{
    [Tooltip("Tên của quái vật")]
    public string monsterName;

    [Tooltip("Prefab của quái vật sẽ được sinh ra")]
    public GameObject monsterPrefab;

    [Tooltip("Lượng máu cơ bản")]
    public float health;

    [Tooltip("Tốc độ di chuyển")]
    public float speed;
}