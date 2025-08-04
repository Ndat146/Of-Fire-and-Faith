// File: UIMovementButton.cs
using UnityEngine;
using UnityEngine.EventSystems; // Rất quan trọng, cần để sử dụng IPointer...Handler

// Kế thừa từ IPointerDownHandler và IPointerUpHandler
public class UIMovementButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    // Một biến public để các script khác có thể đọc được trạng thái của nút này
    // { get; private set; } nghĩa là chỉ script này mới có thể thay đổi giá trị (private set),
    // nhưng script khác có thể đọc giá trị đó (public get).
    public bool IsPressed { get; private set; }

    // Hàm này sẽ tự động được gọi khi người dùng bắt đầu nhấn vào đối tượng UI này
    public void OnPointerDown(PointerEventData eventData)
    {
        IsPressed = true;
    }

    // Hàm này sẽ tự động được gọi khi người dùng thả ngón tay ra khỏi đối tượng UI này
    public void OnPointerUp(PointerEventData eventData)
    {
        IsPressed = false;
    }

    private void OnDisable()
    {
        // Đảm bảo nút được reset trạng thái nếu nó bị vô hiệu hóa
        IsPressed = false;
    }
}