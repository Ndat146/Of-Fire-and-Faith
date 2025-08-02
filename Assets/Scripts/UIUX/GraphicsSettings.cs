// GraphicsSettings.cs (Updated for TextMeshPro)

using UnityEngine;
using UnityEngine.UI;
using TMPro; // <<< THAY ĐỔI 1: Thêm thư viện TextMeshPro
using System.Collections.Generic;
using System.Linq;

public class GraphicsSettings : MonoBehaviour
{
    public TMP_Dropdown resolutionDropdown; // <<< THAY ĐỔI 2: Đổi kiểu dữ liệu của biến
    public Toggle fullscreenToggle;

    private Resolution[] resolutions;

    void Start()
    {
        // Lấy các độ phân giải được hỗ trợ và lọc bỏ các tần số quét khác nhau
        resolutions = Screen.resolutions.Select(res => new Resolution { width = res.width, height = res.height }).Distinct().ToArray();
        resolutionDropdown.ClearOptions();

        // Tạo danh sách các lựa chọn dưới dạng chuỗi string
        List<string> options = new List<string>();
        for (int i = 0; i < resolutions.Length; i++)
        {
            string option = resolutions[i].width + "x" + resolutions[i].height;
            options.Add(option);
        }

        // Thêm danh sách lựa chọn vào Dropdown
        resolutionDropdown.AddOptions(options);

        // Tải các cài đặt đã lưu
        LoadSettings();
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
    }

    public void SetResolution(int resolutionIndex)
    {
        if (resolutionIndex < 0 || resolutionIndex >= resolutions.Length) return;

        Resolution resolution = resolutions[resolutionIndex];
        Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
    }

    public void ApplyAndSaveSettings()
    {
        // Lưu giá trị hiện tại của các control vào PlayerPrefs
        PlayerPrefs.SetInt("ResolutionIndex", resolutionDropdown.value);
        PlayerPrefs.SetInt("IsFullscreen", fullscreenToggle.isOn ? 1 : 0);
        PlayerPrefs.Save();
        Debug.Log("Graphics Settings Saved!");
    }

    public void LoadSettings()
    {
        // Tải cài đặt từ PlayerPrefs và áp dụng
        fullscreenToggle.isOn = PlayerPrefs.GetInt("IsFullscreen", 1) == 1;
        resolutionDropdown.value = PlayerPrefs.GetInt("ResolutionIndex", resolutions.Length - 1); // Mặc định là độ phân giải cao nhất

        SetFullscreen(fullscreenToggle.isOn);
        SetResolution(resolutionDropdown.value);
        resolutionDropdown.RefreshShownValue();
    }
}