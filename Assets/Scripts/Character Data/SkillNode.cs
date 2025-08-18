// Tạo một file mới, ví dụ SkillNode.cs

using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class SkillNode
{
    public string skillID; // Tên định danh duy nhất, ví dụ: "Attack_Plus_5_Percent"
    public string description;
    public Sprite icon;
    public int requiredSkillPoints = 1;
    public List<string> prerequisiteSkillIDs; // Các ID của skill cần mở khóa trước
}

// Tạo một file mới, ví dụ SkillTreeData.cs
[CreateAssetMenu(fileName = "NewSkillTree", menuName = "GameData/Skill Tree")]
public class SkillTreeData : ScriptableObject
{
    public List<SkillNode> allSkillNodes;
}