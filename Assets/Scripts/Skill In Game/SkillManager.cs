using System.Collections.Generic;
using UnityEngine;

public class SkillManager : MonoBehaviour
{
    public List<SkillData> skillDatas = new List<SkillData>(); // Danh sách SkillData
    private Dictionary<string, SkillData> skillDataDict = new Dictionary<string, SkillData>(); // Từ điển để truy cập nhanh theo tên skill

    // Hàm để lấy SkillData theo tên kỹ năng
    public SkillData GetSkillData(string skillName)
    {
        if (skillDataDict.ContainsKey(skillName))
        {
            return skillDataDict[skillName];
        }
        else
        {
            Debug.LogWarning($"SkillData không tồn tại cho kỹ năng: {skillName}");
            return null;
        }
    }

    // Hàm khởi tạo SkillManager (có thể gán dữ liệu từ Inspector)
    private void Awake()
    {
        foreach (var skill in skillDatas)
        {
            skillDataDict[skill.skillName] = skill;
        }
    }
}
