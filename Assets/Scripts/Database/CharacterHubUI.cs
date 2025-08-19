// File: CharacterHubUI.cs
using UnityEngine;

public class CharacterHubUI : MonoBehaviour
{
    [Header("Sub-Panels")]
    public GameObject statUpgradePanel;
    public GameObject skillTreePanel;

    // Hàm này được gọi khi panel được kích hoạt
    private void OnEnable()
    {
        // Mặc định luôn hiển thị panel Nâng cấp Chỉ số trước
        ShowStatPanel();
    }

    // Gán hàm này cho OnClick của nút "Upgrade_Tab_Button"
    public void ShowStatPanel()
    {
        statUpgradePanel.SetActive(true);
        skillTreePanel.SetActive(false);
        // Có thể thêm logic để thay đổi màu sắc của nút tab đang active
    }

    // Gán hàm này cho OnClick của nút "SkillTree_Tab_Button"
    public void ShowSkillTreePanel()
    {
        statUpgradePanel.SetActive(false);
        skillTreePanel.SetActive(true);
    }
}