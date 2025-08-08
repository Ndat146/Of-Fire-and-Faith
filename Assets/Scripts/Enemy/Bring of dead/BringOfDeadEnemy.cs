using UnityEngine;

public class BringOfDeadEnemy : EnemyBase
{
    public void AnimationEvent_SummonLightning()
    {
        // Kiểm tra xem có mục tiêu không
        if (player == null) return;
        // Kiểm tra xem skill hiện tại có prefab để triệu hồi không
        if (currentSkill == null || currentSkill.projectilePrefab == null) return;

        // 1. Lấy vị trí hiện tại của người chơi
        Vector3 targetPosition = player.position;

        // 2. Tạo ra tia sét tại vị trí đó
        GameObject lightningGO = Instantiate(currentSkill.projectilePrefab, targetPosition, Quaternion.identity);
        
        // 3. Truyền thông số sát thương vào cho tia sét
        Spell lightningBolt = lightningGO.GetComponent<Spell>();
        if (lightningBolt != null)
        {
            // Tính sát thương dựa trên sát thương cơ bản của quái và hệ số nhân của skill
            int finalDamage = Mathf.RoundToInt(stats.baseAttackDamage * currentSkill.damageMultiplier);
            lightningBolt.damage = finalDamage;
        }
    }
    protected override void HandleDeath()
    {
        // QUAN TRỌNG: Luôn gọi hàm của lớp cha trước.
        base.HandleDeath();

        // Thêm logic chết riêng của BringOfDeadEnemy ở đây.
        // Ví dụ: Tạo ra một vụ nổ hoặc triệu hồi một con quái nhỏ hơn.
        Debug.Log("BringOfDeadEnemy has fallen and will rise again!");
    }
}