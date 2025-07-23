using UnityEngine;

public class TestLevelSystem : MonoBehaviour
{
    private LevelSystem levelSystem;

    [System.Obsolete]
    private void Start()
    {
        levelSystem = FindObjectOfType<LevelSystem>();
        levelSystem.OnLevelUp += (newLevel) =>
        {
            Debug.Log($"Chúc mừng! Đã đạt Level {newLevel}!");
        };
    }

    private void Update()
    {
        // Nhấn Space để thêm 10 EXP
        if (Input.GetKeyDown(KeyCode.Space))
        {
            levelSystem.AddExperience(10f);
        }
        // Nhấn R để thay đổi tỷ lệ tăng EXP thành 15%
        if (Input.GetKeyDown(KeyCode.R))
        {
            levelSystem.SetExpIncreaseRate(0.15f);
        }
    }
}