using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;
using System.Linq;

public class GraphicsSettings : MonoBehaviour
{
    // Struct để lưu trữ trạng thái cài đặt đã được áp dụng
    private struct GraphicsData
    {
        public int resolutionIndex;
        public bool isFullscreen;
        public bool isLightingOn; // <<< THÊM VÀO
        public bool isVFXOn;      // <<< THÊM VÀO
    }

    [Header("UI Elements")]
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;
    public Toggle lightingToggle; // <<< THÊM VÀO
    public Toggle vfxToggle;      // <<< THÊM VÀO


    private Resolution[] resolutions;
    private GraphicsData savedSettings;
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

    // Tải cài đặt từ PlayerPrefs, cập nhật UI và áp dụng chúng lên game
    public void LoadAndApplySavedSettings()
    {
        isInitializing = true;

        // Tải tất cả giá trị từ PlayerPrefs hoặc dùng giá trị mặc định
        savedSettings.resolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", resolutions.Length - 1);
        savedSettings.isFullscreen = PlayerPrefs.GetInt("IsFullscreen", 1) == 1;
        savedSettings.isLightingOn = PlayerPrefs.GetInt("LightingEnabled", 1) == 1; // <<< THÊM VÀO
        savedSettings.isVFXOn = PlayerPrefs.GetInt("VFXEnabled", 1) == 1;           // <<< THÊM VÀO
        bool isVoiceOn = PlayerPrefs.GetInt("IsVoiceOn", 1) == 1;
        bool isSfxOn = PlayerPrefs.GetInt("IsSfxOn", 1) == 1;


        // Cập nhật giao diện (UI) mà không kích hoạt sự kiện OnValueChanged
        resolutionDropdown.SetValueWithoutNotify(savedSettings.resolutionIndex);
        fullscreenToggle.SetIsOnWithoutNotify(savedSettings.isFullscreen);
        lightingToggle.SetIsOnWithoutNotify(savedSettings.isLightingOn); // <<< THÊM VÀO
        vfxToggle.SetIsOnWithoutNotify(savedSettings.isVFXOn);           // <<< THÊM VÀO

        // Áp dụng tất cả các cài đặt này vào game
        ApplyAllSettings();

        isInitializing = false;
    }

    // Áp dụng các cài đặt hiện tại trên UI và lưu chúng vào PlayerPrefs
    public void ApplyAndSaveSettings()
    {
        // Áp dụng cài đặt lên game
        ApplyAllSettings();

        // Lưu các giá trị hiện tại trên UI vào PlayerPrefs
        PlayerPrefs.SetInt("ResolutionIndex", resolutionDropdown.value);
        PlayerPrefs.SetInt("IsFullscreen", fullscreenToggle.isOn ? 1 : 0);
        PlayerPrefs.SetInt("LightingEnabled", lightingToggle.isOn ? 1 : 0); // <<< THÊM VÀO
        PlayerPrefs.SetInt("VFXEnabled", vfxToggle.isOn ? 1 : 0);           // <<< THÊM VÀO
        PlayerPrefs.Save();

        // Cập nhật trạng thái "đã lưu" để logic IsDirty hoạt động đúng
        savedSettings.resolutionIndex = resolutionDropdown.value;
        savedSettings.isFullscreen = fullscreenToggle.isOn;
        savedSettings.isLightingOn = lightingToggle.isOn; // <<< THÊM VÀO
        savedSettings.isVFXOn = vfxToggle.isOn;           // <<< THÊM VÀO

        Debug.Log("Graphics Settings Saved & Applied!");
    }

    // Hàm trung tâm để áp dụng tất cả các cài đặt đồ họa
    private void ApplyAllSettings()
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

    // Kiểm tra xem có cài đặt nào bị thay đổi so với lần lưu cuối không
    public bool IsDirty()
    {
        if (isInitializing) return false;

        if (resolutionDropdown.value != savedSettings.resolutionIndex) return true;
        if (fullscreenToggle.isOn != savedSettings.isFullscreen) return true;
        if (lightingToggle.isOn != savedSettings.isLightingOn) return true; // <<< THÊM VÀO
        if (vfxToggle.isOn != savedSettings.isVFXOn) return true;           // <<< THÊM VÀO

        return false;
    }

    // Hàm này sẽ được gọi bởi các nút "Hủy" hoặc "Back"
    public void RevertChanges()
    {
        // Chỉ cần tải lại các cài đặt đã lưu là UI sẽ được reset
        LoadAndApplySavedSettings();
    }
}