using UnityEngine;
using UnityEngine.UI;
using System;
using TMPro;

public class SkillNodeUI : MonoBehaviour
{
    [Header("UI Components")]
    public Image icon;
    public TextMeshProUGUI skillNameText;
    public Button unlockButton;
    public Image border;

    [Header("State Colors")]
    public Color lockedColor = Color.gray;
    public Color unlockedColor = Color.yellow;
    public Color canUnlockColor = Color.green;

    [HideInInspector]
    public SkillTreeNodeData nodeData;
    private Action<SkillNodeUI, CharacterInfo> onClickAction;
    private CharacterInfo currentCharacter;

    // Nâng cấp hàm Setup
    public void Setup(SkillTreeNodeData data, Action<SkillNodeUI, CharacterInfo> onClick, CharacterInfo characterInfo)
    {
        this.nodeData = data;
        this.onClickAction = onClick;
        this.currentCharacter = characterInfo;

        icon.sprite = data.icon;
        skillNameText.text = data.skillName;
        
        unlockButton.onClick.RemoveAllListeners();
        unlockButton.onClick.AddListener(HandleClick);
        
        UpdateState();
    }

    private void UpdateState()
    {
        // Lấy ID từ nhân vật hiện tại, không còn hardcode "Character_Knight"
        string characterId = currentCharacter.CharacterID;
        CharacterData characterData = FirebaseDataManager.Instance.LocalPlayerData.characters[characterId];
        bool isUnlocked = characterData.unlockedSkills.ContainsKey(nodeData.nodeId);

        if (isUnlocked)
        {
            border.color = unlockedColor;
            unlockButton.interactable = false;
        }
        else
        {
            bool dependenciesMet = true;
            foreach (var dep in nodeData.dependencies)
            {
                if (!characterData.unlockedSkills.ContainsKey(dep.nodeId))
                {
                    dependenciesMet = false;
                    break;
                }
            }

            bool levelMet = characterData.level >= nodeData.requiredCharacterLevel;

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
        onClickAction?.Invoke(this, currentCharacter);
    }
}