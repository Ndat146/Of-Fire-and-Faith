using UnityEngine;

// Knight không cần làm gì nhiều nữa, chỉ cần thêm hành vi riêng khi chết nếu muốn
public class Knight : EnemyBase
{
    // Hàm Start và Update không cần thiết nếu không có logic đặc biệt,
    // chúng sẽ tự động kế thừa từ EnemyBase.
    // Chúng ta có thể xóa chúng đi cho gọn.
    // protected override void Start()
    // {
    //     base.Start();
    // }

    // THAY ĐỔI 1: Xóa hoàn toàn hàm Update() và TakeDamageEnemy() cũ.
    // Chúng không còn phù hợp với kiến trúc mới.

    // THAY ĐỔI 2: Ghi đè hàm HandleDeath() thay vì Die().
    protected override void HandleDeath()
    {
        // QUAN TRỌNG: Luôn gọi hàm của lớp cha trước tiên!
        // Việc này để đảm bảo tất cả logic chung như thông báo cho RoomManager,
        // tắt collider, v.v. được thực hiện.
        base.HandleDeath();

        // Sau khi các việc chung đã xong, thêm logic chết riêng của Knight ở đây.
        Debug.Log("Knight died with honor!");
    }
}