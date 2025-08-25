// File: LeaderboardEntry.cs (Script mới)
using System;
using Newtonsoft.Json;

[System.Serializable]
public class LeaderboardEntry
{
    public string username;
    public int score;
    public string date; // Định dạng ngày/giờ ISO 8601
}