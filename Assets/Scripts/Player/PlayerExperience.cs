using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;
using System.Collections;

public class PlayerExperience : MonoBehaviour
{
    [Header("EXP Settings")]
    public int currentExp = 0;
    public int level = 1;
    public int expToNextLevel = 100;

    [Header("Skill Data")]
    public List<SkillData> availableSkills = new List<SkillData>();

    // Lưu trữ cấp độ hiện tại của từng kỹ năng
    private Dictionary<string, int> skillLevels = new Dictionary<string, int>();

    [Header("References")]
    [SerializeField] private GameObject playerPrefab; // Kéo thả prefab Player từ Project
    [SerializeField] private GameObject skillPanel; // Kéo thả SkillPanel111 từ Scene
    [SerializeField] private Button[] skillButtons; // Kéo thả 3 Button từ SkillPanel111
    private GameObject playerInstance; // Instance Player sau khi spawn
    private Slider expBar; // Tìm động ExpBarSlider
    private TextMeshProUGUI levelText; // Tìm động Level

    private bool hasDoubleJump = false;
    private Queue<int> pendingSkillLevels = new Queue<int>();
    private bool isChoosingSkill = false;


    // Danh sách các kỹ năng và chỉ số
    private List<string> allSkills = new List<string>
    {
        "Fireball", "Ice Blast", "Frostbite"
    };

    private List<string> allStats = new List<string>
    {
        "Health", "Regen", "Speed", "Damage", "Double Jump"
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
        else
        {
            skillPanel.SetActive(false);
        }

        if (skillButtons == null || skillButtons.Length < 3)
        {
            Debug.LogError($"skillButtons cần ít nhất 3 Button, chỉ tìm thấy {(skillButtons != null ? skillButtons.Length : 0)}! Vui lòng kéo thả 3 Button từ SkillPanel111 vào trường skillButtons trong Inspector của " + gameObject.name);
        }
        else
        {
            Debug.Log($"Tìm thấy {skillButtons.Length} Button trong skillButtons: {string.Join(", ", skillButtons.Select(b => b.name))}");
            for (int i = 0; i < skillButtons.Length; i++)
            {
                var textComponent = skillButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
                if (textComponent == null)
                {
                    Debug.LogWarning($"Button {skillButtons[i].name} không có TextMeshProUGUI! Vui lòng thêm TextMeshProUGUI vào Button.");
                }
            }
        }

        UpdateUI();
    }

