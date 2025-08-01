// FadeIn.cs
using UnityEngine;
using DG.Tweening; // <<< DOTWEEN: Thêm thư viện DoTween

public class FadeIn : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float fadeDuration = 2f;

    void Start()
    {
        if (canvasGroup == null)
        {
            Debug.LogError("CanvasGroup not assigned on FadeIn script!", this.gameObject);
            return;
        }

        canvasGroup.alpha = 1f;

        // Chạy animation fade out và tắt object khi xong
        canvasGroup.DOFade(0f, fadeDuration)
            .SetEase(Ease.OutQuad) // Thêm Ease để mượt hơn
            .OnComplete(() => {
                gameObject.SetActive(false);
            });
    }
}