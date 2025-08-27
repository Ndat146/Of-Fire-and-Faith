using UnityEngine;
using System.Collections.Generic;

// Enum định nghĩa các loại nâng cấp có thể có
public enum SkillUpgradeType
{
    UnlockSkill,         // Chỉ dùng để mở khóa một kỹ năng mới
    DamageMultiplier,    // Tăng hệ số nhân sát thương
    CooldownReduction,   // Giảm thời gian hồi chiêu (giây)
    HealAmount,          // Tăng lượng máu hồi
    BuffDuration,        // Tăng thời gian hiệu lực của buff (giây)
    AttackBuffMultiplier, // Tăng hệ số nhân sức mạnh của buff tấn công
    DashSpeedIncrease,    // Tăng tốc độ lướt
    DashDurationIncrease  // Tăng thời gian lướt
}

[CreateAssetMenu(fileName = "NewSkillNode", menuName = "GameData/Skill Tree Node")]
public class SkillTreeNodeData : ScriptableObject
{
    [Header("Information")]
    [Tooltip("ID độc nhất, viết liền không dấu. VD: 'heal_unlock', 'light_attack_dmg_1'")]
    public string nodeId;
    [Tooltip("Tên hiển thị cho người chơi")]
    public string skillName;
    [Tooltip("Mô tả chi tiết về nâng cấp")]
    [TextArea] public string description;
    public Sprite icon;

    [Header("Requirements & Cost")]
    [Tooltip("Cấp độ nhân vật yêu cầu để có thể nâng cấp")]
    public int requiredCharacterLevel = 1;
    [Tooltip("Số điểm kỹ năng cần để nâng cấp")]
    public int skillPointCost = 1;
    [Tooltip("Giới hạn cấp độ tối đa cho nâng cấp này")]
    public int maxLevel = 5;
    [Tooltip("Các node khác phải được mở khóa trước node này")]
    public List<SkillTreeNodeData> dependencies;

    [Header("Upgrade Effect")]
    [Tooltip("Loại chỉ số mà nâng cấp này ảnh hưởng")]
    public SkillUpgradeType upgradeType;
    [Tooltip("Giá trị cộng thêm cho mỗi cấp. VD: 0.1 cho 10% Dmg, 0.5 cho giảm 0.5s Cooldown")]
    public float upgradeValue;
    [Tooltip("(Tùy chọn) Kéo SkillData gốc mà nâng cấp này ảnh hưởng vào đây")]
    public SkillData targetSkillData; // Dùng để liên kết nâng cấp với kỹ năng
}