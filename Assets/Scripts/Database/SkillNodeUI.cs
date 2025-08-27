using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

public class SkillNodeUI : MonoBehaviour
{
    [Header("UI Components - Kéo từ Prefab")]
    public TextMeshProUGUI titleText;
    public TextMeshProUGUI levelText;
    public TextMeshProUGUI descriptionText;
    public TextMeshProUGUI statPreviewText; // Hiển thị "Trước -> Sau"
    public TextMeshProUGUI costText;      // Hiển thị chi phí (VD: "1 Điểm Kỹ năng")
    public Button upgradeButton;
    public Image border;
    public Image iconImage;
    
    [Header("State Colors")]
    public Color lockedColor = Color.gray;
    public Color unlockedColor = Color.yellow; // Dùng khi đã có ít nhất 1 cấp
    public Color canUnlockColor = Color.green;
    public Color maxLevelColor = new Color(0, 1, 1); // Màu Cyan

    [HideInInspector]
    public SkillTreeNodeData nodeData;
    private Action<SkillNodeUI> onClickAction;
    private CharacterInfo currentCharacter;

    /// <summary>
    /// Hàm chính để thiết lập toàn bộ thông tin và trạng thái cho nút.
    /// </summary>
    public void Setup(SkillTreeNodeData data, Action<SkillNodeUI> onClick, CharacterInfo characterInfo)
    {
        this.nodeData = data;
        this.onClickAction = onClick;
        this.currentCharacter = characterInfo;

        // Gán các thông tin cơ bản
        titleText.text = data.skillName;
        descriptionText.text = data.description;
        iconImage.sprite = data.icon;
        costText.text = $"{data.skillPointCost} Điểm";
        
        // Gán sự kiện cho nút bấm
        upgradeButton.onClick.RemoveAllListeners();
        upgradeButton.onClick.AddListener(HandleClick);
        
        // Cập nhật trạng thái hiển thị (quan trọng nhất)
        UpdateState();
    }

    /// <summary>
    /// "Bộ não" quyết định hiển thị của nút: màu sắc, có bấm được không, hiển thị chỉ số...
    /// </summary>
    private void UpdateState()
    {
        // 1. Lấy dữ liệu cần thiết
        string characterId = currentCharacter.CharacterID;
        CharacterData characterData = FirebaseDataManager.Instance.LocalPlayerData.characters[characterId];
        
        // Lấy cấp độ hiện tại của kỹ năng này từ dữ liệu người chơi
        characterData.skillLevels.TryGetValue(nodeData.nodeId, out int currentLevel);

        // 2. Cập nhật các Text
        levelText.text = $"Cấp {currentLevel} / {nodeData.maxLevel}";
        UpdateStatPreview(currentLevel);

        // 3. Kiểm tra tất cả các điều kiện để nâng cấp
        bool dependenciesMet = CheckDependencies(characterData);
        bool levelMet = characterData.level >= nodeData.requiredCharacterLevel;
        bool hasEnoughPoints = characterData.skillPoints >= nodeData.skillPointCost;
        bool isMaxLevel = currentLevel >= nodeData.maxLevel;

        // 4. Quyết định trạng thái cuối cùng của nút
        if (isMaxLevel)
        {
            border.color = maxLevelColor;
            upgradeButton.interactable = false;
            levelText.text = "Tối đa";
            costText.text = "Đã học";
        }
        else if (dependenciesMet && levelMet)
        {
            // Nếu đủ điều kiện mở, màu sắc sẽ phụ thuộc vào việc có đủ điểm hay không
            border.color = hasEnoughPoints ? canUnlockColor : lockedColor;
            upgradeButton.interactable = hasEnoughPoints;
        }
        else // Không đủ điều kiện (chưa mở khóa node trước, chưa đủ cấp...)
        {
            border.color = lockedColor;
            upgradeButton.interactable = false;
        }
        
        // Nếu node này đã có ít nhất 1 cấp, nhưng chưa max, dùng màu unlocked
        if(currentLevel > 0 && !isMaxLevel)
        {
            border.color = unlockedColor;
        }
    }

