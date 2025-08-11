// File: DraggableUIButton.cs (Phiên bản cuối cùng - Sửa lỗi nhảy vị trí)
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class DraggableUIButton : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Tooltip("Một ID độc nhất cho nút này để lưu và tải, ví dụ: 'JumpButton', 'AttackButton'")]
    public string buttonId;

    [Tooltip("Khoảng cách tối thiểu (bằng pixel) mà người dùng phải kéo để nút bắt đầu di chuyển.")]
    public float dragThreshold = 10f;

    [HideInInspector]
    public bool isDraggable = false;

    private RectTransform rectTransform;
    private Canvas canvas;

    // <<< THAY ĐỔI: Chỉ cần 2 biến này
    private Vector2 dragStartMousePosition; // Tọa độ chuột/ngón tay lúc bắt đầu kéo
    private Vector2 dragStartButtonPosition; // Tọa độ của nút lúc bắt đầu kéo

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
        canvas = GetComponentInParent<Canvas>();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (!isDraggable) return;

        // <<< THAY ĐỔI: Ghi lại cả vị trí của chuột/ngón tay và vị trí của nút
        dragStartMousePosition = eventData.position;
        dragStartButtonPosition = rectTransform.anchoredPosition;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!isDraggable) return;

        // <<< THAY ĐỔI: Logic tính toán hoàn toàn mới và đơn giản hơn

        // 1. Tính toán xem ngón tay/chuột đã di chuyển được bao xa so với lúc bắt đầu
        Vector2 mouseDelta = eventData.position - dragStartMousePosition;

        // 2. Chỉ di chuyển nếu khoảng cách kéo lớn hơn ngưỡng
        if (mouseDelta.magnitude > dragThreshold)
        {
            // 3. Vị trí mới của nút = Vị trí gốc của nút + Độ dịch chuyển của chuột/ngón tay
            // Chúng ta cần chia cho "scaleFactor" của Canvas để tọa độ được chính xác
            // trên các màn hình có độ phân giải khác nhau.
            rectTransform.anchoredPosition = dragStartButtonPosition + (mouseDelta / canvas.scaleFactor);
        }
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        // Không cần làm gì ở đây trong phiên bản này
    }
}