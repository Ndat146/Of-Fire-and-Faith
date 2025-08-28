// File: SkillData.cs
using System.Collections.Generic;
using UnityEngine;
public enum ProjectileBehaviour
{
    Impact, // Va chạm, gây sát thương/knockback rồi biến mất
    Push    // Bay xuyên qua, đẩy kẻ địch đi theo
}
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
    [Tooltip("Góc của lực đẩy (tính bằng độ). 0 = đẩy ngang, 45 = đẩy chéo, 90 = hất thẳng lên trời.")]
    [Range(0f, 90f)] // Giới hạn giá trị từ 0 đến 90 độ cho dễ chỉnh
    public float knockbackAngle = 45f;

    [Header("Summon / Effect")]
    [Tooltip("Prefab của hiệu ứng/vật thể sẽ được tạo ra.")]
    public GameObject effectPrefab;
    
    [Header("Projectile")]
    [Tooltip("Prefab của kiếm khí sẽ được bắn ra. Để trống nếu đây không phải skill bắn.")]
    public GameObject projectilePrefab;
    [Tooltip("Tốc độ bay của kiếm khí")]
    public float projectileSpeed = 10f;
    [Tooltip("Thời gian tồn tại của kiếm khí (giây) trước khi tự hủy")]
    public float projectileLifetime = 3f; // ✨ THÊM DÒNG NÀY
    [Tooltip("Hành vi của projectile khi va chạm")]
    public ProjectileBehaviour behaviour = ProjectileBehaviour.Impact;

    [Header("Healing")]
    [Tooltip("Lượng máu được hồi. Đặt là 0 nếu đây không phải skill hồi máu.")]
    public int healAmount = 0;

    [Header("Buff")]
    [Tooltip("Hệ số nhân với sát thương cơ bản khi buff. Ví dụ: 1.5 = tăng 50% sát thương. Đặt là 0 nếu không có buff.")]
    public float attackBuffMultiplier = 0f;
    [Tooltip("Thời gian hiệu lực của buff (tính bằng giây)")]
    public float buffDuration = 0f;
    [Header("Debuff on Hit")]
    [Tooltip("Hệ số làm chậm tốc độ di chuyển của mục tiêu. Ví dụ: 0.7 = giảm 30% tốc độ. Đặt là 1 nếu không có hiệu ứng.")]
    [Range(0f, 1f)]
    public float slowMultiplier = 1f; // Mặc định là 1 (không làm chậm)
    [Tooltip("Thời gian hiệu lực của debuff làm chậm (tính bằng giây).")]
    public float slowDuration = 0f;
    [Header("Movement / Dash")] // ✨ THÊM HEADER MỚI
    [Tooltip("Tốc độ của cú lướt. Đặt là 0 nếu không phải skill lướt.")]
    public float dashSpeed = 0f;

    [Tooltip("Thời gian lướt (tính bằng giây).")]
    public float dashDuration = 0f;

    [Header("Skill Upgrade Levels")]
    public List<GameObject> skillObjects;  // Danh sách các GameObject hoặc đối tượng chứa animation cho các cấp độ
}