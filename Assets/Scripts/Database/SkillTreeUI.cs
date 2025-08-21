using UnityEngine;
using System.Collections.Generic;

public class SkillTreeUI : MonoBehaviour
{
    [Header("Setup")]
    public GameObject nodePrefab;
    public Transform container;
    
    [Header("Data")]
    [Tooltip("Kéo TẤT CẢ các file SkillTreeNodeData của nhân vật vào đây")]
    public List<SkillTreeNodeData> skillNodes;

    private CharacterInfo currentCharacter;

    private void Awake()
    {
        CharacterManager.OnCharacterSelected += HandleCharacterSelection;
    }

    private void OnDestroy()
    {
        CharacterManager.OnCharacterSelected -= HandleCharacterSelection;
    }

    private void OnEnable()
    {
        if (CharacterManager.Instance != null && CharacterManager.Instance.SelectedCharacter != null)
        {
            HandleCharacterSelection(CharacterManager.Instance.SelectedCharacter);
        }
    }

    private void HandleCharacterSelection(CharacterInfo selectedCharacter)
    {
        this.currentCharacter = selectedCharacter;
        GenerateTree();
    }
    
    public void GenerateTree()
    {
        if (container == null || currentCharacter == null) return;
        
        foreach (Transform child in container)
            Destroy(child.gameObject);

        foreach (var nodeData in skillNodes)
        {
            GameObject nodeGO = Instantiate(nodePrefab, container);
            SkillNodeUI nodeUI = nodeGO.GetComponent<SkillNodeUI>();
            nodeUI.Setup(nodeData, OnSkillNodeClicked, currentCharacter);
        }
    }

    private void OnSkillNodeClicked(SkillNodeUI clickedNode)
    {
        string characterId = currentCharacter.CharacterID;
        PlayerData playerData = FirebaseDataManager.Instance.LocalPlayerData;
        CharacterData characterData = playerData.characters[characterId];
        
        // Lấy cấp độ hiện tại của skill
        characterData.skillLevels.TryGetValue(clickedNode.nodeData.nodeId, out int currentLevel);
        
        // Kiểm tra các điều kiện
        if (characterData.skillPoints >= clickedNode.nodeData.skillPointCost && currentLevel < clickedNode.nodeData.maxLevel)
        {
            // Trừ điểm
            characterData.skillPoints -= clickedNode.nodeData.skillPointCost;
            // Tăng cấp độ skill
            characterData.skillLevels[clickedNode.nodeData.nodeId] = currentLevel + 1;
            // Đánh dấu là đã mở khóa (dùng cho các skill unlock)
            if(clickedNode.nodeData.upgradeType == SkillUpgradeType.UnlockSkill)
            {
                 characterData.unlockedSkills[clickedNode.nodeData.nodeId] = true;
            }

            FirebaseDataManager.Instance.MarkDataAsDirty();
            _ = FirebaseDataManager.Instance.SavePlayerData();
            
            // Yêu cầu tất cả các node cập nhật lại hiển thị
            RefreshAllNodes();
        }
    }

    public void RefreshAllNodes()
    {
        foreach (Transform child in container)
        {
            SkillNodeUI nodeUI = child.GetComponent<SkillNodeUI>();
            if (nodeUI != null)
            {
                nodeUI.Setup(nodeUI.nodeData, OnSkillNodeClicked, currentCharacter);
            }
        }
    }
}