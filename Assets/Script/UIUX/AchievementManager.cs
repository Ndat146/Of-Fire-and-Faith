// AchievementManager.cs
using UnityEngine;
using System.Collections.Generic;

public class AchievementManager : MonoBehaviour
{
    // Singleton pattern để dễ dàng truy cập từ bất kỳ đâu
    public static AchievementManager Singleton { get; private set; }

    // Danh sách tất cả các thành tựu có thể có trong game
    // Bạn sẽ kéo thả và thiết lập danh sách này trong Inspector
    public List<Achievement> achievements;

    void Awake()
    {
        // Thiết lập Singleton
        if (Singleton != null && Singleton != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Singleton = this;
            DontDestroyOnLoad(gameObject); // Giữ cho Manager không bị phá hủy khi chuyển scene

            // Tải trạng thái các thành tựu đã lưu
            LoadAchievements();
        }
    }

    // Hàm để mở khóa một thành tựu
    public void UnlockAchievement(string achievementId)
    {
        // Tìm thành tựu trong danh sách theo ID
        Achievement achievementToUnlock = achievements.Find(ach => ach.id == achievementId);

        if (achievementToUnlock != null && !achievementToUnlock.isUnlocked)
        {
            achievementToUnlock.isUnlocked = true;
            Debug.Log("Achievement Unlocked: " + achievementToUnlock.title);

            // Lưu lại trạng thái mới
            SaveAchievement(achievementToUnlock);

            // Mẹo: Tại đây bạn có thể gọi một hàm để hiển thị popup thông báo "Đã mở khóa thành tựu!"
            // FindObjectOfType<AchievementNotifier>()?.ShowNotification(achievementToUnlock);
        }
    }

    // Hàm lưu trạng thái của một thành tựu
    private void SaveAchievement(Achievement achievement)
    {
        // Dùng PlayerPrefs để lưu. Lưu giá trị 1 nếu đã mở khóa.
        PlayerPrefs.SetInt("ACHIEVEMENT_" + achievement.id, 1);
        PlayerPrefs.Save();
    }

    // Tải trạng thái của tất cả các thành tựu khi game bắt đầu
    private void LoadAchievements()
    {
        foreach (var achievement in achievements)
        {
            // Kiểm tra xem key lưu trữ có tồn tại và giá trị có phải là 1 không
            if (PlayerPrefs.GetInt("ACHIEVEMENT_" + achievement.id) == 1)
            {
                achievement.isUnlocked = true;
            }
            else
            {
                achievement.isUnlocked = false;
            }
        }
    }
}