    /// <summary>
    /// Kiểm tra xem các node điều kiện tiên quyết đã được mở khóa chưa.
    /// </summary>
    private bool CheckDependencies(CharacterData characterData)
    {
        foreach (var dep in nodeData.dependencies)
        {
            // Nếu một node điều kiện chưa có trong danh sách đã học (cấp < 1), trả về false
            if (!characterData.skillLevels.ContainsKey(dep.nodeId) || characterData.skillLevels[dep.nodeId] < 1)
            {
                return false;
            }
        }
        return true;
    }

    /// <summary>
    /// Cập nhật Text hiển thị chỉ số "Hiện tại -> Sau khi nâng cấp".
    /// </summary>
    private void UpdateStatPreview(int currentLevel)
    {
        if (nodeData.upgradeType == SkillUpgradeType.UnlockSkill)
        {
            statPreviewText.text = "Mở khóa kỹ năng mới";
            return;
        }
        
        if (currentLevel >= nodeData.maxLevel)
        {
            statPreviewText.text = ""; // Ẩn đi khi đã max cấp
            return;
        }

        // Lấy giá trị gốc từ SkillData được liên kết
        float baseValue = GetBaseValue(nodeData.upgradeType);
        
        // Tính toán giá trị hiện tại và giá trị ở cấp tiếp theo
        float currentValue = baseValue + (currentLevel * nodeData.upgradeValue);
        float nextValue = baseValue + ((currentLevel + 1) * nodeData.upgradeValue);
        
        // Format chuỗi hiển thị cho đẹp
        switch (nodeData.upgradeType)
        {
            case SkillUpgradeType.DamageMultiplier:
            case SkillUpgradeType.AttackBuffMultiplier:
                statPreviewText.text = $"Hệ số ST: {currentValue:P0} → <color=green>{nextValue:P0}</color>";
                break;
            case SkillUpgradeType.CooldownReduction:
                statPreviewText.text = $"Hồi chiêu: {currentValue:F1}s → <color=green>{nextValue:F1}s</color>";
                break;
            case SkillUpgradeType.HealAmount:
                statPreviewText.text = $"Lượng hồi: {(int)currentValue} → <color=green>{(int)nextValue}</color>";
                break;
            case SkillUpgradeType.BuffDuration:
                statPreviewText.text = $"Thời gian: {currentValue:F1}s → <color=green>{nextValue:F1}s</color>";
                break;
            case SkillUpgradeType.DashSpeedIncrease:
                statPreviewText.text = $"Tốc độ lướt: {currentValue:F1} → <color=green>{nextValue:F1}</color>";
                break;
            case SkillUpgradeType.DashDurationIncrease:
                statPreviewText.text = $"Thời gian lướt: {currentValue:F2}s → <color=green>{nextValue:F2}s</color>";
                break;
            default:
                statPreviewText.text = "";
                break;
        }
    }
    
    /// <summary>
    /// Helper function to get base value from the linked SkillData SO.
    /// </summary>
    private float GetBaseValue(SkillUpgradeType type)
    {
        if (nodeData.targetSkillData == null) return 0f;
        
        switch(type)
        {
            case SkillUpgradeType.DamageMultiplier: return nodeData.targetSkillData.damageMultiplier;
            case SkillUpgradeType.CooldownReduction: return nodeData.targetSkillData.cooldown;
            case SkillUpgradeType.HealAmount: return nodeData.targetSkillData.healAmount;
            case SkillUpgradeType.BuffDuration: return nodeData.targetSkillData.buffDuration;
            case SkillUpgradeType.AttackBuffMultiplier: return nodeData.targetSkillData.attackBuffMultiplier;
            default: return 0f;
        }
    }

    private void HandleClick()
    {
        onClickAction?.Invoke(this);
    }
}