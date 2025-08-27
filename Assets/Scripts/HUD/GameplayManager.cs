using UnityEngine;
using TMPro;
using DG.Tweening;
using System;
using System.Collections.Generic;
using System.Linq;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [Header("UI Elements")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI levelText;
    public GameObject victoryPanel;
    public TextMeshProUGUI waveAnnouncerText;

    [Header("Skill Panel")]
    public GameObject skillSelectionPanel; // Bảng chọn skill khi lên level
    public TMP_Text[] skillButtonsText; // 5 trường văn bản trên các nút skill (SkillButton1 đến SkillButton5)

    [Header("Game State")]
    private float elapsedTime;
    private int currentLevel;
    private bool isGameActive;

    private HealthSystem playerHealthSystem;
    public event Action<HealthSystem> OnPlayerRegistered;

    // Danh sách các kỹ năng
    private List<Skill> skills = new List<Skill>
    {
        new Skill("Tăng Tốc", "Tăng tốc độ di chuyển 20%"),
        new Skill("Hỏa Lực", "Tăng sát thương 15%"),
        new Skill("Khiên Năng Lượng", "Tăng 100 điểm khiên"),
        new Skill("Hồi Máu", "Hồi 50% máu"),
        new Skill("Siêu Bắn", "Bắn 3 viên đạn cùng lúc")
    };

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Kiểm tra các tham chiếu UI
        if (timerText == null || levelText == null || victoryPanel == null || skillSelectionPanel == null)
        {
            Debug.LogError("Một hoặc nhiều tham chiếu UI chưa được gán trong Inspector!");
        }
        if (skillButtonsText == null || skillButtonsText.Length != 5)
        {
            Debug.LogError("Cần gán đúng 5 trường TextMeshProUGUI cho skillButtonsText trong Inspector!");
        }
    }

    void Start()
    {
        StartGame();
    }

    void Update()
    {
        if (isGameActive)
        {
            elapsedTime += Time.deltaTime;
            UpdateTimerUI();
        }
    }

    // --- BẮT ĐẦU GAME ---
    public void StartGame()
    {
        isGameActive = true;
        elapsedTime = 0f;
        currentLevel = 1;

        if (victoryPanel != null)
            victoryPanel.SetActive(false);

        if (skillSelectionPanel != null)
            skillSelectionPanel.SetActive(false);

        UpdateLevelUI();
        UpdateTimerUI();
    }

    // --- TĂNG LEVEL ---
    public void IncreaseLevel(int amount = 1)
    {
        if (!isGameActive) return;

        currentLevel += amount;
        UpdateLevelUI();
        AnimateLevelText();

        // Hiệu ứng flash Player
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            SpriteFlasher flasher = player.GetComponent<SpriteFlasher>();
            if (flasher != null)
            {
                flasher.FlashOnce();
                flasher.Play();
            }
            else
            {
                Debug.LogWarning("Không tìm thấy SpriteFlasher trên Player!");
            }
        }
        else
        {
            Debug.LogWarning("Không tìm thấy GameObject với tag 'Player'!");
        }

        // Hiển thị bảng chọn kỹ năng với 3 kỹ năng ngẫu nhiên
        ShowSkillSelectionPanel();
    }

    // --- HIỂN THỊ BẢNG CHỌN KỸ NĂNG ---
    private void ShowSkillSelectionPanel()
    {
        Debug.Log("ShowSkillSelectionPanel được gọi");
        if (skillSelectionPanel == null || skillButtonsText == null)
        {
            Debug.LogError("skillSelectionPanel hoặc skillButtonsText là null!");
            return;
        }

        // Chọn ngẫu nhiên 3 kỹ năng
        List<Skill> randomSkills = skills.OrderBy(x => UnityEngine.Random.value).Take(3).ToList();

        // Ẩn tất cả các nút trước
        foreach (var buttonText in skillButtonsText)
        {
            buttonText.gameObject.SetActive(false);
        }

        // Hiển thị 3 kỹ năng ngẫu nhiên trên 3 nút đầu tiên
        for (int i = 0; i < 3; i++)
        {
            if (i < randomSkills.Count && skillButtonsText[i] != null)
            {
                skillButtonsText[i].text = $"{randomSkills[i].Name}\n{randomSkills[i].Description}";
                skillButtonsText[i].gameObject.SetActive(true);
            }
        }

        // PAUSE game + hiện panel chọn skill
        Time.timeScale = 0f;
        skillSelectionPanel.SetActive(true);
    }

    // --- HOÀN THÀNH GAME ---
    public void CompleteGame()
    {
        if (!isGameActive) return;

        isGameActive = false;
        Debug.Log($"CHIẾN THẮNG! Thời gian hoàn thành: {FormatTime(elapsedTime)}");

        if (victoryPanel != null)
            victoryPanel.SetActive(true);
    }

    // --- HỖ TRỢ ---
    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void UpdateLevelUI()
    {
        levelText.text = $"{currentLevel}";
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60);
        return $"{minutes:00}:{seconds:00}";
    }

    private void AnimateLevelText()
    {
        if (levelText != null)
        {
            levelText.transform.DOKill();
            levelText.transform.localScale = Vector3.one;
            levelText.transform.DOPunchScale(Vector3.one * 0.2f, 0.4f, 2, 0.5f);
        }
    }

    // --- DEBUG ---
    public void DEBUG_LevelUp()
    {
        IncreaseLevel(1);
    }

    public void DEBUG_WinGame()
    {
        CompleteGame();
    }

    // --- ĐĂNG KÝ PLAYER ---
    public void RegisterPlayer(HealthSystem healthSystem)
    {
        playerHealthSystem = healthSystem;
        OnPlayerRegistered?.Invoke(playerHealthSystem);
        Debug.Log("<color=lightblue>[GameUIManager] Player's HealthSystem đã được đăng ký!</color>");
    }

    // --- GỌI KHI NGƯỜI CHƠI CHỌN SKILL ---
    public void OnSkillChosen()
    {
        if (skillSelectionPanel != null)
        {
            skillSelectionPanel.SetActive(false);
            Time.timeScale = 1f; // Resume game
        }
    }

    // --- LỚP KỸ NĂNG ---
    [System.Serializable]
    public class Skill
    {
        public string Name;
        public string Description;

        public Skill(string name, string description)
        {
            Name = name;
            Description = description;
        }
    }
}