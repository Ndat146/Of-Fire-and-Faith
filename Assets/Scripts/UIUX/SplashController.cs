// File: SplashController.cs (Phiên bản cuối cùng, chống Race Condition)
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using Firebase;
using Firebase.Auth;
using System.Threading.Tasks; // <<< Thêm dòng này


public class SplashController : MonoBehaviour
{
    [Header("Settings")]
    public float delayBeforeLoad = 3f;
    public string loadingSceneName = "LoadScene";
    public string loginSceneName = "Login";
    public string mainMenuSceneName = "MainMenu";
    public float fadeOutDuration = 0.5f;

    private FirebaseAuth auth;
    private bool isAuthReady = false; // Biến cờ để kiểm soát

    async void Start()
    {
        // Đợi Firebase sẵn sàng
        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (dependencyStatus == DependencyStatus.Available)
        {
            FirebaseAuth auth = FirebaseAuth.DefaultInstance;

            // Kiểm tra xem đã có người dùng đăng nhập từ phiên trước chưa
            if (auth.CurrentUser != null)
            {
                Debug.Log($"[Splash] Người dùng {auth.CurrentUser.Email} đã đăng nhập. Tải dữ liệu...");
                
                // Nếu đã đăng nhập, tiến hành Initialize và Load Data ngay tại đây
                FirebaseDataManager.Instance.Initialize();
                bool loadSuccess = await FirebaseDataManager.Instance.LoadPlayerData();

                if (loadSuccess)
                {
                    Debug.Log("[Splash] Tải dữ liệu thành công, vào thẳng MainMenu.");
                    SceneManager.LoadScene(mainMenuSceneName);
                }
                else
                {
                    Debug.LogError("[Splash] Đã đăng nhập nhưng không tải được dữ liệu. Chuyển về Login.");
                    SceneManager.LoadScene(loginSceneName);
                }
            }
            else
            {
                // Nếu chưa có ai đăng nhập, chuyển đến scene Login
                Debug.Log("[Splash] Chưa có người dùng. Chuyển đến Login Scene.");
                SceneManager.LoadScene(loginSceneName);
            }
        }
        else
        {
            Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
            // Xử lý lỗi Firebase không khởi tạo được
        }
    }

    // Hàm này giờ chỉ đăng ký lắng nghe sự kiện
    void InitializeFirebaseAndListen()
    {
        auth = FirebaseAuth.DefaultInstance;
        auth.StateChanged += AuthStateChanged;
        // Chạy hàm 1 lần để kiểm tra trạng thái ban đầu
        AuthStateChanged(this, null);
    }

    // Hàm xử lý sự kiện khi trạng thái đăng nhập thay đổi
    // Đây là nơi chứa logic kiểm tra đăng nhập quan trọng của bạn
    void AuthStateChanged(object sender, System.EventArgs eventArgs)
    {
        // Hủy đăng ký lắng nghe ngay lập tức để tránh bị gọi lại nhiều lần
        auth.StateChanged -= AuthStateChanged;

        if (auth.CurrentUser != null)
        {
            // Người dùng đã đăng nhập
            Debug.Log($"Người dùng '{auth.CurrentUser.Email}' đã đăng nhập. Tải Main Menu qua Loading Screen.");
            PrepareAndLoadViaLoadingScreen(mainMenuSceneName, 1);
        }
        else
        {
            // Người dùng chưa đăng nhập
            Debug.Log("Chưa có người dùng đăng nhập. Tải trực tiếp Login Scene.");
            PrepareAndLoadDirectly(loginSceneName);
        }

        // Đánh dấu là Auth đã sẵn sàng để coroutine Start có thể tiếp tục
        isAuthReady = true;
    }

    void OnDestroy()
    {
        // Đảm bảo luôn hủy đăng ký khi đối tượng bị phá hủy để tránh lỗi
        if (auth != null)
        {
            auth.StateChanged -= AuthStateChanged;
        }
    }

    // --- Các hàm chuyển cảnh ---
    void PrepareAndLoadDirectly(string sceneName)
    {
        Action loadAction = () => SceneManager.LoadScene(sceneName);
        if (SceneFader.Instance != null) SceneFader.Instance.FadeOut(fadeOutDuration, loadAction);
        else loadAction();
    }

    void PrepareAndLoadViaLoadingScreen(string sceneName, int waitForInput)
    {
        Action loadAction = () => {
            PlayerPrefs.SetString("SceneToLoad", sceneName);
            PlayerPrefs.SetInt("LoadSceneWaitForInput", waitForInput);
            PlayerPrefs.Save();
            SceneManager.LoadScene(loadingSceneName);
        };
        if (SceneFader.Instance != null) SceneFader.Instance.FadeOut(fadeOutDuration, loadAction);
        else loadAction();
    }
}