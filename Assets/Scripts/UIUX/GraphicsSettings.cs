using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class GraphicsSettings : MonoBehaviour
{
    // Struct để lưu trữ một bản sao của các cài đặt
    private struct SettingsSnapshot
    {
        public int resolutionIndex;
        public bool isFullscreen;
        public bool isLightingOn;
        public bool isVFXOn;
    }

    [Header("UI Elements")]
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;
    public Toggle lightingToggle;
    public Toggle vfxToggle;

    private Resolution[] resolutions;
    private SettingsSnapshot savedSettings; // Lưu trạng thái khi panel được mở hoặc sau khi lưu
    private bool isInitializing = false;

    void Awake()
    {
        // Lọc danh sách độ phân giải để chỉ hiển thị các tỷ lệ phổ biến
        var whitelist = new List<Vector2Int>
        {
            new Vector2Int(1280, 720), new Vector2Int(1366, 768),
            new Vector2Int(1600, 900), new Vector2Int(1920, 1080),
            new Vector2Int(2560, 1440), new Vector2Int(3840, 2160)
        };
        resolutions = Screen.resolutions.Where(res => whitelist.Contains(new Vector2Int(res.width, res.height)))
                                      .Distinct().ToArray();

        resolutionDropdown.ClearOptions();
        resolutionDropdown.AddOptions(resolutions.Select(res => $"{res.width} x {res.height}").ToList());
    }

    private void OnEnable()
    {
        // Khi panel được bật, tải và áp dụng các cài đặt đã lưu
        LoadAndApplySavedSettings();
    }

    public void LoadAndApplySavedSettings()
    {
        isInitializing = true;

        // Tải tất cả giá trị từ PlayerPrefs hoặc dùng giá trị mặc định
        savedSettings.resolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", resolutions.Length - 1);
        savedSettings.isFullscreen = PlayerPrefs.GetInt("IsFullscreen", 1) == 1;
        savedSettings.isLightingOn = PlayerPrefs.GetInt("LightingEnabled", 1) == 1;
        savedSettings.isVFXOn = PlayerPrefs.GetInt("VFXEnabled", 1) == 1;

        // Cập nhật giao diện (UI) mà không kích hoạt sự kiện OnValueChanged
        resolutionDropdown.SetValueWithoutNotify(savedSettings.resolutionIndex);
        fullscreenToggle.SetIsOnWithoutNotify(savedSettings.isFullscreen);
        lightingToggle.SetIsOnWithoutNotify(savedSettings.isLightingOn);
        vfxToggle.SetIsOnWithoutNotify(savedSettings.isVFXOn);

        // Áp dụng tất cả các cài đặt này vào game
        ApplyCurrentSettings();

        isInitializing = false;
    }

    public void ApplyAndSaveSettings()
    {
        // Áp dụng cài đặt hiện tại trên UI
        ApplyCurrentSettings();

        // Lưu các giá trị hiện tại trên UI vào PlayerPrefs
        PlayerPrefs.SetInt("ResolutionIndex", resolutionDropdown.value);
        PlayerPrefs.SetInt("IsFullscreen", fullscreenToggle.isOn ? 1 : 0);
        PlayerPrefs.SetInt("LightingEnabled", lightingToggle.isOn ? 1 : 0);
        PlayerPrefs.SetInt("VFXEnabled", vfxToggle.isOn ? 1 : 0);
        PlayerPrefs.Save();

        // Chụp lại trạng thái vừa lưu làm "trạng thái đã lưu" mới
        savedSettings.resolutionIndex = resolutionDropdown.value;
        savedSettings.isFullscreen = fullscreenToggle.isOn;
        savedSettings.isLightingOn = lightingToggle.isOn;
        savedSettings.isVFXOn = vfxToggle.isOn;

        Debug.Log("Graphics Settings Saved & Applied!");
    }

    // Hàm trung tâm để áp dụng tất cả các cài đặt đồ họa
    private void ApplyCurrentSettings()
    {
        // 1. Áp dụng Độ phân giải và Toàn màn hình
        Resolution res = resolutions[resolutionDropdown.value];
        Screen.SetResolution(res.width, res.height, fullscreenToggle.isOn);

        // 2. Áp dụng Ánh sáng và VFX qua GameSettingsManager
        if (GameSettingsManager.Instance != null)
        {
            GameSettingsManager.Instance.SetLighting(lightingToggle.isOn);
            GameSettingsManager.Instance.SetVFX(vfxToggle.isOn);
        }
    }

    /// <summary>
    /// Kiểm tra xem các cài đặt hiện tại trên UI có khác với lần lưu cuối không.
    /// </summary>
    public bool IsDirty()
    {
        if (isInitializing) return false;

        if (resolutionDropdown.value != savedSettings.resolutionIndex) return true;
        if (fullscreenToggle.isOn != savedSettings.isFullscreen) return true;
        if (lightingToggle.isOn != savedSettings.isLightingOn) return true;
        if (vfxToggle.isOn != savedSettings.isVFXOn) return true;

        return false;
    }

    /// <summary>
    /// Hủy bỏ các thay đổi bằng cách tải lại cài đặt đã lưu.
    /// </summary>
    public void RevertChanges()
    {
        LoadAndApplySavedSettings();
    }
}
