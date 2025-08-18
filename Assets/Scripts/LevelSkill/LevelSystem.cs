using UnityEngine;

public class LevelSystem : MonoBehaviour
{
    private int currentLevel = 0;
    private float currentExp = 0f;
    private float expToNextLevel = 20f;
    private float expIncreaseRate = 0.2f;

    public delegate void LevelUpHandler(int newLevel);
    public event LevelUpHandler OnLevelUp;

    private void Start()
    {
        Debug.Log($"Khởi đầu: Level {currentLevel}, EXP: {currentExp}/{expToNextLevel}");
    }

    public void AddExperience(float exp)
    {
        currentExp += exp;
        Debug.Log($"Nhận {exp} EXP. Tổng EXP: {currentExp}/{expToNextLevel}");

        while (currentExp >= expToNextLevel)
        {
            LevelUp();
        }
    }

    private void LevelUp()
    {
        currentLevel++;
        currentExp -= expToNextLevel;
        expToNextLevel *= (1 + expIncreaseRate);
        Debug.Log($"Lên Level {currentLevel}! EXP cần cho level tiếp theo: {expToNextLevel}");
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            // Lấy component SpriteFlasher và gọi hàm Flash()
            player.GetComponent<SpriteFlasher>()?.Play();
        }
        // Tạm dừng game khi lên level
        Time.timeScale = 0f;

        OnLevelUp?.Invoke(currentLevel);
    }

    public int GetCurrentLevel() => currentLevel;
    public float GetCurrentExp() => currentExp;
    public float GetExpToNextLevel() => expToNextLevel;

    public void SetExpIncreaseRate(float newRate)
    {
        expIncreaseRate = newRate;
        Debug.Log($"Tỷ lệ tăng EXP thay đổi thành {newRate * 100}%");
    }

    // Hàm để tiếp tục game sau khi chọn skill
    public void ResumeGame()
    {
        Time.timeScale = 1f;
    }
}