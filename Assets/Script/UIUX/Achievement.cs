// Achievement.cs

using UnityEngine;

// [System.Serializable] cho phép chúng ta thấy và chỉnh sửa class này trong Inspector của Unity.
[System.Serializable]
public class Achievement
{
    // Một ID độc nhất để nhận diện thành tựu, ví dụ: "FIRST_BOSS_DEFEATED"
    public string id;

    // Tên của thành tựu sẽ hiển thị cho người chơi, ví dụ: "Đánh bại Boss Cauchon"
    public string title;

    // Mô tả chi tiết hơn về thành tựu
    [TextArea] // Biến description thành một ô văn bản lớn hơn trong Inspector
    public string description;

    // Icon sẽ hiển thị khi thành tựu chưa được mở khóa
    public Sprite lockedIcon;

    // Icon sẽ hiển thị khi thành tựu ĐÃ được mở khóa
    public Sprite unlockedIcon;

    // Biến để theo dõi trạng thái của thành tựu
    [HideInInspector] // Ẩn biến này khỏi Inspector, vì nó sẽ được quản lý bằng code
    public bool isUnlocked;
}
