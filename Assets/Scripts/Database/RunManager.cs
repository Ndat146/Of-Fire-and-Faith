using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro; // Cần thiết để làm việc với TextMeshPro

public class RunManager : MonoBehaviour
{
    // Singleton Pattern để các script khác (như EnemyBase) có thể dễ dàng truy cập
    public static RunManager Instance { get; private set; }

    [Header("UI Elements - Kéo từ Hierarchy")]
    [Tooltip("Kéo GameObject của Panel tổng kết vào đây")]
    public GameObject summaryPanel;
    [Tooltip("Kéo TextMeshPro hiển thị tiêu đề (Victory/Defeat) vào đây")]
    public TextMeshProUGUI titleText;
    [Tooltip("Kéo TextMeshPro hiển thị vàng kiếm được vào đây")]
    public TextMeshProUGUI goldEarnedText;
    [Tooltip("Kéo TextMeshPro hiển thị điểm kiếm được vào đây")]
    public TextMeshProUGUI scoreEarnedText;
    [Tooltip("Kéo TextMeshPro hiển thị EXP nhận được vào đây")]
    public TextMeshProUGUI expGainedText;
    [Tooltip("Kéo TextMeshPro hiển thị thông báo Lên cấp vào đây")]
    public TextMeshProUGUI levelUpText;

    private CharacterProgressionData progressionData; 
    
    [Header("Scene Navigation")]
    [Tooltip("Tên của scene sẽ được tải sau khi kết thúc màn chơi")]
    public string sceneToLoadAfterRun = "MainMenu";

    // Các biến nội bộ để theo dõi tiến trình trong màn chơi
    private int currentRunScore = 0;
    private int currentRunGold = 0;

    void Awake()
    {
        // Thiết lập Singleton cho scene này
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            // Nếu đã có một instance khác, hủy cái này đi để tránh trùng lặp
            Destroy(gameObject);
        }
    }

    void Start()
    {
        if (summaryPanel != null)
        {
            summaryPanel.SetActive(false);
        }
        currentRunScore = 0;
        currentRunGold = 0;

        // <<< LOGIC MỚI: TỰ ĐỘNG LẤY PROGRESSION DATA >>>
        // Kiểm tra xem các manager cần thiết đã sẵn sàng chưa
        if (CharacterManager.Instance != null && CharacterManager.Instance.SelectedCharacter != null)
        {
            // Lấy "công thức" lên cấp từ chính nhân vật đã được chọn
            progressionData = CharacterManager.Instance.SelectedCharacter.ProgressionData;
            Debug.Log($"RunManager đã tải Progression Data cho nhân vật: {CharacterManager.Instance.SelectedCharacter.CharacterName}");
        }
        else
        {
            // Báo lỗi nếu không tìm thấy để dễ dàng debug
            Debug.LogError("LỖI: Không thể tải Progression Data vì không tìm thấy CharacterManager hoặc nhân vật được chọn!");
            // Bạn có thể gán một progression data mặc định ở đây nếu muốn để tránh crash
            // progressionData = someDefaultProgressionDataObject;
        }
    }

    /// <summary>
    /// Được gọi bởi các script khác (ví dụ: EnemyBase) khi người chơi nhận được phần thưởng.
    /// </summary>
    public void AddReward(int scoreValue, int goldValue)
    {
        currentRunScore += scoreValue;
        currentRunGold += goldValue;
        // Tại đây bạn có thể cập nhật UI hiển thị điểm/vàng tạm thời trong màn chơi nếu muốn
    }

    /// <summary>
    /// Hàm chính để kết thúc màn chơi, được gọi bởi GameManager hoặc khi Player chết.
    /// </summary>
    /// <param name="isVictory">Truyền vào true nếu người chơi thắng, false nếu thua.</param>
    public void EndRun(bool isVictory)
    {
        // Dừng thời gian trong game
        Time.timeScale = 0f;

        // --- BƯỚC 1: LẤY DỮ LIỆU CẦN THIẾT ---
        PlayerData playerData = FirebaseDataManager.Instance.LocalPlayerData;
        string activeCharacterId = CharacterManager.Instance.SelectedCharacter.CharacterID;
        CharacterData character = playerData.characters[activeCharacterId];

        // --- BƯỚC 2: CẬP NHẬT TIỀN TỆ VÀ KINH NGHIỆM (LOCAL) ---
        playerData.currency.gold += currentRunGold;
        
        int expGained = currentRunScore; // Tỷ lệ 1:1 từ điểm sang kinh nghiệm
        int levelsGained = CharacterProgression.AddExpAndLevelUp(character, expGained, progressionData);
        FirebaseDataManager.Instance.SaveHighScore(currentRunScore);

        // --- BƯỚC 3: BÁO HIỆU DỮ LIỆU ĐÃ THAY ĐỔI ---
        // Bật "cờ" để hệ thống Auto-Save biết rằng cần phải lưu lại
        FirebaseDataManager.Instance.MarkDataAsDirty();
        
        // --- BƯỚC 4: CẬP NHẬT VÀ HIỂN THỊ BẢNG TỔNG KẾT ---
        if (summaryPanel == null) return;

        // Cập nhật Tiêu đề
        if (titleText != null)
        {
            titleText.text = isVictory ? "VICTORY" : "DEFEAT";
            titleText.color = isVictory ? Color.green : Color.red;
        }
        
        // Cập nhật các thông số
        if (goldEarnedText != null) goldEarnedText.text = $"+  {currentRunGold}";
        if (scoreEarnedText != null) scoreEarnedText.text = $"{currentRunScore}";
        if (expGainedText != null) expGainedText.text = $"+  {expGained} EXP";

        // Xử lý thông báo Lên cấp
        if (levelUpText != null)
        {
            if (levelsGained > 0)
            {
                levelUpText.gameObject.SetActive(true);
                levelUpText.text = $"LEVEL UP! {character.level - levelsGained} → {character.level}";
            }
            else
            {
                levelUpText.gameObject.SetActive(false);
            }
        }

        // Hiển thị bảng tổng kết
        summaryPanel.SetActive(true);
    }

    /// <summary>
    /// Hàm này được gán cho sự kiện OnClick của nút "Continue" trên bảng tổng kết.
    /// </summary>
    public async void OnSummaryContinueClicked()
    {
        // Khôi phục thời gian về bình thường
        Time.timeScale = 1f;

        // Lưu dữ liệu cuối cùng lên server (hàm SavePlayerData đã có sẵn "cổng kiểm soát")
        await FirebaseDataManager.Instance.SavePlayerData();
        
        // Chuyển về scene đã định
        SceneManager.LoadScene(sceneToLoadAfterRun);
    }
}