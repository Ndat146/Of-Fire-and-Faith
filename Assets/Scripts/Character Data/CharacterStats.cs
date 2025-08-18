// File: CharacterCoreData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewCharacterCoreData", menuName = "GameData/Character Core Data")]
public class CharacterStats : ScriptableObject
{
    [Header("Core Stats")]
    [Tooltip("Lượng máu tối đa")]
    public int maxHealth = 100;

    [Tooltip("Tốc độ di chuyển trên mặt đất")]
    public float moveSpeed = 5f;

    [Tooltip("Sát thương vật lý cơ bản. Đây là nền tảng cho mọi tính toán sát thương.")]
    public int baseAttackDamage = 10;

    [Header("Rewards")]
    [Tooltip("Lượng Vàng nhận được khi hạ gục")]
    public int goldValue = 10;
    [Tooltip("Lượng Điểm nhận được khi hạ gục")]
    public int scoreValue = 50;
}