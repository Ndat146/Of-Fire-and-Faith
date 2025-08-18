using UnityEngine;
using DG.Tweening; // Cần có DOTween

public class HPBarFeedback : MonoBehaviour
{
    [Header("Components")]
    [Tooltip("Kéo RectTransform của đối tượng bạn muốn rung vào đây (ví dụ: Health_Slider hoặc PlayerStatus_Frame)")]
    [SerializeField] private RectTransform objectToShake;

    [Tooltip("(Tùy chọn) Kéo Prefab của hiệu ứng hạt vào đây")]
    [SerializeField] private ParticleSystem hitEffectParticle;

    [Header("Shake Settings")]
    [SerializeField] private float shakeDuration = 0.2f;
    [SerializeField] private float shakeStrength = 15f;
    [SerializeField] private int shakeVibrato = 20;

    void Start()
    {
        // Tìm đối tượng Player và lấy HealthSystem
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            HealthSystem playerHealthSystem = playerObj.GetComponent<HealthSystem>();
            if (playerHealthSystem != null)
            {
                // Đăng ký hàm PlayHitFeedback vào sự kiện OnTakeDamageFeedback
                playerHealthSystem.OnTakeDamageFeedback += PlayHitFeedback;
            }
        }
    }

    private void PlayHitFeedback()
    {
        // 1. Chạy animation rung
        if (objectToShake != null)
        {
            objectToShake.DOKill(); // Dừng animation cũ nếu có
            objectToShake.DOShakePosition(shakeDuration, shakeStrength, shakeVibrato, 90f, false, true);
        }

        // 2. Kích hoạt hiệu ứng hạt
        if (hitEffectParticle != null)
        {
            hitEffectParticle.Play();
        }
    }

    // Hủy đăng ký sự kiện khi đối tượng bị phá hủy để tránh lỗi
    private void OnDestroy()
    {
        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null)
        {
            HealthSystem playerHealthSystem = playerObj.GetComponent<HealthSystem>();
            if (playerHealthSystem != null)
            {
                playerHealthSystem.OnTakeDamageFeedback -= PlayHitFeedback;
            }
        }
    }
}