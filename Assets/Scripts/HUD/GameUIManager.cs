
using UnityEngine;
using TMPro;        
using DG.Tweening;  

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [Header("UI Elements")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI roomText;
    public GameObject victoryPanel; 

    [Header("Game State")]
    private float elapsedTime;
    private int currentRoom;
    private bool isGameActive;
    public event System.Action<HealthSystem> OnPlayerRegistered;
    private HealthSystem playerHealthSystem;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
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
    public void StartGame()
    {
        isGameActive = true;
        elapsedTime = 0f;
        currentRoom = 1;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        UpdateRoomUI();
        UpdateTimerUI();
    }
    public void AdvanceToNextRoom()
    {
        if (!isGameActive) return; // Không làm gì nếu game đã kết thúc

        currentRoom++;
        UpdateRoomUI();
        AnimateRoomText();
    }

    public void CompleteGame()
    {
        if (!isGameActive) return; // Tránh gọi nhiều lần

        isGameActive = false; // Dừng bộ đếm thời gian
        Debug.Log($"CHIẾN THẮNG! Thời gian hoàn thành: {FormatTime(elapsedTime)}");

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true); // Hiển thị bảng chiến thắng
        }
    }

    // --- CÁC HÀM HỖ TRỢ ---

    private void UpdateTimerUI()
    {
        int minutes = Mathf.FloorToInt(elapsedTime / 60);
        int seconds = Mathf.FloorToInt(elapsedTime % 60);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    private void UpdateRoomUI()
    {
        roomText.text = $"{currentRoom}";
    }

    private string FormatTime(float timeInSeconds)
    {
        int minutes = Mathf.FloorToInt(timeInSeconds / 60);
        int seconds = Mathf.FloorToInt(timeInSeconds % 60);
        return $"{minutes:00}:{seconds:00}";
    }

    private void AnimateRoomText()
    {
        // Hiệu ứng "nảy" cho chữ khi số phòng thay đổi
        if (roomText != null)
        {
            roomText.transform.DOKill();
            roomText.transform.DOPunchScale(Vector3.one * 0.1f, 0.3f, 1, 0.5f);
        }
    }
    public void RegisterPlayer(HealthSystem healthSystem)
    {
        playerHealthSystem = healthSystem;
        OnPlayerRegistered?.Invoke(playerHealthSystem); // Phát tín hiệu cho các UI khác
        Debug.Log("<color=lightblue>[GameUIManager] Player's HealthSystem đã được đăng ký!</color>");
    }
}