// File: SkillData.cs
using UnityEngine;

[CreateAssetMenu(fileName = "NewSkillData", menuName = "GameData/Skill Data")]
public class SkillData : ScriptableObject
{
    [Tooltip("Tên của đòn đánh/kỹ năng để dễ nhận biết (ví dụ: 'Light Attack 1', 'Ground Slam')")]
    public string skillName;

    [Header("Animation")]
    [Tooltip("Tên của Trigger trong Animator để kích hoạt animation tương ứng")]
    public string animationTrigger;

    [Header("Combat Properties")]
    [Tooltip("Hệ số nhân với sát thương cơ bản (baseAttackDamage). Ví dụ: 1.2 = 120% sát thương")]
    public float damageMultiplier = 1f;

    [Tooltip("Chỉ số (index) của Hitbox sẽ được kích hoạt cho đòn đánh này. Dựa trên mảng 'attackHitboxes' của nhân vật/quái.")]
    public int hitboxIndex = 0;

    // Mở rộng trong tương lai
    // [Tooltip("Lực đẩy tác động lên kẻ địch khi trúng đòn")]
    // public float knockbackForce = 5f;
    //
    // [Tooltip("Prefab hiệu ứng hình ảnh (VFX) sẽ được tạo ra khi tung chiêu")]
    // public GameObject skillVFX;
    //
    // [Tooltip("Thời gian hồi chiêu (cooldown) của kỹ năng này")]
    // public float cooldown = 0f;
}