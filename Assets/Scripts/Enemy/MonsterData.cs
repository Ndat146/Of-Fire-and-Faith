using UnityEngine;
using System.Collections.Generic;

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
    
    [Header("Combat Settings")]
    public int baseAttackDamage = 10;
    
    [Tooltip("Dữ liệu cho đòn tấn công của quái vật")]
    public AttackData attackData;
}