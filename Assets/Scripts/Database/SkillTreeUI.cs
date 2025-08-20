using UnityEngine;

public class SkillTreeUI : MonoBehaviour
{
    [Header("Setup")]
    public GameObject nodePrefab;
    public Transform container;
    
    [Header("Data")]
    public System.Collections.Generic.List<SkillTreeNodeData> skillNodes;

    // Đăng ký và hủy đăng ký sự kiện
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
        // Chủ động kiểm tra nhân vật đã chọn khi panel được bật
        if (CharacterManager.Instance != null && CharacterManager.Instance.SelectedCharacter != null)
        {
            // Nếu có, vẽ cây kỹ năng ngay lập tức
            GenerateTree(CharacterManager.Instance.SelectedCharacter);
        }
    }
    // Xóa hàm OnEnable() cũ đi, chúng ta không cần nó nữa

    // Hàm này sẽ được gọi mỗi khi có nhân vật mới được chọn
    private void HandleCharacterSelection(CharacterInfo selectedCharacter)
    {
        // Khi có tín hiệu, bắt đầu vẽ lại cây kỹ năng
        GenerateTree(selectedCharacter);
    }

    // Nâng cấp hàm GenerateTree để nhận vào thông tin nhân vật
    public void GenerateTree(CharacterInfo currentCharacter)
    {
        if (container == null) return;
        
        foreach (Transform child in container)
            Destroy(child.gameObject);

        foreach (var nodeData in skillNodes)
        {
            GameObject nodeGO = Instantiate(nodePrefab, container);
            SkillNodeUI nodeUI = nodeGO.GetComponent<SkillNodeUI>();
            // Truyền cả dữ liệu nhân vật hiện tại vào hàm Setup
            nodeUI.Setup(nodeData, OnSkillNodeClicked, currentCharacter);
        }
    }

    // Nâng cấp hàm OnSkillNodeClicked để không bị hardcode
    private void OnSkillNodeClicked(SkillNodeUI clickedNode, CharacterInfo currentCharacter)
    {
        string characterId = currentCharacter.CharacterID;
        PlayerData playerData = FirebaseDataManager.Instance.LocalPlayerData;
        CharacterData characterData = playerData.characters[characterId];
        
        if (characterData.skillPoints >= clickedNode.nodeData.skillPointCost)
        {
            characterData.skillPoints -= clickedNode.nodeData.skillPointCost;
            playerData.characters[characterId].unlockedSkills[clickedNode.nodeData.nodeId] = true;

            _ = FirebaseDataManager.Instance.SavePlayerData();
            
            // Vẽ lại cây kỹ năng để cập nhật trạng thái
            GenerateTree(currentCharacter);
        }
        else
        {
            Debug.Log("Not enough skill points!");
        }
    }
}