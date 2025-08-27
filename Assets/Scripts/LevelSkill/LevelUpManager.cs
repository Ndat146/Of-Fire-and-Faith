using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // Dùng cho Button và Text
using System.Linq; // Để dùng Shuffle

public class LevelUpManager : MonoBehaviour
{
    // Danh sách 5 skill cố định (có thể mở rộng thành class Skill với icon, effect, v.v.)
    private List<string> allSkills = new List<string>
    {
        "Fireball (Tăng sát thương lửa)",
        "Heal (Hồi máu)",
        "Speed Boost (Tăng tốc độ)",
        "Shield (Giáp tạm thời)",
        "Double Jump (Nhảy đôi)"
    };

    // Reference đến UI
    public GameObject skillPanel; // Kéo thả SkillPanel từ Hierarchy
    public Button[] skillButtons; // Mảng 3 Button, kéo thả SkillButton1,2,3 từ Hierarchy

    // Biến EXP và Level (giả sử bạn đã có)
    public int currentEXP = 0;
    public int expToLevelUp = 100; // EXP cần để lên level
    public int currentLevel = 1;

    // Lưu skill đã chọn để xử lý sự kiện
    private List<string> selectedSkills;

    void Start()
    {
        // Đảm bảo panel ẩn lúc đầu
        skillPanel.SetActive(false);
    }

    // Hàm gọi khi giết Enemy
    public void AddEXP(int expAmount)
    {
        currentEXP += expAmount;
        if (currentEXP >= expToLevelUp)
        {
            LevelUp();
            currentEXP = 0; // Reset EXP
            expToLevelUp += 50; // Tăng EXP yêu cầu cho level sau
        }
    }

    // Hàm level up: Chọn 3 skill và hiển thị panel
    private void LevelUp()
    {
        currentLevel++;
        Debug.Log("Level up to " + currentLevel);

        // Chọn ngẫu nhiên 3 skill
        selectedSkills = GetRandomSkills(3);

        // Hiển thị trên các Button
        skillPanel.SetActive(true); // Mở panel
        for (int i = 0; i < skillButtons.Length; i++)
        {
            int index = i; // Lưu index để dùng trong lambda
            skillButtons[i].GetComponentInChildren<Text>().text = selectedSkills[i]; // Cập nhật text trên Button
            // Xóa listener cũ (tránh lặp)
            skillButtons[i].onClick.RemoveAllListeners();
            // Thêm sự kiện khi nhấn Button
            skillButtons[i].onClick.AddListener(() => SelectSkill(index));
        }

        // Tùy chọn: Dừng game nếu muốn (Time.timeScale = 0;)
    }

    // Hàm chọn ngẫu nhiên n skill
    private List<string> GetRandomSkills(int count)
    {
        List<string> shuffled = allSkills.OrderBy(x => Random.value).ToList();
        return shuffled.GetRange(0, count);
    }

    // Hàm xử lý khi chọn skill
    private void SelectSkill(int skillIndex)
    {
        string chosenSkill = selectedSkills[skillIndex];
        Debug.Log("Chọn skill: " + chosenSkill);

        // Xử lý effect của skill (tùy chỉnh theo game của bạn)
        switch (chosenSkill)
        {
            case "Fireball (Tăng sát thương lửa)":
                // Ví dụ: Tăng damage
                Debug.Log("Tăng sát thương lửa!");
                break;
            case "Heal (Hồi máu)":
                // Ví dụ: Hồi máu cho player
                Debug.Log("Hồi 50 HP!");
                break;
            case "Speed Boost (Tăng tốc độ)":
                // Ví dụ: Tăng tốc độ di chuyển
                Debug.Log("Tăng tốc độ!");
                break;
            case "Shield (Giáp tạm thời)":
                // Ví dụ: Thêm giáp
                Debug.Log("Thêm giáp!");
                break;
            case "Double Jump (Nhảy đôi)":
                // Ví dụ: Cho phép nhảy đôi
                Debug.Log("Kích hoạt nhảy đôi!");
                break;
        }

        // Đóng panel sau khi chọn
        CloseSkillPanel();
    }

    // Hàm đóng panel (gắn vào Button Close hoặc gọi sau khi chọn skill)
    public void CloseSkillPanel()
    {
        skillPanel.SetActive(false);
        // Time.timeScale = 1; nếu bạn dừng time
    }
}