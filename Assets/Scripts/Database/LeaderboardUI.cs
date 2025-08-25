// File: LeaderboardUI.cs (Script mới)
using UnityEngine;
using TMPro;
using System.Collections.Generic;

public class LeaderboardUI : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Kéo Panel tổng (đối tượng chứa script này) vào đây")]
    public GameObject leaderboardPanel;
    [Tooltip("Kéo đối tượng cha của các dòng xếp hạng vào đây (Layout Group)")]
    public Transform leaderboardContainer;
    [Tooltip("Kéo prefab của một dòng xếp hạng vào đây")]
    public GameObject entryPrefab;
    public TextMeshProUGUI statusText;

    public async void ShowLeaderboard()
    {
        leaderboardPanel.SetActive(true);
        statusText.text = "Đang tải...";

        // Xóa các dòng cũ
        foreach (Transform child in leaderboardContainer)
        {
            Destroy(child.gameObject);
        }

        // Tải dữ liệu và hiển thị
        List<LeaderboardEntry> entries = await FirebaseDataManager.Instance.GetLeaderboardData();

        if (entries.Count == 0)
        {
            statusText.text = "Chưa có điểm nào được ghi nhận.";
            return;
        }

        statusText.text = ""; // Xóa text "Đang tải..."
        int rank = 1;
        foreach (var entry in entries)
        {
            GameObject entryGO = Instantiate(entryPrefab, leaderboardContainer);
            entryGO.GetComponent<LeaderboardEntryUI>().Setup(rank, entry.username, entry.score, entry.date);
            rank++;
        }
    }

    public void HideLeaderboard()
    {
        leaderboardPanel.SetActive(false);
    }
}