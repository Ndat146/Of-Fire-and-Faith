// File: MobileControlManager.cs
using UnityEngine;
using System.Collections.Generic;

public class MobileControlManager : MonoBehaviour
{
    // Lớp nhỏ để lưu dữ liệu vị trí của một nút
    [System.Serializable]
    private class ButtonPositionData
    {
        public string id;
        public Vector2 position;
    }

    // Lớp chứa danh sách tất cả các nút để lưu thành 1 file JSON
    [System.Serializable]
    private class LayoutData
    {
        public List<ButtonPositionData> buttonPositions = new List<ButtonPositionData>();
    }

    [Header("Setup")]
    [Tooltip("Kéo tất cả các nút bấm trong gameplay vào đây")]
    [SerializeField] private DraggableUIButton[] controlButtons;
    public GameObject settingsPopupPanel;
    public CanvasGroup gameplayControlsCanvasGroup;
    [Tooltip("Kéo Panel chứa các nút Save/Reset vào đây để bật/tắt")]
    [SerializeField] private GameObject editModeUIPanel;
    public static bool IsInEditMode = false;

    private const string LAYOUT_PREFS_KEY = "MobileLayout";
    private Dictionary<string, Vector2> defaultPositions = new Dictionary<string, Vector2>();

    private void Awake()
    {
        // Lưu lại vị trí mặc định của các nút trước khi thay đổi bất cứ thứ gì
        foreach (var button in controlButtons)
        {
            if (!string.IsNullOrEmpty(button.buttonId) && !defaultPositions.ContainsKey(button.buttonId))
            {
                defaultPositions.Add(button.buttonId, button.GetComponent<RectTransform>().anchoredPosition);
            }
        }
    }

    private void Start()
    {
        if (editModeUIPanel != null) editModeUIPanel.SetActive(false);
        SetButtonsDraggable(false);
        LoadLayout();
    }

    public void ExitEditMode()
    {
        Debug.Log("Exiting Edit Mode...");
        if (editModeUIPanel != null) editModeUIPanel.SetActive(false);
        SetButtonsDraggable(false);
    }

    public void SaveLayout()
    {
        LayoutData layoutData = new LayoutData();
        foreach (var button in controlButtons)
        {
            layoutData.buttonPositions.Add(new ButtonPositionData
            {
                id = button.buttonId,
                position = button.GetComponent<RectTransform>().anchoredPosition
            });
        }

        string json = JsonUtility.ToJson(layoutData);
        PlayerPrefs.SetString(LAYOUT_PREFS_KEY, json);
        PlayerPrefs.Save();

        Debug.Log("Layout Saved!");

        // Sau khi lưu, đóng tất cả và quay lại game
        CloseAllPopupsAndResume(); // << THAY HÀM ExitEditMode() BẰNG HÀM NÀY
    }

    public void LoadLayout()
    {
        if (PlayerPrefs.HasKey(LAYOUT_PREFS_KEY))
        {
            string json = PlayerPrefs.GetString(LAYOUT_PREFS_KEY);
            LayoutData layoutData = JsonUtility.FromJson<LayoutData>(json);

            // Dùng Dictionary để tra cứu nhanh hơn
            var positionDict = new Dictionary<string, Vector2>();
            foreach (var data in layoutData.buttonPositions)
            {
                positionDict[data.id] = data.position;
            }

            // Áp dụng vị trí đã lưu
            foreach (var button in controlButtons)
            {
                if (positionDict.TryGetValue(button.buttonId, out Vector2 savedPos))
                {
                    button.GetComponent<RectTransform>().anchoredPosition = savedPos;
                }
            }
            Debug.Log("Layout Loaded!");
        }
    }

    public void ResetLayout()
    {
        foreach (var button in controlButtons)
        {
            if (defaultPositions.TryGetValue(button.buttonId, out Vector2 defaultPos))
            {
                button.GetComponent<RectTransform>().anchoredPosition = defaultPos;
            }
        }
        Debug.Log("Layout Reset to Default!");
    }

    private void SetButtonsDraggable(bool isDraggable)
    {
        foreach (var button in controlButtons)
        {
            button.isDraggable = isDraggable;
        }
    }
    public void ToggleSettingsPopup()
    {
        if (settingsPopupPanel.activeSelf)
        {
            // TẮT POPUP, QUAY LẠI GAME
            settingsPopupPanel.SetActive(false);
            Time.timeScale = 1f;
            PlayerInputManager.isInputEnabled = true;

            if (gameplayControlsCanvasGroup != null)
            {
                gameplayControlsCanvasGroup.interactable = true;
                gameplayControlsCanvasGroup.blocksRaycasts = true; // <<< QUAN TRỌNG
            }
        }
        else
        {
            // MỞ POPUP
            settingsPopupPanel.SetActive(true);
            Time.timeScale = 0f;
            PlayerInputManager.isInputEnabled = false;

            if (gameplayControlsCanvasGroup != null)
            {
                gameplayControlsCanvasGroup.interactable = false;
                gameplayControlsCanvasGroup.blocksRaycasts = false; // <<< QUAN TRỌNG
            }

            ExitEditMode();
        }
    }

    // Sửa lại hàm này
    public void EnterEditMode()
    {
        IsInEditMode = true;
        Debug.Log("Entering Edit Mode...");
        if (settingsPopupPanel != null) settingsPopupPanel.SetActive(false);
        if (editModeUIPanel != null) editModeUIPanel.SetActive(true);
        SetButtonsDraggable(true);

        // <<< THÊM VÀO: KHI VÀO CHẾ ĐỘ CHỈNH SỬA, CÁC NÚT GAMEPLAY PHẢI BẤM VÀ KÉO ĐƯỢC
        if (gameplayControlsCanvasGroup != null)
        {
            gameplayControlsCanvasGroup.interactable = true;
            gameplayControlsCanvasGroup.blocksRaycasts = true;
        }
    }

    // Sửa lại hàm này để bao quát hơn
    public void CloseAllPopupsAndResume()
    {
        IsInEditMode = false;
        if (settingsPopupPanel != null) settingsPopupPanel.SetActive(false);
        ExitEditMode(); // Hàm này đã tắt EditModePanel
        Time.timeScale = 1f;
        PlayerInputManager.isInputEnabled = true;

        // <<< THÊM VÀO: Khi quay lại game, các nút phải hoạt động bình thường
        if (gameplayControlsCanvasGroup != null)
        {
            gameplayControlsCanvasGroup.interactable = true;
            gameplayControlsCanvasGroup.blocksRaycasts = true;
        }
    }

}