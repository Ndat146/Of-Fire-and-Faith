// File: SummaryScreenUI.cs
using UnityEngine;
using TMPro;
using Firebase.Auth; // ✨ Thêm thư viện Auth

public class SummaryScreenUI : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private GameObject summaryPanel;
    [SerializeField] private TextMeshProUGUI resultTitleText;
    [SerializeField] private TextMeshProUGUI scoreText;
    [SerializeField] private TextMeshProUGUI goldText;
    [SerializeField] private TextMeshProUGUI expText;
    [SerializeField] private TextMeshProUGUI levelUpText;
    [SerializeField] private UnityEngine.UI.Button continueButton;

    // ✨ SỬA LẠI HÀM SHOW ĐỂ NHẬN THÊM FIREBASEUSER
    public async void Show(bool isVictory, CharacterProgressionData characterData, FirebaseUser user)
    {
        // Kiểm tra để đảm bảo dữ liệu hợp lệ
        if (characterData == null || user == null)
        {
            Debug.LogError("SummaryScreen không nhận được đủ thông tin Character hoặc User!");
            return;
        }

        // --- Bước 1: Lấy kết quả từ RunManager ---
        int scoreGained = RunManager.Instance.CurrentScore;
        int goldGained = RunManager.Instance.CurrentGold;

        // --- Bước 2: Tải dữ liệu mới nhất từ Firebase để tránh xung đột ---
        // (Đây là một bước an toàn, đảm bảo bạn đang làm việc với dữ liệu mới nhất)
        await FirebaseManager.Instance.LoadCharacter(characterData, user.UserId);

        // --- Bước 3: Cập nhật UI ban đầu ---
        continueButton.interactable = false; // Tắt nút bấm trong khi xử lý
        summaryPanel.SetActive(true);
        resultTitleText.text = isVictory ? "CHIẾN THẮNG" : "THẤT BẠI";
        scoreText.text = $"Điểm Đạt Được: {scoreGained}";
        goldText.text = $"Vàng Thu Thập: +{goldGained}";

        // --- Bước 4: Xử lý logic và cập nhật dữ liệu ---
        string levelUpMessage = characterData.AddExp(scoreGained);
        characterData.totalGold += goldGained;
        
        // --- Bước 5: Cập nhật UI sau khi tính toán ---
        expText.text = $"EXP: {characterData.currentExp} / {characterData.expToNextLevel}";
        
        if (levelUpMessage != null)
        {
            levelUpText.text = levelUpMessage;
            levelUpText.gameObject.SetActive(true);
        }
        else
        {
            levelUpText.gameObject.SetActive(false);
        }

        // --- Bước 6: Lưu dữ liệu đã cập nhật trở lại Firebase cho đúng người dùng ---
        await FirebaseManager.Instance.SaveCharacter(characterData, user.UserId);
        
        // Kích hoạt nút bấm sau khi đã lưu xong
        continueButton.interactable = true; 
    }

    public void OnContinueButtonPressed()
    {
        // Thêm logic để quay về Menu chính
        // Ví dụ: UnityEngine.SceneManagement.SceneManager.LoadScene("MainMenu");
        Debug.Log("Quay về Menu chính...");
    }
}