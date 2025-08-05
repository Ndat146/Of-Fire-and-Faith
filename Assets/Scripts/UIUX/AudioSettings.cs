// AudioSettings.cs
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    public AudioMixer mainMixer;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;

    void Start()
    {
        LoadSettings();
    }

    // Các hàm này được gọi bởi OnValueChanged của Slider
    public void SetMasterVolume(float volume)
    {
        mainMixer.SetFloat("MasterVolume", ConvertToDecibel(volume));
        PlayerPrefs.SetFloat("MasterVolume", volume);
    }

    public void SetMusicVolume(float volume)
    {
        mainMixer.SetFloat("MusicVolume", ConvertToDecibel(volume));
        PlayerPrefs.SetFloat("MusicVolume", volume);
    }

    public void SetSFXVolume(float volume)
    {
        mainMixer.SetFloat("SFXVolume", ConvertToDecibel(volume));
        PlayerPrefs.SetFloat("SFXVolume", volume);
    }

    private float ConvertToDecibel(float volume)
    {
        // Chuyển đổi giá trị tuyến tính (0.0001 -> 1) sang decibel (-80 -> 0)
        return Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20;
    }

    public void SaveSettings()
    {
        PlayerPrefs.Save();
        Debug.Log("Audio Settings Saved!");
    }

    public void LoadSettings()
    {
        masterSlider.value = PlayerPrefs.GetFloat("MasterVolume", 1f);
        musicSlider.value = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        sfxSlider.value = PlayerPrefs.GetFloat("SFXVolume", 0.75f);

        // Ngay sau khi tải, gọi các hàm Set để cập nhật AudioMixer
        SetMasterVolume(masterSlider.value);
        SetMusicVolume(musicSlider.value);
        SetSFXVolume(sfxSlider.value);
    }
}