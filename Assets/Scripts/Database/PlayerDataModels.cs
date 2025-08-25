// File: PlayerDataModels.cs
using System.Collections.Generic;

[System.Serializable]
public class StatLevels
{
    public int hp = 0;
    public int atk = 0;
    public int spd = 0;
}

[System.Serializable]
public class CharacterData
{
    public int level = 1;
    public int exp = 0;
    public int skillPoints = 0;
    public StatLevels statLevels = new StatLevels();
    public Dictionary<string, bool> unlockedSkills = new Dictionary<string, bool>();
    public Dictionary<string, int> skillLevels = new Dictionary<string, int>(); 

}

[System.Serializable]
public class PlayerCurrency
{
    public long gold = 0;
}

[System.Serializable]
public class PlayerData
{
    public PlayerCurrency currency = new PlayerCurrency();
    public Dictionary<string, CharacterData> characters = new Dictionary<string, CharacterData>();
    
    public int highScore = 0;
    public string username = "Player";
}