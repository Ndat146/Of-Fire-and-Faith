using UnityEngine;
using System;
using System.Reflection;

public class BossMusicTrigger : MonoBehaviour
{
    private Component roomManager;
    private FieldInfo currentWaveIndexField;
    private FieldInfo currentRoomDataField;
    private PropertyInfo instanceProp;
    private MethodInfo playMethod;
    private MethodInfo stopMethod;

    private bool hasPlayedBossMusic = false;

    void Start()
    {
        // Tìm RoomManager (không cần type cụ thể)
        roomManager = (Component)FindFirstObjectByType(Type.GetType("RoomManager"));
        if (roomManager == null)
        {
            Debug.LogWarning("Không tìm thấy RoomManager!");
            enabled = false;
            return;
        }

        // Lấy field bằng Reflection
        Type roomManagerType = roomManager.GetType();
        currentWaveIndexField = roomManagerType.GetField("currentWaveIndex", BindingFlags.NonPublic | BindingFlags.Instance);
        currentRoomDataField = roomManagerType.GetField("currentRoomData", BindingFlags.NonPublic | BindingFlags.Instance);

        // Setup truy cập AudioManager
        Type audioManagerType = Type.GetType("AudioManager");
        if (audioManagerType != null)
        {
            instanceProp = audioManagerType.GetProperty("Instance", BindingFlags.Public | BindingFlags.Static);
            playMethod = audioManagerType.GetMethod("Play");
            stopMethod = audioManagerType.GetMethod("Stop");
        }
    }

    void Update()
    {
        if (hasPlayedBossMusic || roomManager == null || currentWaveIndexField == null || currentRoomDataField == null)
            return;

        int currentWaveIndex = (int)currentWaveIndexField.GetValue(roomManager);
        object roomData = currentRoomDataField.GetValue(roomManager);
        if (roomData == null) return;

        // Lấy wave trigger từ RoomData
        var waveTriggerField = roomData.GetType().GetField("waveIndexToTriggerBossMusic");
        if (waveTriggerField == null) return;

        int waveTriggerIndex = (int)waveTriggerField.GetValue(roomData);

        if (currentWaveIndex == waveTriggerIndex)
        {
            Debug.Log("<color=red>🎵 Trigger nhạc Boss ở wave chỉ định</color>");

            object audioManagerInstance = instanceProp?.GetValue(null);
            stopMethod?.Invoke(audioManagerInstance, new object[] { "Background Main Menu" });
            playMethod?.Invoke(audioManagerInstance, new object[] { "Background Boss" });

            hasPlayedBossMusic = true;
        }
    }

    public void StopBossMusic()
    {
        object audioManagerInstance = instanceProp?.GetValue(null);
        stopMethod?.Invoke(audioManagerInstance, new object[] { "Background Boss" });

        Debug.Log("<color=orange>🎵 Boss music đã được tắt</color>");
    }

}
