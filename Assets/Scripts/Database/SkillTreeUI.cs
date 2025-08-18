// File: SkillTreeUI.cs
using UnityEngine;
using System.Collections.Generic;

public class SkillTreeUI : MonoBehaviour
{
    [Header("Setup")]
    public GameObject nodePrefab;
    public Transform container;
    
    [Header("Data")]
    public List<SkillTreeNodeData> skillNodes; // Kéo tất cả SO của skill vào đây

    void OnEnable()
    {
        GenerateTree();
    }

    public void GenerateTree()
    {
        // Xóa các node cũ trước khi tạo mới
        foreach (Transform child in container)
        {
            Destroy(child.gameObject);
        }

        // Tạo UI cho từng node
        foreach (var nodeData in skillNodes)
        {
            GameObject nodeGO = Instantiate(nodePrefab, container);
            SkillNodeUI nodeUI = nodeGO.GetComponent<SkillNodeUI>();
            // Truyền dữ liệu và hàm callback để xử lý khi nút được bấm
            nodeUI.Setup(nodeData, OnSkillNodeClicked);
        }
    }

    // Hàm này được gọi bởi SkillNodeUI khi người chơi bấm vào một node
    private void OnSkillNodeClicked(SkillNodeUI clickedNode)
    {
        PlayerData playerData = FirebaseDataManager.Instance.LocalPlayerData;
        CharacterData character = playerData.characters["Character_Knight"];
        
        // Kiểm tra đủ điểm kỹ năng
        if (character.skillPoints >= clickedNode.nodeData.skillPointCost)
        {
            character.skillPoints -= clickedNode.nodeData.skillPointCost;
            // Đánh dấu kỹ năng đã được mở khóa
            playerData.characters["Character_Knight"].unlockedSkills[clickedNode.nodeData.nodeId] = true;

            Debug.Log($"Unlocked skill: {clickedNode.nodeData.nodeId}");

            // Lưu lại dữ liệu lên server
            _ = FirebaseDataManager.Instance.SavePlayerData();
            
            // Tạo lại cây kỹ năng để cập nhật trạng thái các node khác
            GenerateTree();
        }
        else
        {
            Debug.Log("Not enough skill points!");
        }
    }
}