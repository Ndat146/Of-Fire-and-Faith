using UnityEngine;
using System.Collections.Generic;

// Lớp nhỏ này giúp bạn dễ dàng liên kết ID kỹ năng với Nút bấm trong Inspector
[System.Serializable]
public class SkillButtonLink
{
    [Tooltip("Điền Node ID của kỹ năng MỞ KHÓA (UnlockSkill) vào đây. Ví dụ: 'heal_unlock'")]
    public string requiredUnlockNodeId; 
    [Tooltip("Kéo GameObject của nút bấm kỹ năng tương ứng vào đây")]
    public GameObject skillButton;
}

public class GameplaySkillUIController : MonoBehaviour
{
    [Tooltip("Danh sách các nút kỹ năng cần được quản lý")]
    public List<SkillButtonLink> skillButtonsToManage;

    // Dùng OnEnable để nó luôn cập nhật mỗi khi màn chơi bắt đầu hoặc được tải lại
    void OnEnable()
    {
        // Chờ cho đến khi dữ liệu người chơi sẵn sàng
        if (FirebaseDataManager.Instance != null && FirebaseDataManager.IsDataLoaded)
        {
            UpdateSkillButtonsVisibility();
        }
        else
        {
            // Nếu dữ liệu chưa sẵn sàng, đăng ký lắng nghe sự kiện
            FirebaseDataManager.OnDataLoaded += UpdateSkillButtonsVisibility;
        }
    }

    private void OnDisable()
    {
        // Luôn hủy đăng ký để tránh lỗi
        FirebaseDataManager.OnDataLoaded -= UpdateSkillButtonsVisibility;
    }

    /// <summary>
    /// Hàm chính để kiểm tra và cập nhật trạng thái hiển thị của các nút kỹ năng.
    /// </summary>
    private void UpdateSkillButtonsVisibility()
    {
        if (CharacterManager.Instance == null || CharacterManager.Instance.SelectedCharacter == null) return;
        
        // Lấy dữ liệu của nhân vật đang chơi
        string charId = CharacterManager.Instance.SelectedCharacter.CharacterID;
        CharacterData characterData = FirebaseDataManager.Instance.LocalPlayerData.characters[charId];

        Debug.Log($"<color=yellow>Cập nhật hiển thị nút kỹ năng cho: {charId}</color>");

        // Duyệt qua từng nút đã được setup trong Inspector
        foreach (var link in skillButtonsToManage)
        {
            // KIỂM TRA "BẰNG CHỨNG" MỞ KHÓA
            // Hàm ContainsKey sẽ kiểm tra xem ID kỹ năng có tồn tại trong danh sách đã học không
            bool isUnlocked = characterData.unlockedSkills.ContainsKey(link.requiredUnlockNodeId);
            
            // Bật hoặc tắt GameObject của nút bấm dựa trên kết quả kiểm tra
            link.skillButton.SetActive(isUnlocked);

            Debug.Log($"-- Kỹ năng '{link.requiredUnlockNodeId}': Trạng thái = {(isUnlocked ? "Mở khóa" : "Khóa")}. Nút bấm được {(isUnlocked ? "BẬT" : "TẮT")}.");
        }
    }
}