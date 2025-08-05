// File: SkillData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkillData", menuName = "GameData/Skill Data")]
public class SkillData : ScriptableObject
{
    public string skillName;
    public string animationTrigger;

    [Header("Cooldown")]
    [Tooltip("Thời gian hồi chiêu của kỹ năng (tính bằng giây)")]
    public float cooldown = 1f;

    [Header("Damage & Hitbox")]
    public float damageMultiplier = 1f;
    public int hitboxIndex = 0;

    [Header("Knockback")]
    [Tooltip("Lực đẩy tác động lên kẻ địch khi trúng đòn. Đặt là 0 nếu không có.")]
    public float knockbackForce = 0f;

    [Header("Projectile (Kiếm khí)")]
    [Tooltip("Prefab của kiếm khí sẽ được bắn ra. Để trống nếu đây không phải skill bắn.")]
    public GameObject projectilePrefab;
    [Tooltip("Tốc độ bay của kiếm khí")]
    public float projectileSpeed = 10f;

    [Header("Healing")]
    [Tooltip("Lượng máu được hồi. Đặt là 0 nếu đây không phải skill hồi máu.")]
    public int healAmount = 0;

    [Header("Buff")]
    [Tooltip("Hệ số nhân với sát thương cơ bản khi buff. Ví dụ: 1.5 = tăng 50% sát thương. Đặt là 0 nếu không có buff.")]
    public float attackBuffMultiplier = 0f;
    [Tooltip("Thời gian hiệu lực của buff (tính bằng giây)")]
    public float buffDuration = 0f;
}