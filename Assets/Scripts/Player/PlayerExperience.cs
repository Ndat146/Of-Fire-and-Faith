using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerExperience : MonoBehaviour
{
    [Header("EXP Settings")]
    public int currentExp = 0;
    public int level = 1;
    public int expToNextLevel = 100;

    private Slider expBar;
    private TextMeshProUGUI levelText;

    private void Start()
    {
        // Tìm UI trong scene
        expBar = GameObject.Find("ExpBarSlider").GetComponent<Slider>();
        levelText = GameObject.Find("Level").GetComponent<TextMeshProUGUI>();

        UpdateUI();
    }

    public void AddExperience(int amount)
    {
        currentExp += amount;

        if (currentExp >= expToNextLevel)
        {
            LevelUp();
        }

        UpdateUI();
    }

    private void LevelUp()
    {
        level++;
        currentExp -= expToNextLevel;
        expToNextLevel += 50;
        Debug.Log("Player lên cấp " + level);

        UpdateUI();
    }

    private void UpdateUI()
    {
        if (expBar != null)
        {
            expBar.maxValue = expToNextLevel;
            expBar.value = currentExp;
        }

        if (levelText != null)
        {
            levelText.text = " " + level;
        }
    }
}
