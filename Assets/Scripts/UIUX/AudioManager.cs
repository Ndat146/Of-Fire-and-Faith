using UnityEngine;
using System;
using UnityEngine.Audio; // << Cần thiết để làm việc với AudioMixer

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

    [Tooltip("Danh sách tất cả các âm thanh trong game")]
    public Sound[] sounds;
    public AudioSource uiSfxSource; 


    void Awake()
    {
        Debug.Log("AudioManager Awake() được gọi trên GameObject: " + gameObject.name); // DEBUG

        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            Debug.Log("OK. GameObject '" + gameObject.name + "' này đã trở thành AudioManager chính."); // DEBUG
        }
        else
        {
            Debug.LogWarning("CẢNH BÁO: Đã có một AudioManager tồn tại. Tự hủy GameObject '" + gameObject.name + "' này."); // DEBUG
            Destroy(gameObject);
            return;
        }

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
        Debug.Log("Đã tạo xong các AudioSource component."); // DEBUG
    }

    void Start()
    {
        Play("Background Main Menu");
    }

    public void Play(string name)
    {
        Debug.Log("Đang thử phát âm thanh: " + name); // DEBUG

        Sound s = Array.Find(sounds, sound => sound.name == name);
        if (s == null)
        {
            Debug.LogError("LỖI: Không tìm thấy âm thanh tên là '" + name + "'!");
            return;
        }
        if (s.source == null)
        {
            Debug.LogError("LỖI: Âm thanh '" + name + "' không có AudioSource. Script Awake() có thể đã thất bại.");
            return;
        }

        if (!s.source.loop)
        {
            s.source.PlayOneShot(s.clip);
        }
        else if (!s.source.isPlaying)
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
}