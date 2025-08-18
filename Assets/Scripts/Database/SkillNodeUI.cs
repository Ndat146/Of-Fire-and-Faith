// File: SkillNodeUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System; // Cần cho Action

public class SkillNodeUI : MonoBehaviour
{
    [Header("UI Components")]
    public Image icon;
    public TextMeshProUGUI skillNameText;
    public Button unlockButton;
    public Image border; // Viền để biểu thị trạng thái

    [Header("State Colors")]
    public Color lockedColor = Color.gray;
    public Color unlockedColor = Color.yellow;
    public Color canUnlockColor = Color.green;

    [HideInInspector]
    public SkillTreeNodeData nodeData;
    private Action<SkillNodeUI> onClickAction;

    public void Setup(SkillTreeNodeData data, Action<SkillNodeUI> onClick)
    {
        this.nodeData = data;
        this.onClickAction = onClick;

        icon.sprite = data.icon;
        skillNameText.text = data.skillName;
        
        unlockButton.onClick.AddListener(HandleClick);
        
        UpdateState();
    }

    private void UpdateState()
    {
        CharacterData character = FirebaseDataManager.Instance.LocalPlayerData.characters["Character_Knight"];
        bool isUnlocked = character.unlockedSkills.ContainsKey(nodeData.nodeId);

        if (isUnlocked)
        {
            border.color = unlockedColor;
            unlockButton.interactable = false;
        }
        else
        {
            // Kiểm tra các điều kiện để mở khóa
            bool dependenciesMet = true;
            foreach (var dep in nodeData.dependencies)
            {
                if (!character.unlockedSkills.ContainsKey(dep.nodeId))
                {
                    dependenciesMet = false;
                    break;
                }
            }

            bool levelMet = character.level >= nodeData.requiredCharacterLevel;

            if (dependenciesMet && levelMet)
            {
                border.color = canUnlockColor;
                unlockButton.interactable = true;
            }
            else
            {
                border.color = lockedColor;
                unlockButton.interactable = false;
            }
        }
    }

    private void HandleClick()
    {
        onClickAction?.Invoke(this);
    }
}