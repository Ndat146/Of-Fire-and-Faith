// File: SplashController.cs (Phiên bản cuối cùng, chống Race Condition)
using UnityEngine;
using UnityEngine.SceneManagement;
using System;
using System.Collections;
using Firebase;
using Firebase.Auth;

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

    IEnumerator Start()
    {
        float startTime = Time.time;

        // Bắt đầu kiểm tra Firebase
        var dependencyTask = FirebaseApp.CheckAndFixDependenciesAsync();
        yield return new WaitUntil(() => dependencyTask.IsCompleted);

        var dependencyStatus = dependencyTask.Result;
        if (dependencyStatus == DependencyStatus.Available)
        {
            InitializeFirebaseAndListen();
        }
        else
        {
            Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
            // Nếu Firebase lỗi, vào thẳng Login
            PrepareAndLoadDirectly(loginSceneName);
            yield break; // Dừng coroutine ở đây
        }

        // Chờ cho đến khi sự kiện AuthStateChanged được kích hoạt lần đầu
        yield return new WaitUntil(() => isAuthReady);

        // Đảm bảo màn hình splash hiển thị đủ lâu
        float elapsedTime = Time.time - startTime;
        if (elapsedTime < delayBeforeLoad)
        {
            yield return new WaitForSeconds(delayBeforeLoad - elapsedTime);
        }

        // Lệnh chuyển cảnh đã được gọi bên trong AuthStateChanged, coroutine chỉ cần kết thúc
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