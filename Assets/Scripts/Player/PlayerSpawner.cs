// File: PlayerSpawner.cs (Phiên bản cuối cùng, đã sửa lỗi)
using UnityEngine;
using Unity.Cinemachine;
using System.Collections.Generic;

public class PlayerSpawner : MonoBehaviour
{
    [Header("Cấu hình")]
    [SerializeField] private GameObject playerPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private float spawnHeightOffset = 5f;

    [Header("Dependencies")]
    [SerializeField] private CinemachineCamera virtualCamera;
    [Tooltip("Kéo TẤT CẢ các file SkillTreeNodeData của game vào đây để tra cứu")]
    public List<SkillTreeNodeData> allSkillNodesInGame;

    private Dictionary<string, SkillTreeNodeData> skillNodeLookup;
    private bool playerHasSpawned = false; // Thêm cờ để đảm bảo chỉ spawn 1 lần

    private void Awake()
    {
        skillNodeLookup = new Dictionary<string, SkillTreeNodeData>();
        foreach (var node in allSkillNodesInGame)
        {
            if (node != null) skillNodeLookup[node.nodeId] = node;
        }

        // Đăng ký lắng nghe sự kiện
        FirebaseDataManager.OnDataLoaded += HandleDataLoaded;
    }

    private void OnDestroy()
    {
        // Luôn hủy đăng ký để tránh lỗi
        FirebaseDataManager.OnDataLoaded -= HandleDataLoaded;
    }

    private void OnEnable()
    {
        // Nếu dữ liệu đã có sẵn, và player chưa được spawn, thì tiến hành spawn
        if (FirebaseDataManager.IsDataLoaded && !playerHasSpawned)
        {
            HandleDataLoaded();
        }
    }

    private void HandleDataLoaded()
    {
        // Hủy đăng ký ngay để tránh gọi lại
        FirebaseDataManager.OnDataLoaded -= HandleDataLoaded;

        // Kiểm tra lại lần nữa để chắc chắn chỉ spawn 1 lần duy nhất
        if (playerHasSpawned) return;

        playerHasSpawned = true;
        SpawnPlayer();
    }

    public void SpawnPlayer()
    {
        // --- BƯỚC KIỂM TRA AN TOÀN ---
        if (CharacterManager.Instance == null || CharacterManager.Instance.SelectedCharacter == null)
        {
            Debug.LogError("LỖI SPAWN: CharacterManager hoặc SelectedCharacter chưa sẵn sàng!");
            return;
        }

        CharacterInfo selectedCharInfo = CharacterManager.Instance.SelectedCharacter;

        if (selectedCharInfo.BaseStatsData == null || selectedCharInfo.ProgressionData == null)
        {
            Debug.LogError($"LỖI SPAWN: CharacterInfo '{selectedCharInfo.name}' thiếu BaseStatsData hoặc ProgressionData!");
            return;
        }

        // --- KẾT THÚC KIỂM TRA ---

        // Logic spawn nhân vật
        string charId = selectedCharInfo.CharacterID;
        PlayerData playerData = FirebaseDataManager.Instance.LocalPlayerData;
        CharacterData upgradedData = playerData.characters[charId];

        GameObject playerInstance = Instantiate(playerPrefab, spawnPoint.position + Vector3.up * spawnHeightOffset, Quaternion.identity);

        PlayerCombat playerCombat = playerInstance.GetComponent<PlayerCombat>();
        HealthSystem healthSystem = playerInstance.GetComponent<HealthSystem>();

        var progression = selectedCharInfo.ProgressionData;
        var baseStats = selectedCharInfo.BaseStatsData;

        CharacterStats runtimeStats = Instantiate(baseStats);
        runtimeStats.maxHealth = baseStats.maxHealth + (upgradedData.statLevels.hp * progression.hpPerLevel);
        runtimeStats.baseAttackDamage = baseStats.baseAttackDamage + (upgradedData.statLevels.atk * progression.atkPerLevel);
        runtimeStats.moveSpeed = baseStats.moveSpeed + (upgradedData.statLevels.spd * progression.spdPerLevel);

        playerInstance.GetComponent<CombatController>().stats = runtimeStats;
        healthSystem.Initialize(runtimeStats.maxHealth);

        ApplySkillUpgrades(playerCombat, upgradedData);

        // Bắt đầu "giới thiệu" cho các hệ thống khác
        Debug.Log("<color=cyan>Player đã được spawn! Bắt đầu giới thiệu cho các hệ thống khác...</color>");

        // 1. Giới thiệu cho Camera
        if (virtualCamera != null)
        {
            virtualCamera.Follow = playerInstance.transform;
        }
        else
        {
            Debug.LogError("LỖI SPAWN: Virtual Camera chưa được gán trong Inspector của PlayerSpawner!");
        }

        // 2. Giới thiệu cho UI
        if (GameUIManager.Instance != null)
        {
            //GameplayManager.Instance.RegisterPlayer(healthSystem);
        }

        // 3. Ra lệnh cho LevelManager bắt đầu
        LevelManager levelManager = FindObjectOfType<LevelManager>();
        if (levelManager != null)
        {
            levelManager.StartLevel();
        }
    }

    private void ApplySkillUpgrades(PlayerCombat playerCombat, CharacterData upgradedData)
    {
        var runtimeSkills = new Dictionary<SkillData, SkillData>();
        foreach (var baseSkill in playerCombat.baseSkills)
        {
            runtimeSkills[baseSkill] = Instantiate(baseSkill);
        }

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
                            // Lưu ý: giảm hồi chiêu là phép trừ
                            runtimeSkill.cooldown -= totalUpgradeValue;
                            break;
                        case SkillUpgradeType.HealAmount:
                            runtimeSkill.healAmount += (int)totalUpgradeValue;
                            break;
                        case SkillUpgradeType.BuffDuration:
                            runtimeSkill.buffDuration += totalUpgradeValue;
                            break;
                        // ✨ CÁC CASE MỚI CHO DASH
                        case SkillUpgradeType.DashSpeedIncrease:
                            runtimeSkill.dashSpeed += totalUpgradeValue;
                            break;
                        case SkillUpgradeType.DashDurationIncrease:
                            runtimeSkill.dashDuration += totalUpgradeValue;
                            break;
                        case SkillUpgradeType.AttackBuffMultiplier:
                            runtimeSkill.attackBuffMultiplier += totalUpgradeValue;
                            break;
                    }
                }
            }
        }
        playerCombat.SetRuntimeSkills(runtimeSkills);
    }
}