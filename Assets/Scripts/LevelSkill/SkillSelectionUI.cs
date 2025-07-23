using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class SkillSelectionUI : MonoBehaviour
{
    public LevelSystem levelSystem;
    public GameObject skillSelectionPanel; // Panel chứa bảng chọn skill
    public Button[] skillButtons; // 3 button cho 3 skill
    public TextMeshProUGUI[] skillTexts; // Text trên mỗi button
    public List<Skill> availableSkills; // Danh sách skill (hiện tại trống)

    // Danh sách tên skill cố định (placeholder)
    private string[] skillNames = { "Fireball", "Ice Blast", "Thunder Strike" };

    private void Start()
    {
        // Ẩn panel khi bắt đầu
        skillSelectionPanel.SetActive(false);

        // Đăng ký sự kiện lên level
        levelSystem.OnLevelUp += ShowSkillSelection;
    }

    private void ShowSkillSelection(int newLevel)
    {
        // Hiển thị panel
        skillSelectionPanel.SetActive(true);

        // Gán tên skill cố định cho 3 thẻ
        for (int i = 0; i < skillButtons.Length; i++)
        {
            int skillIndex = i;
            skillTexts[i].text = skillNames[i]; // Gán tên từ skillNames
            skillButtons[i].onClick.RemoveAllListeners();
            skillButtons[i].onClick.AddListener(() => SelectSkill(skillIndex));
        }
    }

    private void SelectSkill(int skillIndex)
    {
        Debug.Log($"Đã chọn {skillNames[skillIndex]}");
        // Ẩn panel và tiếp tục game
        skillSelectionPanel.SetActive(false);
        levelSystem.ResumeGame();
    }
}