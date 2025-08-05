
using UnityEngine;
using DG.Tweening;
using System;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    [Header("Main Panels")]
    public GameObject panelMainMenu;
    public GameObject panelSettings;
    public GameObject panelAchievements;

    [Header("Settings Sub-Panels")]
    public GameObject panelGraphics;
    public GameObject panelAudio;
    public GameObject panelControls;

    [Header("Confirmation Dialog")]
    public GameObject panelConfirmation;

    [Header("Settings Scripts")]
    public GraphicsSettings graphicsSettings;
    public AudioSettings audioSettings;

    private Action onConfirmAction;
    private GameObject activeSettingsPanel;
    public NotificationController notificationController;


    [Header("Animation Settings")]
    public float transitionDuration = 0.35f;
    public Ease transitionEase = Ease.OutExpo;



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
            cg.DOFade(1, transitionDuration).SetEase(Ease.Linear);
            panel.transform.DOScale(1, transitionDuration).SetEase(transitionEase);
        }
        else
        {
            cg.DOFade(0, transitionDuration).SetEase(Ease.Linear);
            panel.transform.DOScale(0.95f, transitionDuration)
                .SetEase(Ease.InExpo)
                .OnComplete(() => panel.SetActive(false));
        }
    }

    // ----- Các hàm cho Menu chính -----
    public void OpenSettings()
    {
        AnimatePanel(panelMainMenu, false);
        AnimatePanel(panelSettings, true);
    }

    public void OpenAchievements()
    {
        AnimatePanel(panelMainMenu, false);
        AnimatePanel(panelAchievements, true);
    }

    // ----- Các hàm cho Menu Cài đặt -----
    public void ShowGraphicsSettings()
    {
        AnimatePanel(panelSettings, false);
        AnimatePanel(panelGraphics, true);
        activeSettingsPanel = panelGraphics;
    }

    public void ShowAudioSettings()
    {
        AnimatePanel(panelSettings, false);
        AnimatePanel(panelAudio, true);
        activeSettingsPanel = panelAudio;
    }

    public void ShowControlsSettings()
    {
        AnimatePanel(panelSettings, false);
        AnimatePanel(panelControls, true);
        activeSettingsPanel = panelControls;
    }

    // ----- Các hàm xử lý nút Back -----
    public void BackToMainMenu()
    {
        AnimatePanel(panelSettings, false);
        AnimatePanel(panelAchievements, false);
        AnimatePanel(panelMainMenu, true);
    }

    public void BackToSettingsSelection()
    {
        bool needsConfirmation = false;
        if (activeSettingsPanel == panelGraphics && graphicsSettings.IsDirty())
        {
            onConfirmAction = () => { graphicsSettings.ApplyAndSaveSettings(); GoBackToSettings(); };
            needsConfirmation = true;
        }
        else if (activeSettingsPanel == panelAudio && audioSettings.IsDirty())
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

    private void GoBackToSettings()
    {
        AnimatePanel(activeSettingsPanel, false);
        AnimatePanel(panelSettings, true);
    }

    // ----- Các hàm cho Panel xác nhận -----
    public void OnConfirmClicked()
    {
        onConfirmAction?.Invoke();
        AnimatePanel(panelConfirmation, false);
    }

    // <<< THAY ĐỔI: Hàm OnCancelClicked giờ sẽ hủy thay đổi và quay lại
    public void OnCancelClicked()
    {
        // 1. Hủy các thay đổi chưa lưu bằng cách gọi hàm đã viết
        if (activeSettingsPanel == panelGraphics && graphicsSettings != null)
        {
            graphicsSettings.RevertChanges(); // Gọi hàm mới
        }
        else if (activeSettingsPanel == panelAudio && audioSettings != null)
        {
            // Giả sử bạn cũng sẽ nâng cấp AudioSettings theo cách tương tự
            audioSettings.LoadCurrentSettings(); // Tạm thời giữ nguyên
        }

        // 2. Quay lại màn hình chọn cài đặt
        GoBackToSettings();

        // 3. Đóng cửa sổ hỏi lại
        AnimatePanel(panelConfirmation, false);
    }
    public void PlayClickSound()
    {
        AudioManager.Instance.Play_UIClick();
    }
    public void StartNewGame()
    {

        PlayerPrefs.SetString("SceneToLoad", "Player");
        PlayerPrefs.SetInt("LoadSceneWaitForInput", 0);

        // Giả sử scene màn hình tải của bạn tên là "LoadingScene"
        SceneManager.LoadScene("LoadScene");
    }
    public void OnApplySettingsClicked()
    {
        // Kiểm tra xem panel nào đang hoạt động để gọi hàm lưu tương ứng
        if (activeSettingsPanel == panelGraphics && graphicsSettings != null)
        {
            graphicsSettings.ApplyAndSaveSettings();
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
    public void QuitGame()
    {
        Application.Quit();
    }
}