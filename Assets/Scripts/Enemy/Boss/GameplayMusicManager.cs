using UnityEngine;
using System.Linq;

public class GameplayMusicManager : MonoBehaviour
{
    [Tooltip("Kéo RoomData của màn chơi vào đây")]
    [SerializeField] private RoomData currentRoomData;
    private string currentMusic = ""; // Lưu tên bản nhạc đang phát

    void OnEnable()
    {
        // Giả sử RoomManager có các sự kiện này
        RoomManager.OnWaveStart += HandleWaveStart;
    }

    void OnDisable()
    {
        RoomManager.OnWaveStart -= HandleWaveStart;
    }

    void Start()
    {
        // Khi bắt đầu, phát nhạc nền mặc định
        PlayNewMusic(currentRoomData.defaultGameplayMusic);
    }

    private void HandleWaveStart(int waveIndex)
    {
        if (currentRoomData == null) return;

        // Tìm xem có quy tắc nào cho wave hiện tại không
        MusicTriggerRule rule = currentRoomData.musicTriggers.FirstOrDefault(r => r.waveToTrigger == waveIndex);

        if (rule != null)
        {
            // Nếu có, phát nhạc theo quy tắc
            PlayNewMusic(rule.musicNameToPlay);
        }
        else
        {
            // Nếu không, quay về nhạc mặc định (phòng trường hợp đang từ wave boss quay về wave thường)
            PlayNewMusic(currentRoomData.defaultGameplayMusic);
        }
    }

    // Hàm helper để chuyển nhạc, đảm bảo không bị chồng chéo
    private void PlayNewMusic(string newMusicName)
    {
        // Chỉ thay đổi nếu bản nhạc mới khác bản nhạc cũ
        if (string.IsNullOrEmpty(newMusicName) || newMusicName == currentMusic)
        {
            return;
        }

        // Tắt nhạc cũ nếu đang có
        if (!string.IsNullOrEmpty(currentMusic))
        {
            AudioManager.Instance.Stop(currentMusic);
        }

        // Phát nhạc mới và cập nhật lại
        AudioManager.Instance.Play(newMusicName);
        currentMusic = newMusicName;
        Debug.Log($"<color=cyan>🎵 Now Playing: {currentMusic}</color>");
    }
}