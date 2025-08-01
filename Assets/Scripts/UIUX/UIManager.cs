// UIManager.cs
using UnityEngine;
using DG.Tweening; // <<< DOTWEEN: Thêm thư viện DoTween

public class UIManager : MonoBehaviour
{
    [Header("Main Panels")]
    public GameObject panelMainMenu;
    public GameObject panelSettings; // Panel chứa 3 nút Graphics, Audio, Controls
    public GameObject panelAchievements;

    [Header("Settings Sub-Panels")]
    public GameObject panelGraphics;
    public GameObject panelAudio;
    public GameObject panelControls;

    [Header("Animation Settings")]
    public float transitionDuration = 0.35f; // Thời gian chuyển cảnh
    public Ease transitionEase = Ease.OutExpo; // Kiểu chuyển động cho panel hiện ra

    // <<< DOTWEEN: Hàm mới để xử lý hiệu ứng cho các panel
    private void AnimatePanel(GameObject panel, bool show)
    {
        // Yêu cầu phải có CanvasGroup trên panel
        CanvasGroup cg = panel.GetComponent<CanvasGroup>();
        if (cg == null)
        {
            Debug.LogError("Panel " + panel.name + " is missing a CanvasGroup component!", panel);
            panel.SetActive(show); // Dự phòng nếu không có CanvasGroup
            return;
        }

        // Dừng mọi animation cũ trên panel này để tránh xung đột
        cg.DOKill();
        panel.transform.DOKill();

        if (show)
        {
            // Thiết lập trạng thái ban đầu trước khi hiện ra
            panel.SetActive(true);
            cg.alpha = 0;
            panel.transform.localScale = Vector3.one * 0.95f;

            // Chạy animation
            cg.DOFade(1, transitionDuration).SetEase(Ease.Linear);
            panel.transform.DOScale(1, transitionDuration).SetEase(transitionEase);
        }
        else
        {
            // Chạy animation ẩn đi và tắt GameObject khi xong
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
    }

    public void ShowAudioSettings()
    {
        AnimatePanel(panelSettings, false);
        AnimatePanel(panelAudio, true);
    }

    public void ShowControlsSettings()
    {
        AnimatePanel(panelSettings, false);
        AnimatePanel(panelControls, true);
    }

    // ----- Các hàm xử lý nút Back -----

    public void BackToMainMenu() // Dùng cho nút Back từ Settings hoặc Achievements
    {
        AnimatePanel(panelSettings, false);
        AnimatePanel(panelAchievements, false);
        AnimatePanel(panelMainMenu, true);
    }

    public void BackToSettingsSelection() // Dùng cho nút Back từ các panel con của Settings
    {
        AnimatePanel(panelGraphics, false);
        AnimatePanel(panelAudio, false);
        AnimatePanel(panelControls, false);
        AnimatePanel(panelSettings, true);
    }
}