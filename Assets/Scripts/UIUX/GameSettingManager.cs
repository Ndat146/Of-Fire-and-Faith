// GameSettingsManager.cs
using UnityEngine;

public class GameSettingsManager : MonoBehaviour
{
    public static GameSettingsManager Instance { get; private set; }

    private Camera mainCamera;

    // Lưu trữ LayerMask để dễ dàng thao tác
    private int vfxLayer;
    private int dynamicLightsLayer;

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

    // Hàm bật/tắt hiển thị layer VFX
    public void SetVFX(bool isEnabled)
    {
        if (mainCamera == null) return;

        if (isEnabled)
        {
            // Bật bit của layer VFX lên
            mainCamera.cullingMask |= (1 << vfxLayer);
        }
        else
        {
            // Tắt bit của layer VFX đi
            mainCamera.cullingMask &= ~(1 << vfxLayer);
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