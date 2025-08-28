// File: RoomManager.cs
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using System;

public class RoomManager : MonoBehaviour
{
    // ✨ THAY ĐỔI 1: Bỏ các biến spawn points cũ
    // private List<Transform> roomSpawnPoints = new List<Transform>();

    [Header("Components")]
    [Tooltip("Kéo đối tượng chứa script RandomWaveSpawner vào đây")]
    [SerializeField] private RandomWaveSpawner waveSpawner;

    [Header("Room Data")]
    [Tooltip("Dữ liệu cho căn phòng này")]
    [SerializeField] private RoomData currentRoomData;

    private List<GameObject> activeMonsters = new List<GameObject>();
    private bool isRoomActive = false;
    private int currentWaveIndex = -1;
    private RoomManager roomManager; // Thêm biến này
    private bool isWaveRunning = false;
    private bool isTransitioningWave = false;
    private bool isFinalWave = false;
    public static event Action<int> OnWaveStart;



    public static event System.Action OnRoomCompleted;

    void Start()
    {
        if (waveSpawner == null)
        {
            Debug.LogError("RoomManager chưa được gán RandomWaveSpawner!", this);
            this.enabled = false;
            return;
        }
        StartRoom(currentRoomData);
    }

    public void StartRoom(RoomData data)
    {
        currentRoomData = data;
        isRoomActive = true;
        currentWaveIndex = -1;
        activeMonsters.Clear();

        if (currentRoomData.waves == null || currentRoomData.waves.Count == 0)
        {
            CompleteRoom();
            return;
        }
        StartNextWave();
    }

    private void StartNextWave()
    {
        if (isWaveRunning || isTransitioningWave) return;

        currentWaveIndex++;
        // Bắn tín hiệu wave mới đã bắt đầu, kèm theo chỉ số wave (ví dụ: wave 1, 2, 3...)
        OnWaveStart?.Invoke(currentWaveIndex);
        if (currentWaveIndex >= currentRoomData.waves.Count)
        {
            CompleteRoom(); // <- Thêm dòng này để xử lý wave cuối đúng
            return;
        }

        isWaveRunning = true;
        isFinalWave = (currentWaveIndex == currentRoomData.waves.Count - 1); // ✅ Xác định wave cuối

        WaveData currentWave = currentRoomData.waves[currentWaveIndex];
        activeMonsters.Clear();
        waveSpawner.StartSpawningWave(currentWave);
    }

    // Hàm này được gọi bởi EnemyBase khi nó chết
    public void OnMonsterDefeated(GameObject monster)
    {
        if (!isRoomActive || !isWaveRunning) return;
        if (activeMonsters.Contains(monster))
        {
            activeMonsters.Remove(monster);
            Debug.Log($"<color=orange>Một quái vật đã bị tiêu diệt! Số quái còn lại: {activeMonsters.Count}</color>");

        }
        else
        {
            Debug.LogWarning($"⚠️ Monster {monster.name} không có trong danh sách đang hoạt động!");
        }

        // Luôn kiểm tra xem có nên bắt đầu wave mới hoặc kết thúc phòng không
        CheckRoomCompletion();
    }

    // Hàm này được gọi bởi spawner khi một con quái được sinh ra
    public void RegisterMonster(GameObject monster)
    {
        if (!activeMonsters.Contains(monster))
        {
            activeMonsters.Add(monster);
        }
    }
    public void UnregisterMonster(GameObject monster)
    {
        if (activeMonsters.Contains(monster))
        {
            activeMonsters.Remove(monster);
            Debug.Log($"⚠️ Đã hủy đăng ký quái: {monster.name}. Quái còn lại: {activeMonsters.Count}");
        }
    }


    private void CheckRoomCompletion()
    {
        if (activeMonsters.Count == 0 && isWaveRunning)
        {
            isWaveRunning = false;

            if (isFinalWave)
            {
                CompleteRoom(); // ✅ Gọi ngay nếu là wave cuối
            }
            else
            {
                isTransitioningWave = true;
                Debug.Log("<color=cyan>WAVE HIỆN TẠI HOÀN THÀNH! Chuẩn bị cho wave tiếp theo...</color>");
                StartCoroutine(WaveTransitionCoroutine());
            }
        }
    }

    private IEnumerator WaveTransitionCoroutine()
    {
        TextMeshProUGUI announcer = GameUIManager.Instance?.waveAnnouncerText;
        if (announcer != null)
        {
            // Dừng mọi animation cũ để tránh xung đột
            announcer.DOKill();
            announcer.transform.DOKill();

            // 1. THIẾT LẬP TRẠNG THÁI BAN ĐẦU
            // currentWaveIndex là wave vừa kết thúc (bắt đầu từ 0), nên wave tiếp theo sẽ là currentWaveIndex + 2
            // Lấy "công thức" của wave tiếp theo và đọc tên từ đó
            announcer.text = currentRoomData.waves[currentWaveIndex + 1].waveName;
            announcer.gameObject.SetActive(true);
            announcer.alpha = 1f; // Bắt đầu với độ mờ 100%
            announcer.transform.localScale = Vector3.one; // Bắt đầu ở kích thước gốc

            // 2. KÍCH HOẠT 2 HIỆU ỨNG CHẠY SONG SONG
            // Hiệu ứng (A): Mờ dần đi trong suốt 3 giây
            announcer.DOFade(0f, 3f).SetEase(Ease.InSine);
        }

        // Chờ đúng 3 giây cho tất cả hiệu ứng chạy xong
        yield return new WaitForSeconds(3f);

        // Dừng âm thanh kèn hiệu để tránh bị lọt vào wave sau
        // AudioManager.Instance?.Stop("WaveStartHorn");

        // Dọn dẹp: Đảm bảo text đã tắt sau khi hiệu ứng kết thúc
        if (announcer != null)
        {
            announcer.gameObject.SetActive(false);
        }

        // Bắt đầu wave tiếp theo
        isTransitioningWave = false;
        StartNextWave();
    }
    private void CompleteRoom()
    {
        if (!isRoomActive) return;
        isRoomActive = false;

        Debug.Log($"<color=yellow>PHÒNG HOÀN THÀNH!</color>");
        OnRoomCompleted?.Invoke();
    }
}