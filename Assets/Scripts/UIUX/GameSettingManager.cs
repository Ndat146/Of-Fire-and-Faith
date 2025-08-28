// GameSettingsManager.cs
using UnityEngine;

public class GameSettingsManager : MonoBehaviour
{
    public static GameSettingsManager Instance { get; private set; }

    private Camera mainCamera;

    // Lưu trữ LayerMask để dễ dàng thao tác
    private int vfxLayer;
    private int dynamicLightsLayer;
    private void Start()
    {
        ApplyAllSavedSettings();
    }
    public void ApplyAllSavedSettings()
    {
        Debug.Log("Applying all saved graphics settings at startup...");

        // 1. Tải và áp dụng Quality Level
        int qualityIndex = PlayerPrefs.GetInt("QualityIndex", 2); // Default High
        QualitySettings.SetQualityLevel(qualityIndex);

        // 2. Tải và áp dụng FPS
        int fpsIndex = PlayerPrefs.GetInt("FpsIndex", 1); // Default 60 FPS
        int[] fpsOptions = { 30, 60 };
        Application.targetFrameRate = fpsOptions[fpsIndex];

        // 3. Tải và áp dụng các Toggles (Lighting & VFX)
        bool lightingEnabled = PlayerPrefs.GetInt("LightingEnabled", 1) == 1;
        bool vfxEnabled = PlayerPrefs.GetInt("VFXEnabled", 1) == 1;
        SetLighting(lightingEnabled);
        SetVFX(vfxEnabled);
    }

    // --- Các hàm SetVFX và SetLighting giữ nguyên ---
    public void SetVFX(bool isEnabled)
    {
        if (mainCamera == null) return;
        if (isEnabled) mainCamera.cullingMask |= (1 << vfxLayer);
        else mainCamera.cullingMask &= ~(1 << vfxLayer);
    }

    void Awake()
    {
        // Thiết lập Singleton
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Tìm camera chính và lấy chỉ số layer
            mainCamera = Camera.main;
            vfxLayer = LayerMask.NameToLayer("VFX");
            dynamicLightsLayer = LayerMask.NameToLayer("DynamicLights");
        }
        else
        {
            Destroy(gameObject);
        }
    }

    // Hàm bật/tắt hiển thị layer Ánh sáng động
    public void SetLighting(bool isEnabled)
    {
        if (mainCamera == null) return;

        if (isEnabled)
        {
            mainCamera.cullingMask |= (1 << dynamicLightsLayer);
        }
        else
        {
            mainCamera.cullingMask &= ~(1 << dynamicLightsLayer);
        }
    }
}