// File: RoomManager.cs
using UnityEngine;
using System.Collections;
using System.Collections.Generic;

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
        currentWaveIndex++;
        
        if(currentWaveIndex >= currentRoomData.waves.Count)
        {
            // Đã hết các wave, hoàn thành phòng
            // Chúng ta sẽ kiểm tra lại ở OnMonsterDefeated
            return;
        }

        WaveData currentWave = currentRoomData.waves[currentWaveIndex];
        Debug.Log($"Bắt đầu Wave {currentWaveIndex + 1}/{currentRoomData.waves.Count} của phòng '{currentRoomData.name}'");

        // ✨ THAY ĐỔI 2: Chỉ cần một dòng để ra lệnh cho Spawner
        waveSpawner.StartSpawningWave(currentWave);
    }

    // Hàm này được gọi bởi EnemyBase khi nó chết
    public void OnMonsterDefeated(GameObject monster)
    {
        if (!isRoomActive) return;
        if (activeMonsters.Contains(monster))
        {
            activeMonsters.Remove(monster);
            Debug.Log($"<color=orange>Một quái vật đã bị tiêu diệt! Số quái còn lại: {activeMonsters.Count}</color>");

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

    private void CheckRoomCompletion()
    {
        // Nếu không còn quái vật nào trong phòng
        if (activeMonsters.Count == 0)
        {
            // Và đã spawn hết các wave
            if (currentWaveIndex >= currentRoomData.waves.Count - 1)
            {
                CompleteRoom();
            }
            else
            {
                Debug.Log("<color=cyan>WAVE HIỆN TẠI HOÀN THÀNH! Chuẩn bị cho wave tiếp theo...</color>");
                StartCoroutine(WaveTransitionCoroutine());
            }
        }
    }

    private IEnumerator WaveTransitionCoroutine()
    {
        Debug.Log("Wave hoàn thành! Chuẩn bị cho wave tiếp theo...");
        yield return new WaitForSeconds(3f);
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