using UnityEngine;

public class CharacterStats : MonoBehaviour
{
    [Tooltip("Sát thương cơ bản của nhân vật, làm nền tảng cho mọi tính toán")]
    public int baseAttackDamage = 10;

    // Trong tương lai, bạn có thể dễ dàng thêm các chỉ số khác vào đây
    // public int defense = 5;
    // public float criticalChance = 0.05f;
    // public float criticalMultiplier = 1.5f;
}