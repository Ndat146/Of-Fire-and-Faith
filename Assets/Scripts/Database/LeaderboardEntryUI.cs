// File: LeaderboardEntryUI.cs (Script mới)
using UnityEngine;
using TMPro;

public class LeaderboardEntryUI : MonoBehaviour
{
    public TextMeshProUGUI rankText;
    public TextMeshProUGUI nameText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI dateText;

    public void Setup(int rank, string name, int score, string dateString)
    {
        rankText.text = rank.ToString();
        nameText.text = name;
        scoreText.text = score.ToString();
        dateText.text = dateString.Substring(0, 10); // Lấy phần ngày
    }
}