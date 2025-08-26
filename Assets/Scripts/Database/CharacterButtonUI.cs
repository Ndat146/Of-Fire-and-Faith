using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button), typeof(CanvasGroup))]
public class CharacterButtonUI : MonoBehaviour
{
    [Header("UI References")]
    public Image characterPortrait;
    public GameObject lockIcon;

    [Tooltip("Kéo Component 'Button' của chính Prefab này vào đây")]
    public Button selectButton;     
    private CanvasGroup canvasGroup;
    private CharacterInfo assignedCharacter;
    private GameObject characterHubPanel;

    private void Awake()
    {
        selectButton = GetComponent<Button>();
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public void Setup(CharacterInfo characterInfo, GameObject hubPanel)
    {
        // === BẮT ĐẦU DEBUG ===
        Debug.Log($"--- [ButtonUI] Bắt đầu setup cho nút: '{characterInfo.CharacterName}' ---");
        // === KẾT THÚC DEBUG ===

        this.assignedCharacter = characterInfo;
        this.characterHubPanel = hubPanel;

        if (characterPortrait != null)
            characterPortrait.sprite = characterInfo.CharacterPortrait;
        
        var playerData = FirebaseDataManager.Instance.LocalPlayerData;
        if (playerData == null || playerData.characters == null)
        {
            Debug.LogError("[ButtonUI] LỖI: PlayerData hoặc danh sách nhân vật là NULL khi setup nút!");
            SetLockedState();
            return;
        }
        
        if (selectButton == null || canvasGroup == null /*...*/)
        {
            Debug.LogError("Lỗi Setup: Vui lòng gán đầy đủ UI References, đặc biệt là 'Select Button'!", this.gameObject);
            return;
        }

        bool isUnlocked = playerData.characters.ContainsKey(characterInfo.CharacterID);
        
        // === BẮT ĐẦU DEBUG ===
        Debug.Log($"[ButtonUI] Kiểm tra sở hữu cho ID '{characterInfo.CharacterID}': Kết quả là <color={(isUnlocked ? "green" : "red")}>{isUnlocked}</color>");
        // === KẾT THÚC DEBUG ===
        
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
        // === BẮT ĐẦU DEBUG ===
        Debug.Log($"<color=red>[ButtonUI] Nhân vật '{assignedCharacter.CharacterName}' bị KHÓA.</color>");
        // === KẾT THÚC DEBUG ===
        if (lockIcon != null) lockIcon.SetActive(true);
        if (selectButton != null) selectButton.interactable = false;
        if (canvasGroup != null) canvasGroup.alpha = 0.5f;
    }

    private void SetUnlockedState()
    {
        // === BẮT ĐẦU DEBUG ===
        Debug.Log($"<color=green>[ButtonUI] Nhân vật '{assignedCharacter.CharacterName}' đã MỞ KHÓA. Gán sự kiện OnClick...</color>");
        // === KẾT THÚC DEBUG ===
        if (lockIcon != null) lockIcon.SetActive(false);
        if (selectButton != null) selectButton.interactable = true;
        if (canvasGroup != null) canvasGroup.alpha = 1f;

        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(OnButtonClick);
    }

    private void OnButtonClick()
    {
        // === BẮT ĐẦU DEBUG ===
        Debug.Log($"<color=cyan>[OnClick] Nút của '{assignedCharacter.CharacterName}' ĐÃ ĐƯỢC BẤM!</color>");
        // === KẾT THÚC DEBUG ===

        if (assignedCharacter == null) return;
        
        CharacterManager.Instance.SelectCharacter(assignedCharacter.CharacterID);

        if (characterHubPanel != null)
        {
            characterHubPanel.SetActive(true);
            // Tắt panel chọn nhân vật đi
            var selectionUI = Object.FindFirstObjectByType<CharacterSelectionUI>();
            if(selectionUI != null)
                selectionUI.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogError("[OnClick] Lỗi: characterHubPanel là NULL. Bạn đã kéo nó vào Inspector của CharacterSelectionUI chưa?", this);
        }
    }
}