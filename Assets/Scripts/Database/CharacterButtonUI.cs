// File: CharacterButtonUI.cs
using UnityEngine;
using UnityEngine.UI;
using TMPro; // Nếu bạn có hiển thị tên nhân vật

public class CharacterButtonUI : MonoBehaviour
{
    [Header("UI References")]
    public Image characterPortrait;
    public GameObject lockIcon;
    public Button selectButton;
    public CanvasGroup canvasGroup; // <<< Thêm dòng này và kéo Canvas Group vào Inspector

    private CharacterInfo assignedCharacter;

    
    // Hàm này sẽ được gọi bởi CharacterSelectionUI
    public void Setup(CharacterInfo characterInfo)
    {
        if (characterPortrait == null || lockIcon == null || selectButton == null || canvasGroup == null)
        {
            Debug.LogError($"Lỗi Setup trên Prefab '{this.gameObject.name}': Vui lòng gán đầy đủ các UI References trong Inspector!", this.gameObject);
            return; // Dừng hàm lại để không bị crash
        }
        this.assignedCharacter = characterInfo;
        
        // Cập nhật thông tin cơ bản
        characterPortrait.sprite = characterInfo.CharacterPortrait;
        // characterNameText.text = characterInfo.CharacterName;

        // Lấy dữ liệu người chơi hiện tại
        var playerData = FirebaseDataManager.Instance.LocalPlayerData;

        // Kiểm tra xem nhân vật này đã được mở khóa chưa
        bool isUnlocked = playerData.characters.ContainsKey(characterInfo.CharacterID);
        
        // Cập nhật giao diện dựa trên trạng thái khóa/mở
        if (isUnlocked)
        {
            lockIcon.SetActive(false);
            selectButton.interactable = true;
            GetComponent<CanvasGroup>().alpha = 1f; // Hiển thị rõ

            // Gán sự kiện OnClick để bắt đầu game
            selectButton.onClick.RemoveAllListeners(); // Xóa listener cũ
            selectButton.onClick.AddListener(() => {
                // Gọi thẳng đến CharacterManager để chọn và bắt đầu game
                // (Logic này sẽ được chuyển từ CharacterSelectionUI sang đây)
                FindObjectOfType<CharacterSelectionUI>().ConfirmCharacterAndStartGame(assignedCharacter.CharacterID);
            });
        }
        else
        {
            lockIcon.SetActive(true);
            selectButton.interactable = false;
            GetComponent<CanvasGroup>().alpha = 0.5f; // Làm mờ đi
        }
    }
    
}