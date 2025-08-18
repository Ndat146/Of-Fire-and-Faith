// File: CharacterProgressionData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewProgressionData", menuName = "GameData/Character Progression Data")]
public class CharacterProgressionData : ScriptableObject
{
    [Header("Leveling")]
    [Tooltip("Lượng EXP cơ bản cần để lên cấp. Công thức: exp = baseExp * level.")]
    public int baseExpToLevelUp = 100;

    [Header("Stat Upgrades")]
    [Tooltip("Lượng HP cộng thêm cho mỗi cấp nâng cấp.")]
    public int hpPerLevel = 15;
    [Tooltip("Chi phí vàng cơ bản để nâng cấp HP.")]
    public int hpBaseCost = 50;

    [Tooltip("Lượng ATK cộng thêm cho mỗi cấp nâng cấp.")]
    public int atkPerLevel = 3;
    [Tooltip("Chi phí vàng cơ bản để nâng cấp ATK.")]
    public int atkBaseCost = 75;
    
    [Tooltip("Tốc độ cộng thêm cho mỗi cấp nâng cấp.")]
    public float spdPerLevel = 0.2f;
    [Tooltip("Chi phí vàng cơ bản để nâng cấp SPD.")]
    public int spdBaseCost = 100;
    
    [Tooltip("Hệ số nhân cho chi phí nâng cấp. Công thức: cost = baseCost * costMultiplier^level")]
    public float costMultiplier = 1.2f;

    // Các hàm tính toán
    public int GetExpForLevel(int level)
    {
        return baseExpToLevelUp * level;
    }

    public int GetStatUpgradeCost(int baseCost, int currentLevel)
    {
        return Mathf.FloorToInt(baseCost * Mathf.Pow(costMultiplier, currentLevel));
    }
}