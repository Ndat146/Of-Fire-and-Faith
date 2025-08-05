using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioSettings : MonoBehaviour
{
    // Struct để lưu trữ một bản sao của các cài đặt
    private struct SettingsSnapshot
    {
        public float masterVolume;
        public float musicVolume;
        public float sfxVolume;
        public float voiceVolume;
    }

    [Header("UI Elements")]
    public AudioMixer mainMixer;
    public Slider masterSlider;
    public Slider musicSlider;
    public Slider sfxSlider;
    public Slider voiceSlider;

    private SettingsSnapshot savedSettings;
    private bool isInitializing = false;

    private void OnEnable()
    {
        LoadCurrentSettings();
    }

    // Các hàm này chỉ thay đổi giá trị trong AudioMixer, không cần theo dõi isDirty ở đây
    public void SetMasterVolume(float volume) => mainMixer.SetFloat("MasterVolume", ConvertToDecibel(volume));
    public void SetMusicVolume(float volume) => mainMixer.SetFloat("MusicVolume", ConvertToDecibel(volume));
    public void SetSFXVolume(float volume) => mainMixer.SetFloat("SFXVolume", ConvertToDecibel(volume));
    public void SetVoiceVolume(float volume) => mainMixer.SetFloat("VoiceVolume", ConvertToDecibel(volume));

    private float ConvertToDecibel(float volume)
    {
        // Đảm bảo volume không bao giờ là 0 để tránh lỗi Log10
        return Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20;
    }

    public void SaveSettings()
    {
        // Lưu giá trị hiện tại của các slider vào PlayerPrefs
        PlayerPrefs.SetFloat("MasterVolume", masterSlider.value);
        PlayerPrefs.SetFloat("MusicVolume", musicSlider.value);
        PlayerPrefs.SetFloat("SFXVolume", sfxSlider.value);
        PlayerPrefs.SetFloat("VoiceVolume", voiceSlider.value);
        PlayerPrefs.Save();

        // Chụp lại trạng thái vừa lưu
        TakeSnapshot();

        Debug.Log("Audio Settings Saved!");
    }

    public void LoadCurrentSettings()
    {
        isInitializing = true;

        // Tải giá trị từ PlayerPrefs hoặc dùng giá trị mặc định
        float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.75f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
        float voiceVolume = PlayerPrefs.GetFloat("VoiceVolume", 1f);

        // Cập nhật UI mà không kích hoạt sự kiện
        masterSlider.SetValueWithoutNotify(masterVolume);
        musicSlider.SetValueWithoutNotify(musicVolume);
        sfxSlider.SetValueWithoutNotify(sfxVolume);
        voiceSlider.SetValueWithoutNotify(voiceVolume);

        // Cập nhật AudioMixer
        SetMasterVolume(masterVolume);
        SetMusicVolume(musicVolume);
        SetSFXVolume(sfxVolume);
        SetVoiceVolume(voiceVolume);

        // Chụp lại trạng thái đã lưu
        TakeSnapshot();

        isInitializing = false;
    }

    /// <summary>
    /// Kiểm tra xem các cài đặt hiện tại trên UI có khác với lần lưu cuối không.
    /// </summary>
    public bool IsDirty()
    {
        if (isInitializing) return false;
        // So sánh giá trị float với một sai số nhỏ để tránh lỗi làm tròn
        if (!Mathf.Approximately(masterSlider.value, savedSettings.masterVolume)) return true;
        if (!Mathf.Approximately(musicSlider.value, savedSettings.musicVolume)) return true;
        if (!Mathf.Approximately(sfxSlider.value, savedSettings.sfxVolume)) return true;
        if (!Mathf.Approximately(voiceSlider.value, savedSettings.voiceVolume)) return true;
        return false;
    }

    /// <summary>
    /// Hủy bỏ các thay đổi bằng cách tải lại cài đặt đã lưu.
    /// </summary>
    public void RevertChanges()
    {
        LoadCurrentSettings();
    }

    // Hàm helper để chụp lại trạng thái hiện tại của các slider
    private void TakeSnapshot()
    {
        savedSettings.masterVolume = masterSlider.value;
        savedSettings.musicVolume = musicSlider.value;
        savedSettings.sfxVolume = sfxSlider.value;
        savedSettings.voiceVolume = voiceSlider.value;
    }
}
