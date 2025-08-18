// File: GameManager.cs (Phiên bản cuối cùng)
using UnityEngine;
using Firebase.Auth;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private SummaryScreenUI summaryScreenUI;
    
    // Các biến này sẽ được lấy từ GameSession khi scene bắt đầu
    private CharacterProgressionData currentCharacterData;
    private FirebaseUser currentUser;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    
    async void Start()
    {
        // 1. Lấy thông tin từ GameSession
        if (GameSession.Instance != null)
        {
            currentCharacterData = GameSession.Instance.SelectedCharacter;
            currentUser = GameSession.Instance.CurrentUser;
        }

        if (currentCharacterData == null || currentUser == null)
        {
            Debug.LogError("Lỗi nghiêm trọng: Thiếu thông tin nhân vật hoặc người dùng!");
            // Thêm logic quay về Menu tại đây nếu cần
            return;
        }

        // 2. Tải dữ liệu của nhân vật cho đúng người dùng
        if (FirebaseManager.Instance != null)
        {
            await FirebaseManager.Instance.LoadCharacter(currentCharacterData, currentUser.UserId);
        }
        
        // 3. Bắt đầu bộ đếm cho màn chơi mới
        if (RunManager.Instance != null)
        {
            RunManager.Instance.StartNewRun();
        }
    }

    public void EndRun(bool isVictory)
    {
        Debug.Log($"Màn chơi kết thúc. Chiến thắng: {isVictory}");
        
        // ✨ Đảm bảo lời gọi hàm này truyền đủ 3 tham số
        summaryScreenUI.Show(isVictory, currentCharacterData, currentUser);
    }
}