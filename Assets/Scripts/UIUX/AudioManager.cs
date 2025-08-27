using UnityEngine;
using System;
using UnityEngine.Audio; // << Cần thiết để làm việc với AudioMixer
using System.Collections;
using UnityEngine.SceneManagement;


// Lớp này dùng để định nghĩa một âm thanh, giúp quản lý dễ dàng trong Inspector
[System.Serializable]
public class Sound
{
    public string name; // Tên để gọi âm thanh, ví dụ: "PlayerJump"

    public AudioClip clip; // File âm thanh

    [Range(0f, 1f)]
    public float volume = 1f;
    [Range(.1f, 3f)]
    public float pitch = 1f;

    public bool loop = false;

    [HideInInspector]
    public AudioSource source; // AudioSource sẽ chơi âm thanh này
}

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Tooltip("Tham chiếu đến các group trong Audio Mixer của bạn")]
    public AudioMixerGroup musicMixerGroup;
    public AudioMixerGroup sfxMixerGroup;
    public AudioMixer mainMixer;
    [Tooltip("Danh sách tất cả các âm thanh trong game")]
    public Sound[] sounds;
    public AudioSource uiSfxSource;

    void Awake()
    {
        // --- Thiết lập Singleton Pattern ---
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // <<< SỬA LỖI: ÁP DỤNG CÀI ĐẶT NGAY TRONG AWAKE >>>
            // Việc này đảm bảo âm lượng được thiết lập ngay lập tức khi game bắt đầu.
            ApplySavedAudioSettings();
        }
        else
        {
            Destroy(gameObject);
            return;
        }

        // Tạo các AudioSource component cho mỗi âm thanh
        foreach (Sound s in sounds)
        {
            s.source = gameObject.AddComponent<AudioSource>();
            s.source.clip = s.clip;
            s.source.volume = s.volume;
            s.source.pitch = s.pitch;
            s.source.loop = s.loop;

            if (s.name.Contains("Background"))
            {
                s.source.outputAudioMixerGroup = musicMixerGroup;
            }
            else
            {
                s.source.outputAudioMixerGroup = sfxMixerGroup;
            }
        }
    }
    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    // Khi AudioManager bị hủy, nó sẽ hủy đăng ký để tránh lỗi
    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    // Mỗi khi một scene mới được tải xong, hàm này sẽ được tự động gọi
    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        Debug.Log("Scene Loaded: " + scene.name + ". Applying audio settings...");
        ApplySavedAudioSettings();

        // Tự động chơi nhạc nền cho Main Menu
        if (scene.name == "MainMenu") // Thay "MainMenu" bằng tên scene menu chính của bạn
        {
            Play("Background Main Menu");
        }
    }
    //// Hàm này sẽ được gọi ở đâu đó khi game bắt đầu hoặc vào Main Menu
    //// <<< THAY ĐỔI: HÀM START GIỜ SẼ GỌI COROUTINE >>>
    public void Start()
    {
        // Phát nhạc nền ngay lập tức
        Play("Background Main Menu");
    }

    // <<< THÊM COROUTINE MỚI NÀY VÀO >>>
    private IEnumerator ApplySettingsAfterInitialization()
    {
        // Đợi một frame để đảm bảo AudioMixer đã sẵn sàng
        yield return null;

        // Bây giờ mới áp dụng cài đặt
        ApplySavedAudioSettings();
    }


    // Hàm chính để phát một âm thanh bằng tên
    public void Play(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }

        // Nếu âm thanh không lặp lại, cho phép nó phát chồng lên nhau
        // bằng cách dùng PlayOneShot
        if (!s.source.loop)
        {
            s.source.PlayOneShot(s.clip);
        }
        else if (!s.source.isPlaying) // Nếu âm thanh lặp lại (nhạc nền), chỉ phát nếu chưa phát
        {
            s.source.Play();
        }
    }

    // Hàm để dừng một âm thanh
    public void Stop(string name)
    {
        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.LogWarning("Sound: " + name + " not found!");
            return;
        }
        s.source.Stop();
    }
    public void Play_UIClick()
    {
        // Tìm âm thanh "UI Click" trong danh sách
        Sound s = Array.Find(sounds, sound => sound.name == "UI Click");
        if (s != null && uiSfxSource != null)
        {
            // Gán các thuộc tính của âm thanh cho AudioSource chuyên dụng
            uiSfxSource.clip = s.clip;
            uiSfxSource.volume = s.volume;
            uiSfxSource.pitch = s.pitch;
            // Phát âm thanh
            uiSfxSource.Play();
        }
        else
        {
            if (s == null) Debug.LogWarning("Sound 'UI Click' not found in AudioManager library.");
            if (uiSfxSource == null) Debug.LogWarning("uiSfxSource has not been assigned in the AudioManager Inspector.");
        }
    }
    private void ApplySavedAudioSettings()
    {
        // Tải giá trị đã lưu hoặc dùng giá trị mặc định
        float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 0.5f);
        float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.5f);
        float sfxVolume = PlayerPrefs.GetFloat("SFXVolume", 0.75f);
        float voiceVolume = PlayerPrefs.GetFloat("VoiceVolume", 1f);

        // Áp dụng các giá trị này vào AudioMixer
        if (mainMixer != null)
        {
            mainMixer.SetFloat("MasterVolume", ConvertToDecibel(masterVolume));
            mainMixer.SetFloat("MusicVolume", ConvertToDecibel(musicVolume));
            mainMixer.SetFloat("SFXVolume", ConvertToDecibel(sfxVolume));
            mainMixer.SetFloat("VoiceVolume", ConvertToDecibel(voiceVolume));
        }
    }

    // Hàm helper để chuyển đổi giá trị, copy từ AudioSettings.cs
    private float ConvertToDecibel(float volume)
    {
        return Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20;
    }
}