// File: RunManager.cs
using UnityEngine;

public class RunManager : MonoBehaviour
{
    public static RunManager Instance { get; private set; }

    public int CurrentScore { get; private set; }
    public int CurrentGold { get; private set; }

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }
    
    // Reset khi bắt đầu một màn chơi mới
    public void StartNewRun()
    {
        CurrentScore = 0;
        CurrentGold = 0;
    }

    public void AddReward(int score, int gold)
    {
        CurrentScore += score;
        CurrentGold += gold;
        Debug.Log($"Score: {CurrentScore}, Gold: {CurrentGold}");
    }
}