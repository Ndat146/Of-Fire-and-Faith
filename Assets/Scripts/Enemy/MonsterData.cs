// File: MonsterData.cs
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewMonsterData", menuName = "GameData/Monster Data")]
public class MonsterData : ScriptableObject
{
    [Tooltip("Tên của quái vật")]
    public string monsterName;

    [Tooltip("Prefab của quái vật sẽ được sinh ra")]
    public GameObject monsterPrefab;

    [Tooltip("Dữ liệu chỉ số cốt lõi (máu, tốc độ, sát thương...) của quái vật này")]
    public CharacterStats characterData;
    [Tooltip("Đánh dấu nếu đây là quái vật bay để Spawner xử lý khác đi")]
    public bool isFlying = false;
    
    [Header("Combat Settings")]
    [Tooltip("Danh sách các đòn đánh/kỹ năng mà quái vật này có thể sử dụng")]
    public SkillData[] skills;
    [Header("Rewards")] // <<< THÊM MỚI >>>
    [Tooltip("Lượng điểm nhận được khi hạ gục")]
    public int scoreValue = 10;
    [Tooltip("Lượng vàng nhận được khi hạ gục")]
    public int goldValue = 5;

    [Header("Special Settings")]
    [Tooltip("Đánh dấu nếu đây là một Boss")]
    public bool isBoss = false;

    [Tooltip("Lượng EXP nhận được khi tiêu diệt quái")]
    public int expReward = 20;

}