using UnityEngine;

public class BringOfDeadEnemy : EnemyBase
{
    private Transform playerLightningTarget;

    public override void Setup(Transform playerTransform)
    {
        // QUAN TRỌNG: Gọi hàm Setup() của lớp cha trước tiên.
        // Việc này để đảm bảo biến "player" được gán giá trị.
        base.Setup(playerTransform);

        // Bây giờ, "player" chắc chắn đã có giá trị (nếu không null).
        // Chúng ta có thể thực hiện logic tìm kiếm một cách an toàn.
        if (player != null)
        {
            playerLightningTarget = player.Find("LightningTargetPoint");
        }

        // Thêm một cảnh báo nếu không tìm thấy để dễ gỡ lỗi
        if (playerLightningTarget == null)
        {
            Debug.LogWarning("BringOfDeadEnemy không tìm thấy 'LightningTargetPoint' trên Player! Sẽ dùng vị trí gốc của Player.", this);
            // Nếu không tìm thấy, sẽ dùng vị trí của player như cũ để tránh lỗi
            playerLightningTarget = player;
        }
    }

    public void AnimationEvent_SummonLightning()
    {
        // Kiểm tra xem skill hiện tại có prefab để triệu hồi không
        // ✨ Thêm một lớp kiểm tra an toàn cho playerLightningTarget
        if (currentSkill == null || currentSkill.projectilePrefab == null || playerLightningTarget == null) return;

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
}