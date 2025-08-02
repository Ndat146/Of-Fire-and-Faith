using UnityEngine;

public class BringOfDeadEnemy : EnemyBase
{
    // Tương tự Knight, chúng ta xóa các hàm không cần thiết.

    // THAY ĐỔI 1: Xóa hoàn toàn hàm Update() và TakeDamageEnemy() cũ.

    // THAY ĐỔI 2: Ghi đè hàm HandleDeath() thay vì Die().
    protected override void HandleDeath()
    {
        // QUAN TRỌNG: Luôn gọi hàm của lớp cha trước.
        base.HandleDeath();

        // Thêm logic chết riêng của BringOfDeadEnemy ở đây.
        // Ví dụ: Tạo ra một vụ nổ hoặc triệu hồi một con quái nhỏ hơn.
        Debug.Log("BringOfDeadEnemy has fallen and will rise again!");
    }
}