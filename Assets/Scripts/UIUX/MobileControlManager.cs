// File: MobileControlManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;
using DG.Tweening; // <<< THÊM THƯ VIỆN DOTWEEN
using System;
using UnityEngine.UIElements;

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
    

    [Header("Sub-Panels")]
    public GameObject panelAudio;
    public GameObject panelGraphics;
    public GameObject panelCustom;
    public GameObject settingsPanel;
    public GameObject GiveUppanel;
    public NotificationController notificationController;

    public string mainMenuSceneName = "MainMenu";
    public string loadingSceneName = "LoadScene";

    public GameObject panelConfirmation; // <<< THÊM VÀO

    [Header("Settings Scripts")]
    public GraphicsSettings graphicsSettings; // <<< THÊM VÀO
    public AudioSettings audioSettings;
    private RunManager runManager;// <<< THÊM VÀO


    [Header("Animation Settings")]
    public float transitionDuration = 0.35f; // <<< THÊM VÀO
    public Ease transitionEase = Ease.OutExpo;
    private GameObject activeSettingsPanel;
    private Action onConfirmAction;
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
    public void OpenPausePanel()
    {
        settingsPopupPanel.SetActive(true);
        editModeUIPanel.SetActive(false);
        SetGameplayControlsInteractable(false);
        Time.timeScale = 0f;
        PlayerInputManager.isInputEnabled = false;
    }
    public void ResumeGame()
    {
        settingsPopupPanel.SetActive(false);
        Time.timeScale = 1f;
        PlayerInputManager.isInputEnabled = true; 

       
        // <<< SỬA LỖI NẰM Ở ĐÂY: KÍCH HOẠT LẠI CÁC NÚT GAMEPLAY >>>
        SetGameplayControlsInteractable(true);
    }
    private void SetGameplayControlsInteractable(bool interactable)
    {
        if (gameplayControlsCanvasGroup != null)
        {
            gameplayControlsCanvasGroup.interactable = interactable;
            gameplayControlsCanvasGroup.blocksRaycasts = interactable;
        }
    }
    private void Start()
    {
        runManager = FindObjectOfType<RunManager>();
        if (editModeUIPanel != null) editModeUIPanel.SetActive(false);
        SetButtonsDraggable(false);
        LoadLayout();
    }
    public void OnGiveUpClicked()
    {
        AnimatePanel(settingsPopupPanel, false);
        AnimatePanel(GiveUppanel, true);
    }
    public void ConfirmGiveUp()
    {
        // Ẩn panel xác nhận đi
        AnimatePanel(GiveUppanel, false);

        // Gọi RunManager để kết thúc màn chơi (với trạng thái thua)
        if (runManager != null)
        {
            runManager.EndRun(false);
        }
        else
        {
            Debug.LogError("Không tìm thấy RunManager để kết thúc màn chơi!");
        }
    }

    // <<< TẠO HÀM MỚI: Xử lý khi người chơi bấm "No" >>>
    public void CancelGiveUp()
    {
        // Ẩn panel xác nhận đi
        AnimatePanel(GiveUppanel, false);
        // Hiện lại Pause Menu
        AnimatePanel(settingsPopupPanel, true);
    }

    public void ExitEditMode()
    {
        Debug.Log("Exiting Edit Mode...");
        if (editModeUIPanel != null) editModeUIPanel.SetActive(false);
        SetButtonsDraggable(false);
    }
    public void OpenSettingsPanel()
    {
        // Sử dụng AnimatePanel để đảm bảo cả việc ẩn và xử lý alpha
        AnimatePanel(settingsPopupPanel, false);

        // Sử dụng AnimatePanel để kích hoạt và chạy hiệu ứng fade-in (sẽ đặt lại alpha về 1)
        AnimatePanel(settingsPanel, true);
    }
    public void ShowGraphicsSettings()
    {
        // Lệnh này ra lệnh ẩn panel cha (SettingsPopupPanel)
        AnimatePanel(settingsPopupPanel, false);

        // Lệnh này hiển thị panel con (PanelGraphics)
        AnimatePanel(panelGraphics, true);
        activeSettingsPanel = panelGraphics;
    }
    public void SaveLayoutAndReturn()
    {
        // 1. Thực hiện logic lưu vị trí các nút
        string json = JsonUtility.ToJson(CreateLayoutData());
        PlayerPrefs.SetString("MobileLayout", json);
        PlayerPrefs.Save();
        Debug.Log("Layout Saved!");
        settingsPanel.SetActive(true);
        // 2. Sau khi lưu, gọi hàm để quay lại panel setting
        ExitEditModeAndReturnToSettings();
    }
    private LayoutData CreateLayoutData()
    {
        LayoutData layoutData = new LayoutData();
        foreach (var button in controlButtons)
        {
            if (button != null && !string.IsNullOrEmpty(button.buttonId))
            {
                layoutData.buttonPositions.Add(new ButtonPositionData
                {
                    id = button.buttonId,
                    position = button.GetComponent<RectTransform>().anchoredPosition
                });
            }
        }
        return layoutData;
    }
    private void AnimatePanel(GameObject panel, bool show)
    {
        if (panel == null) return;
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null) { panel.SetActive(show); return; }

        cg.DOKill();
        panel.transform.DOKill();

        if (show)
        {
            panel.SetActive(true);
            cg.alpha = 0;
            panel.transform.localScale = Vector3.one * 0.95f;

            // Thêm .SetUpdate(true) vào cuối
            cg.DOFade(1, transitionDuration).SetEase(Ease.Linear).SetUpdate(true);
            panel.transform.DOScale(1, transitionDuration).SetEase(transitionEase).SetUpdate(true);
        }
        else
        {
            // Thêm .SetUpdate(true) vào cuối
            cg.DOFade(0, transitionDuration).SetEase(Ease.Linear).SetUpdate(true)
              .OnComplete(() => panel.SetActive(false));
        }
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
        bool isOpening = !settingsPopupPanel.activeSelf;
        AnimatePanel(settingsPopupPanel, isOpening);

        if (isOpening)
        {
            // Khi mở panel, luôn đảm bảo các panel con bị tắt
            if (panelAudio != null) panelAudio.SetActive(false);
            if (panelGraphics != null) panelGraphics.SetActive(false);
        }

        Time.timeScale = isOpening ? 0f : 1f;
        PlayerInputManager.isInputEnabled = !isOpening;
    }
    public void ShowAudioSettings()
    {
        // Lệnh này ra lệnh ẩn panel cha (SettingsPopupPanel)
        AnimatePanel(settingsPopupPanel, false);

        // Lệnh này hiển thị panel con (AudioPanel)
        AnimatePanel(panelAudio, true);
        activeSettingsPanel = panelAudio;
    }
    public void PlayClickSound()

    {

        AudioManager.Instance.Play_UIClick();

    }

    public void BackToMainSettingsPanel()
    {
        bool needsConfirmation = false;
        if (activeSettingsPanel == panelGraphics && graphicsSettings != null && graphicsSettings.IsDirty())
        {
            onConfirmAction = () => { graphicsSettings.SaveSettings(); GoBackToSettings(); };
            needsConfirmation = true;
        }
        else if (activeSettingsPanel == panelAudio && audioSettings != null && audioSettings.IsDirty())
        {
            onConfirmAction = () => { audioSettings.SaveSettings(); GoBackToSettings(); };
            needsConfirmation = true;
        }

        if (needsConfirmation)
        {
            AnimatePanel(panelConfirmation, true);
        }
        else
        {
            GoBackToSettings();
        }

    }
    public void BackToPausePanel()
    {
        settingsPopupPanel.SetActive(true);
    }
    public void BackToDetailSettingsPanel()
    {
        // Có thể thêm logic kiểm tra "IsDirty" ở đây nếu muốn
        if (activeSettingsPanel != null)
        {
            activeSettingsPanel.SetActive(false);
        }
        settingsPanel.SetActive(true);
    }
    private void GoBackToSettings()
    {
        AnimatePanel(activeSettingsPanel, false);
        AnimatePanel(settingsPanel, true); // <<< THAY ĐỔI Ở ĐÂY
        AnimatePanel(panelConfirmation, false);
    }
    // <<< THÊM HÀM MỚI NÀY ĐỂ XỬ LÝ NÚT "VỀ MENU CHÍNH" >>>
    public void BackToMainMenu()
    {
        Time.timeScale = 1f;
        PlayerInputManager.isInputEnabled = true;
        PlayerPrefs.SetString("SceneToLoad", mainMenuSceneName);
        PlayerPrefs.SetInt("LoadSceneWaitForInput", 0);
        PlayerPrefs.Save();
        SceneManager.LoadScene(loadingSceneName);
    }
    public void OnConfirmClicked()
    {
        onConfirmAction?.Invoke();
    }

    public void OnCancelClicked()
    {
        if (activeSettingsPanel == panelGraphics && graphicsSettings != null)
        {
            graphicsSettings.RevertChanges();
        }
        else if (activeSettingsPanel == panelAudio && audioSettings != null)
        {
            audioSettings.RevertChanges();
        }
        GoBackToSettings();
    }
    public void ReturnToSettingsPanel()
    {
        // Tái sử dụng hàm ExitEditMode() để ẩn panel edit và tắt chức năng kéo thả
        ExitEditMode();

        // Bật lại panel setting
        if (settingsPopupPanel != null)
        {
            settingsPopupPanel.SetActive(true);
        }
    }
    // Sửa lại hàm này
    public void EnterEditMode()
    {
        IsInEditMode = true;
        Debug.Log("Entering Edit Mode...");

        // 1. Ẩn PanelSettings đi
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
        else
        {
            Debug.LogWarning("panelSettings chưa được gán trong Inspector!");
        }
        if (settingsPopupPanel != null)
        {
            settingsPopupPanel.SetActive(false);
        }
        // 2. Hiện EditmodePanel lên
        if (editModeUIPanel != null)
        {
            editModeUIPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning("editModeUIPanel chưa được gán trong Inspector!");
        }

        // --- Giữ lại các logic hữu ích khác ---
        SetButtonsDraggable(true);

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
    public void BackToSettingsPopup()
    {
        // Ẩn panel Settings hiện tại (panel có 3 nút Graphics, Custom, Audio)
        AnimatePanel(settingsPanel, false);

        // Hiện lại panel Settings Popup cha
        AnimatePanel(settingsPopupPanel, true);
    }
    public void OnApplySettingsClicked()
    {
        // Kiểm tra xem panel nào đang hoạt động để gọi hàm lưu tương ứng
        if (activeSettingsPanel == panelGraphics && graphicsSettings != null)
        {
            graphicsSettings.SaveSettings();
        }
        else if (activeSettingsPanel == panelAudio && audioSettings != null)
        {
            audioSettings.SaveSettings();
        }

        // Sau khi lưu, hiển thị thông báo
        if (notificationController != null)
        {
            notificationController.ShowNotification("Save successfully");
        }
    }
    public void ExitEditModeAndReturnToSettings()
    {
        // >>> LOGIC MỚI BẮT ĐẦU TỪ ĐÂY <<<
        if (IsLayoutDirty())
        {
            // Nếu layout đã bị thay đổi, hãy hiện bảng xác nhận
            AnimatePanel(panelConfirmation, true);

            // Chuẩn bị hành động cho nút "Confirm": Lưu layout rồi mới thoát
            onConfirmAction = () => {
                SaveLayoutAndReturn(); // Gọi hàm SaveLayout bạn đã có
                GoBackToSettingsFromEditMode(); // Thoát ra
            };
        }
        else
        {
            // Nếu không có gì thay đổi, cứ thoát như bình thường
            GoBackToSettingsFromEditMode();
        }
    }

    // Tạo một hàm helper nhỏ để tránh lặp code
    private void GoBackToSettingsFromEditMode()
    {
        IsInEditMode = false;
        editModeUIPanel.SetActive(false);
        SetButtonsDraggable(false);
        SetGameplayControlsInteractable(false);
        settingsPanel.SetActive(true); // Quay về panel Settings
    }
    public bool IsLayoutDirty()
    {
        // Nếu chưa từng lưu layout, thì không thể "dirty" được.
        if (!PlayerPrefs.HasKey(LAYOUT_PREFS_KEY))
        {
            return false;
        }

        // Tải dữ liệu layout đã lưu để so sánh
        string json = PlayerPrefs.GetString(LAYOUT_PREFS_KEY);
        LayoutData savedLayoutData = JsonUtility.FromJson<LayoutData>(json);

        // Dùng Dictionary để tra cứu nhanh hơn
        var savedPositions = new Dictionary<string, Vector2>();
        foreach (var data in savedLayoutData.buttonPositions)
        {
            savedPositions[data.id] = data.position;
        }

        // Bắt đầu so sánh
        foreach (var button in controlButtons)
        {
            // Lấy vị trí đã lưu của nút hiện tại
            if (savedPositions.TryGetValue(button.buttonId, out Vector2 savedPos))
            {
                // Lấy vị trí hiện tại của nút
                Vector2 currentPos = button.GetComponent<RectTransform>().anchoredPosition;

                // ❗ Quan trọng: Không so sánh trực tiếp 2 Vector2 bằng dấu "=="
                // vì sai số của float. Thay vào đó, hãy kiểm tra khoảng cách.
                if (Vector2.Distance(currentPos, savedPos) > 0.1f)
                {
                    // Nếu tìm thấy dù chỉ một nút bị lệch vị trí, lập tức trả về true
                    return true;
                }
            }
        }

        // Nếu duyệt qua hết các nút mà không có nút nào thay đổi, trả về false
        return false;
    }
}