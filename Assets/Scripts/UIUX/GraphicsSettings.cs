// File: GraphicsSettings.cs (Phiên bản Mobile - Hoàn chỉnh)
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GraphicsSettings : MonoBehaviour
{
    // <<< THÊM VÀO: Struct để lưu trạng thái đã lưu, phục vụ cho IsDirty
    private struct SavedSettings
    {
        public int qualityIndex;
        public int fpsIndex;
        public bool isLightingOn;
        public bool isVFXOn;
    }

    [Header("Mobile UI Elements")]
    public TMP_Text qualityValueText;
    public TMP_Text fpsValueText;

    [Header("Advanced Toggles")]
    public Toggle lightingToggle;
    public Toggle vfxToggle;

    [Header("Dependencies")]
    public NotificationController notificationController;

    // --- Biến nội bộ ---
    private int currentQualityIndex;
    private int currentFpsIndex;
    private SavedSettings savedState; // <<< THÊM VÀO

    private readonly string[] qualityLevels = { "Low", "Medium", "High" };
    private readonly int[] fpsOptions = { 30, 60 };
    private bool isInitializing = false;

    private void OnEnable()
    {
        LoadSettings();
    }

    public void CycleQuality(int direction)
    {
        currentQualityIndex += direction;
        if (currentQualityIndex >= qualityLevels.Length) currentQualityIndex = 0;
        if (currentQualityIndex < 0) currentQualityIndex = qualityLevels.Length - 1;
        ApplyQualitySetting();
        UpdateUI();
    }

    public void CycleFPS(int direction)
    {
        currentFpsIndex += direction;
        if (currentFpsIndex >= fpsOptions.Length) currentFpsIndex = 0;
        if (currentFpsIndex < 0) currentFpsIndex = fpsOptions.Length - 1;
        ApplyFpsSetting();
        UpdateUI();
    }

    // <<< ĐỔI TÊN HÀM: từ SaveSettings thành tên này để UIManager gọi
    public void SaveSettings()
    {
        PlayerPrefs.SetInt("QualityIndex", currentQualityIndex);
        PlayerPrefs.SetInt("FpsIndex", currentFpsIndex);
        PlayerPrefs.SetInt("LightingEnabled", lightingToggle.isOn ? 1 : 0);
        PlayerPrefs.SetInt("VFXEnabled", vfxToggle.isOn ? 1 : 0);
        PlayerPrefs.Save();

        // <<< THÊM VÀO: Cập nhật trạng thái đã lưu sau khi bấm nút
        CaptureSavedState();

        Debug.Log("Graphics Settings Saved!");
        if (notificationController != null)
        {
            notificationController.ShowNotification("Đã lưu thành công");
        }
    }

    private void LoadSettings()
    {
        isInitializing = true;

        currentQualityIndex = PlayerPrefs.GetInt("QualityIndex", 2); // Default High
        currentFpsIndex = PlayerPrefs.GetInt("FpsIndex", 1);   // Default 60 FPS

        lightingToggle.isOn = PlayerPrefs.GetInt("LightingEnabled", 1) == 1;
        vfxToggle.isOn = PlayerPrefs.GetInt("VFXEnabled", 1) == 1;

        // <<< THÊM VÀO: Lưu lại trạng thái vừa tải
        CaptureSavedState();

        ApplyAllSettings();
        UpdateUI();

        isInitializing = false;
    }

    // <<< HÀM MỚI: Thêm lại để UIManager gọi
    public bool IsDirty()
    {
        if (isInitializing) return false;

        if (currentQualityIndex != savedState.qualityIndex) return true;
        if (currentFpsIndex != savedState.fpsIndex) return true;
        if (lightingToggle.isOn != savedState.isLightingOn) return true;
        if (vfxToggle.isOn != savedState.isVFXOn) return true;

        return false;
    }

    // <<< HÀM MỚI: Thêm lại để UIManager gọi
    public void RevertChanges()
    {
        // Chỉ cần tải lại cài đặt đã lưu là mọi thứ sẽ quay về như cũ
        LoadSettings();
    }

    private void ApplyAllSettings()
    {
        ApplyQualitySetting();
        ApplyFpsSetting();
    }

    private void ApplyQualitySetting()
    {
        QualitySettings.SetQualityLevel(currentQualityIndex);
        switch (currentQualityIndex)
        {
            case 0: lightingToggle.isOn = false; vfxToggle.isOn = false; break;
            case 1: lightingToggle.isOn = true; vfxToggle.isOn = false; break;
            case 2: lightingToggle.isOn = true; vfxToggle.isOn = true; break;
        }
        ApplyAdvancedToggles();
    }

    private void ApplyFpsSetting()
    {
        Application.targetFrameRate = fpsOptions[currentFpsIndex];
    }

    public void ApplyAdvancedToggles()
    {
        if (GameSettingsManager.Instance != null)
        {
            GameSettingsManager.Instance.SetLighting(lightingToggle.isOn);
            GameSettingsManager.Instance.SetVFX(vfxToggle.isOn);
        }
    }

    private void UpdateUI()
    {
        qualityValueText.text = qualityLevels[currentQualityIndex];
        fpsValueText.text = fpsOptions[currentFpsIndex] + " FPS";
    }

    // <<< HÀM MỚI: Helper để chụp lại trạng thái
    private void CaptureSavedState()
    {
        savedState.qualityIndex = currentQualityIndex;
        savedState.fpsIndex = currentFpsIndex;
        savedState.isLightingOn = lightingToggle.isOn;
        savedState.isVFXOn = vfxToggle.isOn;
    }
}