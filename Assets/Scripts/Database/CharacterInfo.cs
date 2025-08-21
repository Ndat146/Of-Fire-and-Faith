// File: CharacterInfo.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterInfo", menuName = "GameData/Character Info")]
public class CharacterInfo : ScriptableObject
{
    [Tooltip("ID độc nhất, khớp với key trong database. VD: Character_Knight")]
    public string CharacterID;
    public string CharacterName;
    public Sprite CharacterPortrait; // Ảnh đại diện để hiển thị trong UI chọn nhân vật
    [Tooltip("Đánh dấu nếu đây là nhân vật khởi đầu mặc định cho người chơi mới.")]
    public bool IsDefaultCharacter = false; 
    [Header("Game Data References")]
    public CharacterStats BaseStatsData; // SO chứa chỉ số gốc (HP, ATK, SPD...)
    public CharacterProgressionData ProgressionData; // SO chứa công thức lên cấp, chi phí...
}