using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class PlayerExperience : MonoBehaviour
{
    [Header("EXP Settings")]
    public int currentExp = 0;
    public int level = 1;
    public int expToNextLevel = 100;

    [Header("References")]
    [SerializeField] private GameObject playerPrefab; // Kéo thả prefab Player từ Project
    [SerializeField] private GameObject skillPanel; // Kéo thả SkillPanel111 từ Scene
    [SerializeField] private Button[] skillButtons; // Kéo thả 3 Button từ SkillPanel111
    private GameObject playerInstance; // Instance Player sau khi spawn
    private Slider expBar; // Tìm động ExpBarSlider
    private TextMeshProUGUI levelText; // Tìm động Level

    // Danh sách 5 skill cố định
    private List<string> allSkills = new List<string>
    {
        "Quick cut (Chém nhanh)",
        "Heal (Hồi máu)",
        "Speed Boost (Tăng tốc độ)",
        "Increase damage (Tăng sát thương)",
        "Double Jump (Nhảy đôi)"
    };

    // Lưu skill được chọn khi level up
    private List<string> selectedSkills;

    private void Start()
    {
        // Tìm UI trong Scene
        expBar = GameObject.Find("ExpBarSlider")?.GetComponent<Slider>();
        levelText = GameObject.Find("Level")?.GetComponent<TextMeshProUGUI>();

        // Log lỗi nếu không tìm thấy UI
        if (expBar == null) Debug.LogError("Không tìm thấy GameObject 'ExpBarSlider' trong Scene! Vui lòng thêm Slider tên 'ExpBarSlider' vào Canvas.");
        if (levelText == null) Debug.LogError("Không tìm thấy GameObject 'Level' (TextMeshProUGUI) trong Scene! Vui lòng thêm TextMeshProUGUI tên 'Level' vào Canvas.");

        // Kiểm tra các tham chiếu kéo thả
        if (playerPrefab == null) Debug.LogError("playerPrefab chưa được gán! Vui lòng kéo thả prefab Player từ Project vào trường playerPrefab trong Inspector của " + gameObject.name);
        if (skillPanel == null) Debug.LogError("skillPanel chưa được gán! Vui lòng kéo thả GameObject 'SkillPanel111' từ Scene vào trường skillPanel trong Inspector của " + gameObject.name);
        if (skillButtons == null || skillButtons.Length < 3)
        {
            Debug.LogError($"skillButtons cần ít nhất 3 Button, chỉ tìm thấy {(skillButtons != null ? skillButtons.Length : 0)}! Vui lòng kéo thả 3 Button từ SkillPanel111 vào trường skillButtons trong Inspector của " + gameObject.name);
        }
        else
        {
            Debug.Log($"Tìm thấy {skillButtons.Length} Button trong skillButtons: {string.Join(", ", skillButtons.Select(b => b.name))}");
            // Kiểm tra TextMeshProUGUI của Button
            for (int i = 0; i < skillButtons.Length; i++)
            {
                var textComponent = skillButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
                if (textComponent == null)
                {
                    Debug.LogWarning($"Button {skillButtons[i].name} không có TextMeshProUGUI! Vui lòng thêm TextMeshProUGUI vào Button.");
                }
            }
        }

        // Kiểm tra trạng thái ban đầu của skillPanel
        if (skillPanel != null)
        {
            Debug.Log($"SkillPanel ban đầu: active = {skillPanel.activeSelf}, position = {skillPanel.GetComponent<RectTransform>().anchoredPosition}, scale = {skillPanel.transform.localScale}");
            skillPanel.SetActive(false);
        }

        UpdateUI();
    }

    [System.Obsolete]
    private void Update()
    {
        // Tìm instance Player nếu chưa có
        if (playerInstance == null && playerPrefab != null)
        {
            playerInstance = FindObjectOfType<PlayerCombat>()?.gameObject; // Giả sử Player có PlayerCombat
            if (playerInstance == null)
            {
                Debug.LogWarning("Không tìm thấy instance Player trong Scene! Đảm bảo Player đã được spawn từ prefab.");
            }
            else
            {
                Debug.Log($"Tìm thấy instance Player: {playerInstance.name}");
            }
        }
    }

    public void AddExperience(int amount)
    {
        Debug.Log($"AddExperience: thêm {amount} EXP, currentExp = {currentExp}, expToNextLevel = {expToNextLevel}");
        currentExp += amount;

        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }

        UpdateUI();
    }

    private void LevelUp()
    {
        level++;
        currentExp -= expToNextLevel;
        expToNextLevel += 50;
        Debug.Log($"Player lên cấp {level}, currentExp = {currentExp}, expToNextLevel = {expToNextLevel}");

        // Hiển thị bảng skill
        ShowSkillSelection();

        UpdateUI();
    }

    private void ShowSkillSelection()
    {
        Debug.Log("ShowSkillSelection được gọi");

        // Kiểm tra skillPanel và skillButtons
        if (skillPanel == null)
        {
            Debug.LogError("skillPanel chưa được gán! Vui lòng kéo thả GameObject 'SkillPanel' từ Scene vào trường skillPanel trong Inspector của " + gameObject.name);
            return;
        }
        if (skillButtons == null || skillButtons.Length < 3)
        {
            Debug.LogError($"skillButtons cần ít nhất 3 Button, chỉ tìm thấy {(skillButtons != null ? skillButtons.Length : 0)}! Vui lòng kéo thả 3 Button từ SkillPanel111 vào trường skillButtons trong Inspector của " + gameObject.name);
            return;
        }

        // Chọn ngẫu nhiên 3 skill
        selectedSkills = GetRandomSkills(3);
        Debug.Log($"Chọn 3 skill: {string.Join(", ", selectedSkills)}");

        // Hiển thị panel và cập nhật Button
        skillPanel.SetActive(true);
        Debug.Log($"SkillPanel được bật: active = {skillPanel.activeSelf}, position = {skillPanel.GetComponent<RectTransform>().anchoredPosition}, scale = {skillPanel.transform.localScale}");

        for (int i = 0; i < skillButtons.Length && i < selectedSkills.Count; i++)
        {
            int index = i; // Lưu index cho lambda
            var textComponent = skillButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
            if (textComponent != null)
            {
                textComponent.text = selectedSkills[i]; // Cập nhật text
                Debug.Log($"Button {skillButtons[i].name} hiển thị skill: {selectedSkills[i]}, active = {skillButtons[i].gameObject.activeSelf}");
            }
            else
            {
                Debug.LogWarning($"Button {skillButtons[i].name} không có TextMeshProUGUI! Vui lòng thêm TextMeshProUGUI vào Button.");
            }
            skillButtons[i].onClick.RemoveAllListeners(); // Xóa listener cũ
            skillButtons[i].onClick.AddListener(() => SelectSkill(index)); // Gắn sự kiện
            Debug.Log($"Gắn sự kiện OnClick cho Button {skillButtons[i].name}");
        }

        // Tùy chọn: Dừng game
        // Time.timeScale = 0;
    }

    private List<string> GetRandomSkills(int count)
    {
        return allSkills.OrderBy(x => Random.value).ToList().GetRange(0, Mathf.Min(count, allSkills.Count));
    }

    private void SelectSkill(int skillIndex)
    {
        if (skillIndex >= selectedSkills.Count) return;

        string chosenSkill = selectedSkills[skillIndex];
        Debug.Log($"Chọn skill: {chosenSkill}");

        // Xử lý effect của skill
        switch (chosenSkill)
        {
            case "Quick cut (Chém nhanh)":
                Debug.Log("TChém nhanh!");
                break;
            case "Heal (Hồi máu)":
                Debug.Log("Hồi 50 HP!");
                break;
            case "Speed Boost (Tăng tốc độ)":
                if (playerInstance != null)
                {
                    var combat = playerInstance.GetComponent<PlayerCombat>();
                    if (combat != null) combat.moveSpeed += 2f; // Giả sử PlayerCombat có moveSpeed
                    else Debug.LogWarning("Player không có PlayerCombat component!");
                }
                break;
            case "Increase damage (Tăng sát thương)":
                Debug.Log("Tăng sát thương!");
                break;
            case "Double Jump (Nhảy đôi)":
                Debug.Log("Kích hoạt nhảy đôi!");
                break;
        }

        // Đóng panel sau khi chọn
        CloseSkillPanel();
    }

    public void CloseSkillPanel()
    {
        if (skillPanel != null)
        {
            skillPanel.SetActive(false);
            Debug.Log($"SkillPanel được tắt: active = {skillPanel.activeSelf}");
            // Time.timeScale = 1; // Nếu bạn dừng time
        }
    }

    private void UpdateUI()
    {
        if (expBar != null)
        {
            expBar.maxValue = expToNextLevel;
            expBar.value = currentExp;
            Debug.Log($"Cập nhật ExpBar: value = {expBar.value}, maxValue = {expBar.maxValue}");
        }

        if (levelText != null)
        {
            levelText.text = " " + level;
            Debug.Log($"Cập nhật Level Text: {levelText.text}");
        }
    }
}