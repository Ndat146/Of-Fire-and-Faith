using UnityEngine;
using TMPro;
using DG.Tweening;
using System;

public class GameUIManager : MonoBehaviour
{
    public static GameUIManager Instance { get; private set; }

    [Header("UI Elements")]
    public TextMeshProUGUI timerText;
    public TextMeshProUGUI levelText;
    public GameObject victoryPanel;

    [Header("Game State")]
    private float elapsedTime;
    private int currentLevel;
    private bool isGameActive;
    public TextMeshProUGUI waveAnnouncerText;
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
        currentLevel = 1;

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(false);
        }

        UpdateLevelUI();
        UpdateTimerUI();
    }

    public void IncreaseLevel(int amount = 1)
    {
        if (!isGameActive) return;

        currentLevel += amount;
        UpdateLevelUI();
        AnimateLevelText();
        // AudioManager.Instance?.Play("LevelUpSound");
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            // Lấy component SpriteFlasher
            SpriteFlasher flasher = player.GetComponent<SpriteFlasher>();

            if (flasher != null)
            {
                // Kích hoạt hiệu ứng lóe sáng
                flasher.FlashOnce();

                // Kích hoạt hiệu ứng mũi tên
                flasher.Play();
            }
        }
    }

    public void CompleteGame()
    {
        if (!isGameActive) return;

        isGameActive = false;
        Debug.Log($"CHIẾN THẮNG! Thời gian hoàn thành: {FormatTime(elapsedTime)}");

        if (victoryPanel != null)
        {
            victoryPanel.SetActive(true);
        }
    }

    // --- CÁC HÀM HỖ TRỢ ---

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

    // --- CÁC HÀM DEBUG (ĐỂ TEST) ---

    /// <summary>
    /// Hàm này được gọi bởi nút "Next level" để test.
    /// </summary>
    public void DEBUG_LevelUp()
    {
        // Gọi hàm tăng 1 level
        IncreaseLevel(1);
    }

    /// <summary>
    /// Hàm này được gọi bởi nút "Win" để test.
    /// </summary>
    public void DEBUG_WinGame()
    {
        // Gọi hàm hoàn thành game
        CompleteGame();
    }
    public void RegisterPlayer(HealthSystem healthSystem)
    {
        playerHealthSystem = healthSystem;
        OnPlayerRegistered?.Invoke(playerHealthSystem); // Phát tín hiệu cho các UI khác
        Debug.Log("<color=lightblue>[GameUIManager] Player's HealthSystem đã được đăng ký!</color>");
    }
}