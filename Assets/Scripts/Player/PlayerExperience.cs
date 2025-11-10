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

    [Header("Skill Settings")]
    public FireballSkill fireballSkill; // Kéo thả FireballSkill vào đây từ Inspector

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

        // ✅ Mỗi cấp lên, tăng Health & Regen theo cấp
        if (playerInstance != null)
        {
            HealthSystem health = playerInstance.GetComponent<HealthSystem>();
            if (health != null)
            {
                // --- Tăng Max Health (Health) ---
                int addMaxHealthPerLevel = 100; // tăng 100 máu tối đa mỗi cấp
                int newMaxHealth = health.GetMaxHealth() + addMaxHealthPerLevel;
                health.SetMaxHealth(newMaxHealth);
                Debug.Log($"[LEVEL UP] +{addMaxHealthPerLevel} MaxHP. MaxHP hiện tại: {newMaxHealth}");

                // --- Hồi máu tức thì (Regen) ---
                int healAmountPerLevel = 200; // hồi 100 HP mỗi cấp
                health.Heal(healAmountPerLevel);
                Debug.Log($"[LEVEL UP] +{healAmountPerLevel} HP hồi tức thì (Regen). Current HP: {health.currentHealth}/{health.GetMaxHealth()}");
            }
            else
            {
                Debug.LogWarning("Không tìm thấy HealthSystem trên PlayerInstance!");
            }
        }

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
        if (hasDoubleJump)
        {
            availableSkills.Remove("Double Jump (Nhảy đôi)");
        }

        List<string> basicStats = new List<string>
    {
        "Health", "Regen", "Speed", "Damage"
    };

        List<string> skillsWithLevels = new List<string>
    {
        "Fireball", "Ice Blast", "Frostbite"
    };

        selectedSkills = GetRandomSkills(3, basicStats, skillsWithLevels);
        Debug.Log($"Chọn 3 skill: {string.Join(", ", selectedSkills)}");

        if (selectedSkills.Count < 3)
        {
            Debug.LogError($"Danh sách selectedSkills có {selectedSkills.Count} phần tử, nhưng cần ít nhất 3!");
            return;
        }

        skillPanel.SetActive(true);

        for (int i = 0; i < skillButtons.Length && i < selectedSkills.Count; i++)
        {
            int index = i;
            var textComponent = skillButtons[i].GetComponentInChildren<TextMeshProUGUI>(true);
            if (textComponent != null)
            {
                string skillName = selectedSkills[i];
                string description = "";

                if (skillName.Contains("Lv"))
                {
                    description = "(Upgrade)";
                }
                else
                {
                    switch (skillName)
                    {
                        case "Health":
                            int addMaxHealthPerLevel = 100; // ✅ khớp với giá trị thật trong LevelUp()
                            description = $"+{addMaxHealthPerLevel} Max HP";
                            break;

                        case "Regen":
                            int healAmountPerLevel = 200; // ✅ khớp với giá trị hồi tức thì
                            description = $"+{healAmountPerLevel} Heal (Instant)";
                            break;
                        case "Speed":
                            description = "+2 Move Speed";
                            break;
                        case "Damage":
                            description = "+3 Base Damage";
                            break;
                        default:
                            if (skillName.Contains("Lv"))
                            {
                                description = "(Upgrade)";
                            }
                            break;
                    }
                }

                // Gán text + mô tả với xuống dòng
                textComponent.text = $"{skillName}\n\n<size=80%><color=#AAAAAA>{description}</color></size>";
                textComponent.color = Color.cyan;
            }
            else
            {
                Debug.LogWarning($"Button {skillButtons[i].name} không có TextMeshProUGUI! Vui lòng thêm TextMeshProUGUI vào Button.");
            }

            skillButtons[i].onClick.RemoveAllListeners();
            skillButtons[i].onClick.AddListener(() => SelectSkill(index));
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

            // Nâng cấp kỹ năng
            UpgradeSkill(baseSkillName, selectedLevel);


            // 🚀 Xử lý hiệu ứng kỹ năng Fireball:
            if (baseSkillName == "Fireball")
            {
                FireballSkill fireballSkill = playerInstance.GetComponent<FireballSkill>();
                if (fireballSkill != null)
                {
                    // Gọi phương thức Activate của FireballSkill, truyền SkillData
                    fireballSkill.Activate(playerInstance, new SkillData { skillName = "Fireball", projectileSpeed = 10f });
                }
            }
            // 🚀 Sau này bạn có thể xử lý thêm hiệu ứng kỹ năng tại đây
            ApplySkillUpgrade(baseSkillName, skillLevels[baseSkillName]);
        }
        else
        {
            // ✅ Xử lý các chỉ số không có cấp độ
            switch (chosenSkill)
            {
                case "Health":
                    if (health != null)
                    {
                        int newMaxHealth = health.GetMaxHealth() + 100;
                        health.SetMaxHealth(newMaxHealth);
                        Debug.Log($"Hyperemia: Tăng maxHealth lên {newMaxHealth}, currentHealth vẫn là {health.currentHealth}");
                    }
                    break;

                case "Regen":
                    if (health != null)
                    {
                        health.Heal(200);
                        Debug.Log("Heal: Hồi 200 HP");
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
                switch (level)
                {
                    case 1:
                        // Cập nhật hiệu ứng và sát thương của Fireball Lv1
                        Debug.Log("Fireball Lv1: Tăng sát thương, tốc độ bay...");
                        break;
                    case 2:
                        // Cập nhật hiệu ứng và sát thương của Fireball Lv2
                        Debug.Log("Fireball Lv2: Tăng sát thương, thêm hiệu ứng...");
                        break;
                    case 3:
                        // Cập nhật hiệu ứng và sát thương của Fireball Lv3
                        Debug.Log("Fireball Lv3: Tăng sát thương tối đa...");
                        break;
                }
                break;

            case "Ice Blast":
                switch (level)
                {
                    case 1:
                        // Cập nhật hiệu ứng và sát thương của Ice Blast Lv1
                        Debug.Log("Ice Blast Lv1: Tăng sát thương...");
                        break;
                    case 2:
                        // Cập nhật hiệu ứng và sát thương của Ice Blast Lv2
                        Debug.Log("Ice Blast Lv2: Thêm làm chậm...");
                        break;
                    case 3:
                        // Cập nhật hiệu ứng và sát thương của Ice Blast Lv3
                        Debug.Log("Ice Blast Lv3: Tăng phạm vi và sát thương...");
                        break;
                }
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
    public int GetSkillLevel(string skillName)
    {
        if (skillLevels.TryGetValue(skillName, out int level))
        {
            return level;
        }
        return 0;
    }

    // Hàm để nâng cấp kỹ năng (có thể được gọi khi người chơi lên cấp hoặc thông qua giao diện người dùng)
    public void UpgradeSkill(string skillName, int level)
    {
        if (!skillLevels.ContainsKey(skillName))
        {
            skillLevels.Add(skillName, 0); // Nếu kỹ năng chưa tồn tại, thêm vào với cấp độ 0
        }

        // Nâng cấp kỹ năng lên cấp độ mới
        skillLevels[skillName] = Mathf.Max(skillLevels[skillName], level);
        Debug.Log($"{skillName}: Cập nhật cấp độ lên {skillLevels[skillName]}");
    }

}
