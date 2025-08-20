using UnityEngine;

[CreateAssetMenu(fileName = "NewProgressionData", menuName = "GameData/Character Progression Data")]
public class CharacterProgressionData : ScriptableObject
{
    [Header("Leveling")]
    [Tooltip("Công thức tính EXP cần cho mỗi cấp. Ví dụ: baseExp * level^1.1")]
    public int baseExpToLevelUp = 100;
    public float expPower = 1.1f;

    [Header("Stat Upgrades")]
    [Tooltip("Lượng HP cộng thêm cho mỗi cấp nâng cấp.")]
    public int hpPerLevel = 15;
    [Tooltip("Chi phí vàng gốc để nâng cấp HP.")]
    public int hpBaseCost = 50;

    [Tooltip("Lượng ATK cộng thêm cho mỗi cấp nâng cấp.")]
    public int atkPerLevel = 3;
    [Tooltip("Chi phí vàng gốc để nâng cấp ATK.")]
    public int atkBaseCost = 75;
    
    [Tooltip("Tốc độ cộng thêm cho mỗi cấp nâng cấp.")]
    public float spdPerLevel = 0.2f;
    [Tooltip("Chi phí vàng gốc để nâng cấp SPD.")]
    public int spdBaseCost = 100;

    [Header("Upgrade Limits & Cost Scaling")]
    [Tooltip("Cấp độ tối đa có thể nâng cấp cho mỗi chỉ số")]
    public int maxStatLevel = 50;
    
    [Tooltip("Đồ thị chi phí nâng cấp. Trục X là cấp độ hiện tại (từ 0), Trục Y là hệ số nhân với chi phí gốc.")]
    public AnimationCurve costCurve = AnimationCurve.EaseInOut(0, 1, 50, 100); // Mặc định: tại cấp 0 nhân 1, tại cấp 50 nhân 100

    /// <summary>
    /// Tính lượng EXP cần để lên cấp tiếp theo.
    /// </summary>
    public int GetExpForLevel(int level)
    {
        return Mathf.FloorToInt(baseExpToLevelUp * Mathf.Pow(level, expPower));
    }

    /// <summary>
    /// Tính chi phí nâng cấp chỉ số dựa trên đồ thị.
    /// </summary>
    public int GetStatUpgradeCost(int baseCost, int currentLevel)
    {
        // Dùng đồ thị để lấy hệ số nhân tại cấp độ hiện tại
        float curveMultiplier = costCurve.Evaluate(currentLevel);
        return Mathf.FloorToInt(baseCost * curveMultiplier);
    }
}