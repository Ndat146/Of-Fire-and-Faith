using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class LevelUI : MonoBehaviour
{
    public LevelSystem levelSystem;
    public Text levelText;
    public Slider expSlider;
    public Text expText;
    public Slider skillSlider; // Thanh slider cho skill

    private void Start()
    {
        levelSystem.OnLevelUp += UpdateUI;
        UpdateUI(levelSystem.GetCurrentLevel());

        // Khởi tạo skill slider (placeholder)
        skillSlider.value = 0f; // Tạm thời đặt giá trị 0
    }

    private void UpdateUI(int newLevel)
    {
        levelText.text = $"Level: {newLevel}";
        float currentExp = levelSystem.GetCurrentExp();
        float expToNextLevel = levelSystem.GetExpToNextLevel();
        expSlider.value = currentExp / expToNextLevel;
        expText.text = $"EXP: {Mathf.FloorToInt(currentExp)}/{Mathf.FloorToInt(expToNextLevel)}";

        // Cập nhật skill slider (placeholder)
        skillSlider.value = 0f; // Sẽ cập nhật khi có skill cụ thể
    }

    private void Update()
    {
        UpdateUI(levelSystem.GetCurrentLevel());
    }
}