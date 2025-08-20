using UnityEngine;
using Unity.Cinemachine;
using System.Collections.Generic; // Cần cho Dictionary

public class PlayerSpawner : MonoBehaviour
{
    [Header("Cấu hình")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnHeightOffset = 10f;

    [Header("Dependencies")]
    [SerializeField] private CinemachineCamera virtualCamera;
    [Tooltip("Kéo TẤT CẢ các file SkillTreeNodeData của game vào đây để tra cứu")]
    public List<SkillTreeNodeData> allSkillNodesInGame;
    
    private Dictionary<string, SkillTreeNodeData> skillNodeLookup;

    private void Awake()
    {
        // Tạo một dictionary để tra cứu nhanh nodeId
        skillNodeLookup = new Dictionary<string, SkillTreeNodeData>();
        foreach(var node in allSkillNodesInGame)
        {
            skillNodeLookup[node.nodeId] = node;
        }
        if (virtualCamera == null)
        {
            Debug.LogWarning("Virtual Camera chưa được gán, đang tự động tìm kiếm...");
            virtualCamera = FindObjectOfType<CinemachineCamera>();
        }
        SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        CharacterInfo selectedCharInfo = CharacterManager.Instance.SelectedCharacter;
        string charId = selectedCharInfo.CharacterID;
        PlayerData playerData = FirebaseDataManager.Instance.LocalPlayerData;
        CharacterData upgradedData = playerData.characters[charId];

        GameObject playerInstance = Instantiate(playerPrefab, spawnPoint.position + Vector3.up * spawnHeightOffset, Quaternion.identity);

        PlayerCombat playerCombat = playerInstance.GetComponent<PlayerCombat>();
        HealthSystem healthSystem = playerInstance.GetComponent<HealthSystem>();

        // 1. ÁP DỤNG NÂNG CẤP CHỈ SỐ
        var progression = selectedCharInfo.ProgressionData;
        var baseStats = selectedCharInfo.BaseStatsData;
        
        CharacterStats runtimeStats = Instantiate(baseStats);
        runtimeStats.maxHealth = baseStats.maxHealth + (upgradedData.statLevels.hp * progression.hpPerLevel);
        runtimeStats.baseAttackDamage = baseStats.baseAttackDamage + (upgradedData.statLevels.atk * progression.atkPerLevel);
        runtimeStats.moveSpeed = baseStats.moveSpeed + (upgradedData.statLevels.spd * progression.spdPerLevel);
        
        playerCombat.stats = runtimeStats;
        healthSystem.Initialize(runtimeStats.maxHealth);

        // 2. ÁP DỤNG NÂNG CẤP KỸ NĂNG
        ApplySkillUpgrades(playerCombat, upgradedData);
        
        // ... Các thiết lập khác ...
        GameUIManager.Instance.RegisterPlayer(healthSystem);
        playerInstance.GetComponent<PlayerMovement>().InitiateSpawnSequence();
        virtualCamera.Follow = playerInstance.transform;
    }

    private void ApplySkillUpgrades(PlayerCombat playerCombat, CharacterData upgradedData)
    {
        // Tạo một dictionary để chứa các bản sao runtime của SkillData
        var runtimeSkills = new Dictionary<SkillData, SkillData>();

        // Giả sử PlayerCombat có một mảng chứa các SO SkillData gốc
        foreach (var baseSkill in playerCombat.baseSkills) 
        {
            runtimeSkills[baseSkill] = Instantiate(baseSkill);
        }

        // Đọc các cấp độ kỹ năng đã lưu
        foreach (var skillLevelPair in upgradedData.skillLevels)
        {
            string nodeId = skillLevelPair.Key;
            int level = skillLevelPair.Value;

            if (skillNodeLookup.TryGetValue(nodeId, out SkillTreeNodeData nodeData))
            {
                SkillData targetBaseSkill = nodeData.targetSkillData;
                if (targetBaseSkill != null && runtimeSkills.ContainsKey(targetBaseSkill))
                {
                    var runtimeSkill = runtimeSkills[targetBaseSkill];
                    float totalUpgradeValue = level * nodeData.upgradeValue;

                    switch (nodeData.upgradeType)
                    {
                        case SkillUpgradeType.DamageMultiplier:
                            runtimeSkill.damageMultiplier += totalUpgradeValue;
                            break;
                        case SkillUpgradeType.CooldownReduction:
                            runtimeSkill.cooldown = Mathf.Max(0.1f, runtimeSkill.cooldown - totalUpgradeValue);
                            break;
                        case SkillUpgradeType.HealAmount:
                            runtimeSkill.healAmount += (int)totalUpgradeValue;
                            break;
                        // ... Thêm các case khác ...
                    }
                }
            }
        }
        
        // Gán lại bộ kỹ năng đã được nâng cấp cho PlayerCombat
        // Bạn cần thêm một hàm trong PlayerCombat để nhận bộ kỹ năng mới này
        playerCombat.SetRuntimeSkills(runtimeSkills);
    }
}