using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(CanvasGroup))]
public class CharacterButtonUI : MonoBehaviour
{
    [Header("UI References")]
    [Tooltip("Image để hiển thị ảnh đại diện nhân vật")]
    public Image characterPortrait;
    [Tooltip("GameObject chứa icon ổ khóa")]
    public GameObject lockIcon;

    // Các component sẽ được lấy tự động
    private Button selectButton;
    private CanvasGroup canvasGroup;
    
    // Dữ liệu được truyền vào từ CharacterSelectionUI
    private CharacterInfo assignedCharacter;
    private GameObject characterHubPanel;

    private void Awake()
    {
        // Tự động lấy các component trên chính GameObject này
        selectButton = GetComponent<Button>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    /// <summary>
    /// Thiết lập trạng thái và hành động cho nút.
    /// </summary>
    /// <param name="characterInfo">Dữ liệu của nhân vật mà nút này đại diện</param>
    /// <param name="hubPanel">Panel sẽ được mở khi nút này được bấm</param>
    public void Setup(CharacterInfo characterInfo, GameObject hubPanel)
    {
        this.assignedCharacter = characterInfo;
        this.characterHubPanel = hubPanel;

        // 1. Cập nhật thông tin cơ bản
        if (characterPortrait != null)
            characterPortrait.sprite = characterInfo.CharacterPortrait;
        
        // 2. Kiểm tra dữ liệu người chơi
        var playerData = FirebaseDataManager.Instance.LocalPlayerData;
        if (playerData == null || playerData.characters == null)
        {
            Debug.LogError("Không thể kiểm tra nhân vật đã mở khóa vì PlayerData là null.");
            SetLockedState(); // Mặc định khóa lại nếu có lỗi
            return;
        }

        // 3. Kiểm tra xem nhân vật này đã được mở khóa chưa
        bool isUnlocked = playerData.characters.ContainsKey(characterInfo.CharacterID);
        
        // 4. Cập nhật giao diện dựa trên trạng thái
        if (isUnlocked)
        {
            SetUnlockedState();
        }
        else
        {
            SetLockedState();
        }
    }

    private void SetLockedState()
    {
        if (lockIcon != null) lockIcon.SetActive(true);
        if (selectButton != null) selectButton.interactable = false;
        if (canvasGroup != null) canvasGroup.alpha = 0.5f;
    }

    private void SetUnlockedState()
    {
        if (lockIcon != null) lockIcon.SetActive(false);
        if (selectButton != null) selectButton.interactable = true;
        if (canvasGroup != null) canvasGroup.alpha = 1f;

        // Gán hành động cho nút khi nó ở trạng thái mở khóa
        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(OnButtonClick);
    }

    /// <summary>
    /// Hành động được thực thi khi người chơi bấm vào nút này.
    /// </summary>
    private void OnButtonClick()
    {
        // Chọn nhân vật này làm nhân vật active
        CharacterManager.Instance.SelectCharacter(assignedCharacter.CharacterID);

        // Mở Hub nhân vật
        if (characterHubPanel != null)
            characterHubPanel.SetActive(true);

        // Tắt panel chọn nhân vật đi
        // FindObjectOfType tìm kiếm trong scene, cần cẩn thận nếu có nhiều instance
        var selectionUI = FindObjectOfType<CharacterSelectionUI>();
        if(selectionUI != null)
            selectionUI.gameObject.SetActive(false);
    }
}