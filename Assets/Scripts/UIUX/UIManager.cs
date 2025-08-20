using UnityEngine;

using DG.Tweening;

using System;

using UnityEngine.SceneManagement;
using TMPro;



public class UIManager : MonoBehaviour

{

    [Header("Main Panels")]

    public GameObject panelMainMenu;

    public GameObject panelSettings;

    public GameObject panelAchievements;

    public GameObject panelAccount;
    
    public GameObject panelCharacterSelection; // <<< THÊM DÒNG NÀY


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
    
    // ĐỔI TÊN HÀM NÀY ĐỂ RÕ NGHĨA HƠN
    public void ShowCharacterSelection()
    {
        AnimatePanel(panelMainMenu, false);
        AnimatePanel(panelCharacterSelection, true);
    }



    // ----- Các hàm xử lý nút Back -----

    public void BackToMainMenu()

    {

        AnimatePanel(panelSettings, false);

        AnimatePanel(panelAchievements, false);

        AnimatePanel(panelAccount, false);
        
        AnimatePanel(panelCharacterSelection, false); // <<< THÊM DÒNG NÀY

        AnimatePanel(panelMainMenu, true);

    }



    public void BackToSettingsSelection()
    {
        bool needsConfirmation = false;

        // BƯỚC 1: KIỂM TRA CÓ THAY ĐỔI CHƯA LƯU HAY KHÔNG
        // Kiểm tra xem panel Graphics có đang mở và có thay đổi chưa lưu không
        if (activeSettingsPanel == panelGraphics && graphicsSettings != null && graphicsSettings.IsDirty())
        {
            // Nếu CÓ, chúng ta chuẩn bị hành động cho nút "Lưu"
            // Hành động này sẽ là: "Lưu cài đặt đồ họa, sau đó quay lại màn hình chọn Cài đặt"
            onConfirmAction = () => { graphicsSettings.SaveSettings(); GoBackToSettings(); };
            needsConfirmation = true; // Đánh dấu là cần phải hỏi người chơi
        }
        // Tương tự, kiểm tra với panel Audio
        else if (activeSettingsPanel == panelAudio && audioSettings != null && audioSettings.IsDirty())
        {
            // Nếu CÓ, hành động cho nút "Lưu" sẽ là: "Lưu cài đặt âm thanh, sau đó quay lại"
            onConfirmAction = () => { audioSettings.SaveSettings(); GoBackToSettings(); };
            needsConfirmation = true; // Đánh dấu là cần phải hỏi
        }

        // BƯỚC 2: QUYẾT ĐỊNH HIỂN THỊ PANEL HAY KHÔNG
        // Nếu biến needsConfirmation đã được bật lên ở trên
        if (needsConfirmation)
        {
            // Hiển thị bảng hỏi "Bạn có muốn lưu không?"
            AnimatePanel(panelConfirmation, true);
        }
        else
        {
            // Nếu không có gì thay đổi, cứ quay lại như bình thường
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
        // Thực thi hành động đã được lưu trong biến onConfirmAction ở hàm BackToSettingsSelection()
        onConfirmAction?.Invoke();
        // Sau khi thực thi xong, đóng panel hỏi lại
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

    // public void PlayClickSound()
    //
    // {
    //
    //     AudioManager.Instance.Play_UIClick();
    //
    // }
    public void StartGameplayScene()
    {
        // Giả sử scene gameplay của bạn tên là "Player"
        // và bạn muốn đi qua màn hình loading
        PlayerPrefs.SetString("SceneToLoad", "Player"); 
        PlayerPrefs.SetInt("LoadSceneWaitForInput", 1);
        PlayerPrefs.Save();
        SceneManager.LoadScene("LoadScene");
    }
    public void StartNewGame()
    {
        // Thay vì tải scene, giờ nó sẽ mở màn hình chọn nhân vật
        ShowCharacterSelection();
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
    public void OpenAccountPanel()
    {
        AnimatePanel(panelMainMenu, false);
        AnimatePanel(panelAccount, true);
    }
    public void QuitGame()
    {
        Application.Quit();
    }
}