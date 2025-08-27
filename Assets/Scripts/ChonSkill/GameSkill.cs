//using DG.Tweening;
//using System.Collections.Generic;
//using TMPro;
//using UnityEngine;

//public class GameSkill : MonoBehaviour
//{
//    public static GameSkill Instance { get; private set; }

//    [Header("UI Elements")]
//    public TextMeshProUGUI timerText;
//    public TextMeshProUGUI roomText;
//    public GameObject victoryPanel;
//    public GameObject skillSelectionPanel;

//    [Header("Skill UI")]
//    public List<SkillSlot> allSkillSlots; // Gán 5 skill slot từ Unity
//    //public List<string> allSkillNames = new List<string> { "Fireball", "Heal", "Shield", "Speed Boost", "Poison" };
//    public List<string> allSkillNames = new List<string>
//{
//    "Tăng Tốc",
//    "Thêm Máu",
//    "Sát Thương X2",
//    "Hồi Máu",
//    "Hồi Chiêu"
//};


//    [Header("Game State")]
//    private float elapsedTime;
//    private int currentRoom;
//    private bool isGameActive;

//    private void Awake()
//    {
//        if (Instance == null)
//            Instance = this;
//        else
//            Destroy(gameObject);
//    }

//    void Start()
//    {
//        Time.timeScale = 1f;
//        StartGame();
//    }

//    void Update()
//    {
//        if (isGameActive)
//        {
//            elapsedTime += Time.unscaledDeltaTime;
//            UpdateTimerUI();
//        }
//    }

//    public void StartGame()
//    {
//        isGameActive = true;
//        elapsedTime = 0f;
//        currentRoom = 1;

//        victoryPanel?.SetActive(false);
//        skillSelectionPanel?.SetActive(false);

//        UpdateRoomUI();
//        UpdateTimerUI();
//    }

//    public void AdvanceToNextRoom()
//    {
//        if (!isGameActive) return;

//        currentRoom++;
//        UpdateRoomUI();
//        AnimateRoomText();

//        ShowRandomSkillChoices(); // Hiện skill
//    }

//    public void ShowRandomSkillChoices()
//    {
//        Time.timeScale = 0f;
//        skillSelectionPanel.SetActive(true);

//        // Ẩn toàn bộ slot
//        foreach (var slot in allSkillSlots)
//        {
//            slot.gameObject.SetActive(false);
//        }

//        // Chọn ngẫu nhiên 3 kỹ năng không trùng
//        List<string> chosenSkills = new List<string>();
//        while (chosenSkills.Count < 3)
//        {
//            string randomSkill = allSkillNames[Random.Range(0, allSkillNames.Count)];
//            if (!chosenSkills.Contains(randomSkill))
//                chosenSkills.Add(randomSkill);
//        }

//        // Hiển thị vào 3 ô ngẫu nhiên
//        for (int i = 0; i < 3; i++)
//        {
//            SkillSlot slot = allSkillSlots[i];
//            slot.SetSkill(chosenSkills[i]);
//            slot.gameObject.SetActive(true);
//        }
//    }

//    public void OnSkillSelected()
//    {
//        skillSelectionPanel.SetActive(false);
//        Time.timeScale = 1f;
//    }

//    public void CompleteGame()
//    {
//        if (!isGameActive) return;

//        isGameActive = false;
//        Debug.Log($"CHIẾN THẮNG! Thời gian hoàn thành: {FormatTime(elapsedTime)}");

//        victoryPanel?.SetActive(true);
//    }

//    private void UpdateTimerUI()
//    {
//        int minutes = Mathf.FloorToInt(elapsedTime / 60);
//        int seconds = Mathf.FloorToInt(elapsedTime % 60);
//        timerText.text = $"{minutes:00}:{seconds:00}";
//    }

//    private void UpdateRoomUI()
//    {
//        roomText.text = $"Level: {currentRoom}";
//    }

//    private string FormatTime(float timeInSeconds)
//    {
//        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
//        int seconds = Mathf.FloorToInt(timeInSeconds % 60);
//        return $"{minutes:00}:{seconds:00}";
//    }

//    private void AnimateRoomText()
//    {
//        if (roomText != null)
//        {
//            roomText.transform.DOKill();
//            roomText.transform.DOPunchScale(Vector3.one * 0.1f, 0.3f, 1, 0.5f);
//        }
//    }
//}
