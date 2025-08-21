// File: UpgradePanelUI.cs
using UnityEngine;
using TMPro; // Cần TextMeshPro

public class UpgradePanelUI : MonoBehaviour
{
    // Gán các file SO và Text vào Inspector
    
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI hpText, atkText, spdText;
    public TextMeshProUGUI hpCostText, atkCostText, spdCostText;

    private CharacterData currentCharacterData;
    private PlayerData playerData;
    private CharacterInfo currentCharacterInfo;

    // Gọi hàm này khi mở panel
    void Awake()
    {
        CharacterManager.OnCharacterSelected += UpdateCharacterUI;
    }

    // Hủy đăng ký để tránh lỗi
    void OnDestroy()
    {
        CharacterManager.OnCharacterSelected -= UpdateCharacterUI;
    }
    
    private void OnEnable()
    {
        // Chủ động kiểm tra xem đã có nhân vật nào được chọn trong CharacterManager chưa
        if (CharacterManager.Instance != null && CharacterManager.Instance.SelectedCharacter != null)
        {
            // Nếu có, hãy cập nhật UI ngay lập tức với thông tin đó
            UpdateCharacterUI(CharacterManager.Instance.SelectedCharacter);
        }
        else
        {
            Debug.LogWarning("UpgradePanelUI được kích hoạt nhưng không có nhân vật nào được chọn trong CharacterManager.");
        }
    }


    // Hàm này sẽ tự động được gọi mỗi khi người chơi chọn một nhân vật mới
    private void UpdateCharacterUI(CharacterInfo selectedCharacter)
    {
        Debug.Log($"UpgradePanelUI received signal to update for: {selectedCharacter.CharacterName}");
        currentCharacterInfo = selectedCharacter;
        playerData = FirebaseDataManager.Instance.LocalPlayerData;

        if (!playerData.characters.ContainsKey(selectedCharacter.CharacterID))
        {
            playerData.characters[selectedCharacter.CharacterID] = new CharacterData();
        }
        
        currentCharacterData = playerData.characters[selectedCharacter.CharacterID];
        RefreshUI();
    }

    public void RefreshUI()
    {
        if (currentCharacterInfo == null) return; // Thoát nếu chưa có nhân vật nào được chọn

        goldText.text = playerData.currency.gold.ToString();

        // Lấy SO từ CharacterInfo hiện tại
        var baseStats = currentCharacterInfo.BaseStatsData;
        var progression = currentCharacterInfo.ProgressionData;
        
        // Tính toán và hiển thị chỉ số thực tế
        int currentHP = baseStats.maxHealth + (currentCharacterData.statLevels.hp * progression.hpPerLevel);
        int currentATK = baseStats.baseAttackDamage + (currentCharacterData.statLevels.atk * progression.atkPerLevel);
        float currentSPD = baseStats.moveSpeed + (currentCharacterData.statLevels.spd * progression.spdPerLevel);
        
        hpText.text = $"HP: {currentHP}";
        spdText.text = $"SPD: {currentSPD}";
        atkText.text = $"ATK: {currentATK}";
        // Tính toán và hiển thị chi phí nâng cấp
        hpCostText.text = progression.GetStatUpgradeCost(progression.hpBaseCost, currentCharacterData.statLevels.hp).ToString();
        spdCostText.text = progression.GetStatUpgradeCost(progression.spdBaseCost, currentCharacterData.statLevels.spd).ToString();
        atkCostText.text = progression.GetStatUpgradeCost(progression.atkBaseCost, currentCharacterData.statLevels.atk).ToString();
    }
    private bool IsDataReady()
    {
        if (currentCharacterInfo == null || currentCharacterData == null || playerData == null)
        {
            Debug.LogError("UpgradePanelUI chưa sẵn sàng! Dữ liệu nhân vật là NULL. Lỗi luồng hoạt động!");
            return false;
        }
        return true;
    }
    // Gán hàm này cho nút nâng cấp HP
    public void OnUpgradeHPClicked()
    {
        if (!IsDataReady()) return; // <<< Lưới an toàn

        var progression = currentCharacterInfo.ProgressionData;
        int cost = progression.GetStatUpgradeCost(progression.hpBaseCost, currentCharacterData.statLevels.hp);
        if (playerData.currency.gold >= cost)
        {
            playerData.currency.gold -= cost;
            currentCharacterData.statLevels.hp++;
            FirebaseDataManager.Instance.MarkDataAsDirty();

            RefreshUI();
            _ = FirebaseDataManager.Instance.SavePlayerData();
        }
    }
    // Tương tự cho OnUpgradeATKClicked() và OnUpgradeSPDClicked()
    public void OnUpgradeATKClicked()
    {
        if (!IsDataReady()) return; // <<< Lưới an toàn

        var progression = currentCharacterInfo.ProgressionData;
        int cost = progression.GetStatUpgradeCost(progression.atkBaseCost, currentCharacterData.statLevels.atk);
        if (playerData.currency.gold >= cost)
        {
            playerData.currency.gold -= cost;
            currentCharacterData.statLevels.atk++;
            FirebaseDataManager.Instance.MarkDataAsDirty();

            RefreshUI();
            _ = FirebaseDataManager.Instance.SavePlayerData();
        }
    }

    public void OnUpgradeSPDClicked()
    {
        if (!IsDataReady()) return; // <<< Lưới an toàn

        var progression = currentCharacterInfo.ProgressionData;
        int cost = progression.GetStatUpgradeCost(progression.spdBaseCost, currentCharacterData.statLevels.spd);
        if (playerData.currency.gold >= cost)
        {
            playerData.currency.gold -= cost;
            currentCharacterData.statLevels.spd++;
            FirebaseDataManager.Instance.MarkDataAsDirty();

            RefreshUI();
            _ = FirebaseDataManager.Instance.SavePlayerData();
        }
    }
}