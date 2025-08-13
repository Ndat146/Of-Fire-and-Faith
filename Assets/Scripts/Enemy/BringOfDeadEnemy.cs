using UnityEngine;

public class BringOfDeadEnemy : EnemyBase
{
    private Transform playerLightningTarget;

    // Sửa lại hàm Awake (hoặc Start) để tìm điểm nhắm này
    protected override void Awake()
    {
        base.Awake(); // Gọi hàm Awake của lớp cha

        // Sau khi đã tìm thấy player, hãy tìm object con "LightningTargetPoint"
        if (player != null)
        {
            playerLightningTarget = player.Find("LightningTargetPoint");
        }

        // Thêm một cảnh báo nếu không tìm thấy để dễ gỡ lỗi
        if (playerLightningTarget == null)
        {
            Debug.LogWarning("BringOfDeadEnemy không tìm thấy 'LightningTargetPoint' trên Player!", this);
            // Nếu không tìm thấy, sẽ dùng vị trí của player như cũ để tránh lỗi
            playerLightningTarget = player;
        }
    }
    public void AnimationEvent_SummonLightning()
    {
        // Kiểm tra xem có mục tiêu không
        if (player == null) return;
        // Kiểm tra xem skill hiện tại có prefab để triệu hồi không
        if (currentSkill == null || currentSkill.projectilePrefab == null) return;

        // 1. Lấy vị trí hiện tại của người chơi
        Vector3 targetPosition = playerLightningTarget.position;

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