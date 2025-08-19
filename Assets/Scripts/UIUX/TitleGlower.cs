using UnityEngine;
using UnityEngine.UI;

public class TitleGlower : MonoBehaviour
{
    [Header("Glow Settings")]
    [SerializeField, Tooltip("Độ sáng tối thiểu của hiệu ứng Glow")]
    private float minIntensity = 1.0f;
    [SerializeField, Tooltip("Độ sáng tối đa của hiệu ứng Glow")]
    private float maxIntensity = 2.5f;
    [SerializeField, Tooltip("Tốc độ chớp nháy của hiệu ứng Glow")]
    private float flickerSpeed = 1.5f;

    // <<< THÊM CÁC THAM SỐ CHO LỬA VIỀN >>>
    [Header("Fire Border Settings")]
    [SerializeField, Tooltip("Màu của lửa")]
    private Color fireColor = Color.yellow;
    [SerializeField, Tooltip("Độ sáng tổng thể của lửa")]
    private float fireIntensity = 2.0f;
    [SerializeField, Tooltip("Tốc độ di chuyển của lửa")]
    private float fireSpeed = 0.5f;

    private Material glowMaterial;

    void Start()
    {
        Image titleImage = GetComponent<Image>();
        if (titleImage == null)
        {
            Debug.LogError("TitleGlower script needs an Image component to work with.", this);
            enabled = false;
            return;
        }

        glowMaterial = Instantiate(titleImage.material);
        titleImage.material = glowMaterial;
    }

    void Update()
    {
        // --- Phần hiệu ứng Glow cũ giữ nguyên ---
        float noise = Mathf.PerlinNoise(Time.time * flickerSpeed, 0);
        float targetIntensity = Mathf.Lerp(minIntensity, maxIntensity, noise);
        glowMaterial.SetFloat("_GlowIntensity", targetIntensity);

        // <<< THÊM CODE ĐIỀU KHIỂN LỬA VIỀN >>>
        // "_FireColor", "_FireIntensity", "_FireSpeed" phải trùng với tên bạn đặt trong Shader Graph
        glowMaterial.SetColor("_FireColor", fireColor);
        glowMaterial.SetFloat("_FireIntensity", fireIntensity);
        glowMaterial.SetFloat("_FireSpeed", fireSpeed);
    }
}