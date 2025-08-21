using UnityEngine;
using TMPro;
using DG.Tweening;

// Gắn script này vào GameObject chứa Text thông báo
[RequireComponent(typeof(CanvasGroup))]
public class NotificationController : MonoBehaviour
{
    private TextMeshProUGUI notificationText;
    private CanvasGroup canvasGroup;
    private Sequence notificationSequence;

    [Header("Animation Settings")]
    public float fadeInDuration = 0.3f;
    public float displayDuration = 1.5f;
    public float fadeOutDuration = 0.5f;

    void Awake()
    {
        // Tự động lấy các component cần thiết
        canvasGroup = GetComponent<CanvasGroup>();
        notificationText = GetComponent<TextMeshProUGUI>();

        // Ẩn thông báo đi lúc đầu
        canvasGroup.alpha = 0;
        gameObject.SetActive(false);
    }

    /// <summary>
    /// Hiển thị thông báo với một nội dung cho trước.
    /// </summary>
    public void ShowNotification(string message)
    {
        // Kích hoạt GameObject
        gameObject.SetActive(true);
        notificationText.text = message;

        // Dừng mọi animation cũ để tránh xung đột
        notificationSequence?.Kill();

        // Đặt lại alpha để bắt đầu animation mới
        canvasGroup.alpha = 0;

        // Dùng DOTween Sequence để tạo chuỗi animation: Hiện ra -> Đợi -> Mờ đi
        notificationSequence = DOTween.Sequence();
        notificationSequence.Append(canvasGroup.DOFade(1, fadeInDuration));
        notificationSequence.AppendInterval(displayDuration);
        notificationSequence.Append(canvasGroup.DOFade(0, fadeOutDuration))
                          .OnComplete(() => {
                              // Tắt GameObject đi sau khi animation kết thúc
                              gameObject.SetActive(false);
                          });

        // <<< THÊM DÒNG NÀY VÀO CUỐI CÙNG >>>
        // Ra lệnh cho Sequence này bỏ qua Time.timeScale
        notificationSequence.SetUpdate(true);
    }
}
