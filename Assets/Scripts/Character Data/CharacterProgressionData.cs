// File: CharacterProgressionData.cs
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewCharacterProgression", menuName = "GameData/Character Progression Data")]
public class CharacterProgressionData : ScriptableObject
{
    [Header("Info")]
    public string characterName;

    [Header("Level & EXP")]
    public int level = 1;
    public int currentExp = 0;
    public int expToNextLevel = 100;

    [Header("Currency & Points")]
    public int totalGold = 0;
    public int skillPoints = 0;

    [Header("Stat Upgrades")]
    public int bonusHealth = 0;
    public float bonusMoveSpeed = 0f;
    public int bonusAttackDamage = 0;
    
    public List<string> unlockedSkillIDs = new List<string>();

    public string AddExp(int amount)
    {
        currentExp += amount;
        bool didLevelUp = false;
        int levelsGained = 0;
        int skillPointsGained = 0;

        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            level++;
            levelsGained++;
            skillPoints++;
            skillPointsGained++;
            if (level % 5 == 0)
            {
                skillPoints += 2;
                skillPointsGained += 2;
            }
            expToNextLevel = Mathf.RoundToInt(expToNextLevel * 1.5f);
            didLevelUp = true;
        }

        if (didLevelUp)
        {
            return $"LÊN CẤP {levelsGained} LẦN!\n+{skillPointsGained} Điểm Kỹ Năng";
        }
        return null;
    }
}