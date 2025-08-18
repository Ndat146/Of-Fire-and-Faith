// File: RunManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    // Gán các UI này trong Inspector
    public GameObject summaryPanel; 
    public TMPro.TextMeshProUGUI goldEarnedText;
    public TMPro.TextMeshProUGUI scoreEarnedText;
    public TMPro.TextMeshProUGUI expGainedText;
    public TMPro.TextMeshProUGUI levelUpText;
    public CharacterProgressionData progressionData;

    private int currentRunScore = 0;
    private int currentRunGold = 0;
    
    // Giả sử người chơi chọn nhân vật "Knight"
    private string activeCharacterId = "Character_Knight"; 

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    
    void Start()
    {
        summaryPanel.SetActive(false);
    }

    public void AddReward(int scoreValue, int goldValue)
    {
        currentRunScore += scoreValue;
        currentRunGold += goldValue;
        // Cập nhật UI trong game nếu có
    }

    // Hàm này được gọi bởi PlayerCombat.HandleDeath() hoặc RoomManager.CompleteRoom()
    public void EndRun(bool isVictory)
    {
        Debug.Log($"Run ended. Gold: {currentRunGold}, Score: {currentRunScore}");
        Time.timeScale = 0f;

        // 1. Lấy dữ liệu local
        PlayerData playerData = FirebaseDataManager.Instance.LocalPlayerData;
        // Lấy đúng nhân vật đang chơi
        string activeCharacterId = CharacterManager.Instance.SelectedCharacter.CharacterID;
        CharacterData character = playerData.characters[activeCharacterId];
    
        // 2. Cộng vàng
        playerData.currency.gold += currentRunGold;
    
        // 3. Chuyển score thành EXP và xử lý lên cấp
        int expGained = currentRunScore; 
        int levelsGained = CharacterProgression.AddExpAndLevelUp(character, expGained, progressionData);
    
        // 4. Hiển thị bảng tổng kết
        summaryPanel.SetActive(true);
        goldEarnedText.text = $"+{currentRunGold}";
        scoreEarnedText.text = $"{currentRunScore}";
        expGainedText.text = $"+{expGained} EXP";
    
        if (levelsGained > 0)
        {
            levelUpText.gameObject.SetActive(true);
            levelUpText.text = $"LEVEL UP! {character.level - levelsGained} -> {character.level}";
        } 
        else 
        {
            levelUpText.gameObject.SetActive(false);
        }
    }
}