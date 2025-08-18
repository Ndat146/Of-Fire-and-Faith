// File: SkillTreeNodeData.cs
using UnityEngine;
using System.Collections.Generic;

public enum SkillUpgradeType
{
    UnlockSkill,
    DamageMultiplier,
    CooldownReduction,
    KnockbackForce,
    HealAmount,
    BuffDuration
}

[CreateAssetMenu(fileName = "NewSkillNode", menuName = "GameData/Skill Tree Node")]
public class SkillTreeNodeData : ScriptableObject
{
    [Tooltip("ID độc nhất, ví dụ: light_cut_damage_1")]
    public string nodeId;
    public string skillName;
    [TextArea] public string description;
    public Sprite icon;

    [Header("Requirements")]
    public int requiredCharacterLevel = 1;
    public int skillPointCost = 1;
    [Tooltip("Các node ID khác phải được mở khóa trước node này.")]
    public List<SkillTreeNodeData> dependencies;

    [Header("Upgrade Effect")]
    public SkillUpgradeType upgradeType;
    public float upgradeValue;
}