    [System.Obsolete]
    private void Update()
    {
        if (playerInstance == null && playerPrefab != null)
        {
            playerInstance = FindObjectOfType<PlayerCombat>()?.gameObject;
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

        while (currentExp >= expToNextLevel)
        {
            LevelUp(); // ✅ Lặp lại cho mỗi cấp đạt được
        }

        if (pendingSkillLevels.Count > 0 && !isChoosingSkill)
        {
            StartCoroutine(HandleSkillSelectionQueue());
        }

        UpdateUI();
    }

    private IEnumerator HandleSkillSelectionQueue()
    {
        isChoosingSkill = true;

        // Tiến hành chọn kỹ năng cho mỗi cấp trong hàng đợi
        while (pendingSkillLevels.Count > 0)
        {
            int levelToChoose = pendingSkillLevels.Dequeue();  // Lấy cấp độ tiếp theo trong hàng đợi
            Debug.Log($"Đang chọn kỹ năng cho cấp {levelToChoose}");

            // Chọn kỹ năng cho cấp độ hiện tại
            ShowSkillSelection();

            // Đợi cho đến khi skill panel bị đóng
            yield return new WaitUntil(() => !skillPanel.activeSelf);

            // Đảm bảo có một khoảng thời gian chờ nhỏ trước khi chọn kỹ năng cho cấp tiếp theo
            yield return new WaitForSeconds(0.1f);
        }

        isChoosingSkill = false;  // Đặt lại trạng thái sau khi hoàn tất chọn kỹ năng
    }


    private void LevelUp()
    {
        level++;
        currentExp -= expToNextLevel;
        expToNextLevel += 50;
        Debug.Log($"Player lên cấp {level}, currentExp = {currentExp}, expToNextLevel = {expToNextLevel}");

        // Thêm cấp vào hàng đợi để chọn skill sau khi level up
        if (!pendingSkillLevels.Contains(level))  // Kiểm tra xem cấp đã có trong hàng đợi chưa
        {
            pendingSkillLevels.Enqueue(level);
        }
        UpdateUI();
    }


    private void ShowSkillSelection()
    {
        Time.timeScale = 0f;
        Debug.Log("ShowSkillSelection được gọi");

        if (skillPanel == null)
        {
            Debug.LogError("skillPanel chưa được gán! Vui lòng kéo thả GameObject 'SkillPanel111' từ Scene vào trường skillPanel trong Inspector của " + gameObject.name);
            return;
        }

        if (skillButtons == null || skillButtons.Length < 3)
        {
            Debug.LogError($"skillButtons cần ít nhất 3 Button, chỉ tìm thấy {(skillButtons != null ? skillButtons.Length : 0)}! Vui lòng kéo thả 3 Button từ SkillPanel111 vào trường skillButtons trong Inspector của " + gameObject.name);
            return;
        }

        // Loại bỏ "Double Jump" nếu đã chọn
        List<string> availableSkills = new List<string>(allSkills);
        if (hasDoubleJump) // Kiểm tra nếu Double Jump đã được chọn
        {
            availableSkills.Remove("Double Jump (Nhảy đôi)"); // Loại bỏ "Double Jump"
        }

        List<string> basicStats = new List<string>
    {
        "Health", "Regen", "Speed", "Damage"
    };

        List<string> skillsWithLevels = new List<string>
    {
        "Fireball", "Ice Blast", "Frostbite" // Thêm các skill có cấp độ vào đây
    };

        selectedSkills = GetRandomSkills(3, basicStats, skillsWithLevels);
        Debug.Log($"Chọn 3 skill: {string.Join(", ", selectedSkills)}");

        // Kiểm tra xem danh sách có đủ phần tử không
        if (selectedSkills.Count < 3)
        {
            Debug.LogError($"Danh sách selectedSkills có {selectedSkills.Count} phần tử, nhưng cần ít nhất 3!");
            return;
        }

        skillPanel.SetActive(true);
        Debug.Log($"SkillPanel111 được bật: active = {skillPanel.activeSelf}, position = {skillPanel.GetComponent<RectTransform>().anchoredPosition}, scale = {skillPanel.transform.localScale}");

        for (int i = 0; i < skillButtons.Length && i < selectedSkills.Count; i++)
        {
            int index = i;
            var textComponent = skillButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
            if (textComponent != null)
            {
                string skillName = selectedSkills[i];
                int skillLevel = 1; // Mặc định là cấp độ 1

                if (skillLevels.ContainsKey(skillName))
                {
                    skillLevel = skillLevels[skillName] + 1; // Cập nhật cấp độ hiện tại
                }

                textComponent.text = $"{skillName}";
                Debug.Log($"Button {skillButtons[i].name} hiển thị skill: {selectedSkills[i]}, active = {skillButtons[i].gameObject.activeSelf}");
            }
            else
            {
                Debug.LogWarning($"Button {skillButtons[i].name} không có TextMeshProUGUI! Vui lòng thêm TextMeshProUGUI vào Button.");
            }

            skillButtons[i].onClick.RemoveAllListeners();
            skillButtons[i].onClick.AddListener(() => SelectSkill(index));
            Debug.Log($"Gắn sự kiện OnClick cho Button {skillButtons[i].name}");
        }
    }

    private List<string> GetRandomSkills(int count, List<string> stats, List<string> skillNames)
    {
        List<string> options = new List<string>();

        // ✅ Thêm các chỉ số cơ bản (không có cấp độ)
        options.AddRange(stats);

        // ✅ Xử lý các kỹ năng có cấp độ (Fireball, Ice Blast, Frostbite...)
        foreach (string skillName in skillNames)
        {
            // Nếu đã học kỹ năng này, lấy cấp độ tiếp theo
            int currentLevel = skillLevels.ContainsKey(skillName) ? skillLevels[skillName] : 0;

            // Chỉ thêm vào danh sách nếu chưa đạt cấp 3
            if (currentLevel < 3)
            {
                int nextLevel = currentLevel + 1;
                options.Add($"{skillName} Lv{nextLevel}");
            }
        }

        // ✅ Trộn ngẫu nhiên và lấy tối đa `count` skill
        return options.OrderBy(x => Random.value).Take(Mathf.Min(count, options.Count)).ToList();
    }

    private void SelectSkill(int skillIndex)
    {
        if (skillIndex >= selectedSkills.Count) return;

        string chosenSkill = selectedSkills[skillIndex];
        Debug.Log($"Chọn skill: {chosenSkill}");

        if (playerInstance == null)
        {
            Debug.LogWarning("playerInstance là null! Không thể áp dụng skill. Đảm bảo Player đã được spawn.");
            CloseSkillPanel();
            return;
        }

        PlayerCombat combat = playerInstance.GetComponent<PlayerCombat>();
        PlayerMovement movement = playerInstance.GetComponent<PlayerMovement>();
        HealthSystem health = playerInstance.GetComponent<HealthSystem>();

        if (combat == null)
        {
            Debug.LogWarning("Player không có PlayerCombat component! Một số skill sẽ không hoạt động.");
        }
        if (movement == null)
        {
            Debug.LogWarning("Player không có PlayerMovement component! Một số skill sẽ không hoạt động.");
        }
        if (health == null)
        {
            Debug.LogWarning("Player không có HealthSystem component! Skill Heal sẽ không hoạt động.");
        }
        // ✅ Nếu là kỹ năng có cấp độ (vd: "Fireball Lv1")
        if (chosenSkill.Contains("Lv"))
        {
            string[] parts = chosenSkill.Split(new string[] { " Lv" }, System.StringSplitOptions.None);
            string baseSkillName = parts[0];
            int selectedLevel = int.Parse(parts[1]);

            if (!skillLevels.ContainsKey(baseSkillName))
                skillLevels[baseSkillName] = 0;

            skillLevels[baseSkillName] = Mathf.Max(skillLevels[baseSkillName], selectedLevel);
            Debug.Log($"{baseSkillName}: Cập nhật cấp độ lên {skillLevels[baseSkillName]}");

            // 🚀 Sau này bạn có thể xử lý thêm hiệu ứng kỹ năng tại đây
        }
        else
        {
            // ✅ Xử lý các chỉ số không có cấp độ
            switch (chosenSkill)
            {
                case "Health":
                    if (health != null)
                    {
                        int newMaxHealth = health.GetMaxHealth() + 50;
                        health.SetMaxHealth(newMaxHealth);
                        Debug.Log($"Hyperemia: Tăng maxHealth lên {newMaxHealth}, currentHealth vẫn là {health.currentHealth}");
                    }
                    break;

                case "Regen":
                    if (health != null)
                    {
                        health.Heal(50);
                        Debug.Log("Heal: Hồi 50 HP");
                    }
                    break;

                case "Speed":
                    if (movement != null)
                    {
                        movement.runSpeed += 2f;
                        Debug.Log($"Speed Boost: runSpeed tăng lên {movement.runSpeed}");
                    }
                    break;

                case "Damage":
                    if (combat != null)
                    {
                        combat.stats.baseAttackDamage += 10;
                        Debug.Log($"Increase damage: baseAttackDamage tăng lên {combat.stats.baseAttackDamage}");
                    }
                    break;

                case "Double Jump":
                    if (movement != null)
                    {
                        movement.SetMaxJumpCount(2);
                        hasDoubleJump = true;
                        Debug.Log("Double Jump: Kích hoạt nhảy đôi");
                        allSkills.Remove("Double Jump (Nhảy đôi)");
                    }
                    break;

                default:
                    Debug.LogWarning($"Không có xử lý cho skill: {chosenSkill}");
                    break;
            }
        }
    

        CloseSkillPanel();
        Time.timeScale = 1f;
    }

    public void ApplySkillUpgrade(string skillName, int level)
    {
        switch (skillName)
        {
            case "Fireball":
                // Thực hiện thay đổi hiệu ứng hoặc sát thương của Fireball theo cấp độ
                break;

            case "Ice Blast":
                // Thực hiện thay đổi hiệu ứng hoặc sát thương của Ice Blast theo cấp độ
                break;

            case "Frostbite":
                // Thực hiện thay đổi hiệu ứng hoặc sát thương của Frostbite theo cấp độ
                break;

            default:
                break;
        }
    }


    public void CloseSkillPanel()
    {
        if (skillPanel != null)
        {
            skillPanel.SetActive(false);
            Debug.Log($"SkillPanel111 được tắt: active = {skillPanel.activeSelf}");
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
