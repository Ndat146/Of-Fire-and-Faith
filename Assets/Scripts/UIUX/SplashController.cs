// SplashController.cs (Phiên bản cuối cùng, kết hợp cả hai)
using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System;
using Firebase;
using Firebase.Auth;

public class SplashController : MonoBehaviour
{
    [Header("Settings")]
    [Tooltip("Thời gian tối thiểu để màn hình splash hiển thị")]
    public float delayBeforeLoad = 3f;

    [Tooltip("Tên của Scene màn hình tải")]
    public string loadingSceneName = "LoadScene";

    [Tooltip("Thời gian hiệu ứng fade out")]
    public float fadeOutDuration = 0.5f;

    // Biến nội bộ để quản lý trạng thái Firebase
    private DependencyStatus dependencyStatus;
    private FirebaseAuth auth;

    IEnumerator Start()
    {
        // Ghi lại thời điểm bắt đầu để tính toán thời gian chờ
        float startTime = Time.time;

        // Bắt đầu kiểm tra Firebase NGAY LẬP TỨC mà không cần chờ đợi
        var dependencyTask = FirebaseApp.CheckAndFixDependenciesAsync();

        // Chờ cho đến khi việc kiểm tra Firebase hoàn tất
        yield return new WaitUntil(() => dependencyTask.IsCompleted);

        // Đảm bảo màn hình splash hiển thị đủ lâu theo giá trị 'delayBeforeLoad'
        float elapsedTime = Time.time - startTime;
        if (elapsedTime < delayBeforeLoad)
        {
            yield return new WaitForSeconds(delayBeforeLoad - elapsedTime);
        }

        // Bây giờ, xử lý kết quả của việc kiểm tra Firebase
        dependencyStatus = dependencyTask.Result;
        if (dependencyStatus == DependencyStatus.Available)
        {
            // Nếu Firebase đã sẵn sàng, chúng ta khởi tạo và kiểm tra đăng nhập
            InitializeFirebaseAndProceed();
        }
        else
        {
            // Nếu có lỗi, ghi log và đưa về màn hình Login để người chơi thử lại
            Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
            PrepareAndLoadScene("Login", 1); // 1 = chờ người chơi nhấn
        }
    }

    void InitializeFirebaseAndProceed()
    {
        auth = FirebaseAuth.DefaultInstance;
        string nextSceneName;
        int waitForInput;

        // Kiểm tra xem có người dùng nào đang đăng nhập không
        if (auth.CurrentUser != null)
        {
            // TRƯỜNG HỢP 1: Đã đăng nhập -> Vào thẳng Main Menu
            Debug.Log($"Người dùng '{auth.CurrentUser.Email}' đã đăng nhập. Vào thẳng Main Menu.");
            nextSceneName = "MainMenu";
            waitForInput = 1; // 0 = không cần chờ
        }
        else
        {
            // TRƯỜNG HỢP 2: Chưa đăng nhập -> Tới màn hình Login
            Debug.Log("Chưa có người dùng đăng nhập. Tới màn hình Login.");
            nextSceneName = "Login";
            waitForInput = 1; // 1 = chờ người chơi nhấn
        }

        // Chuẩn bị và tải scene tiếp theo
        PrepareAndLoadScene(nextSceneName, waitForInput);
    }

    // Hàm helper để chuẩn bị và thực hiện việc chuyển cảnh
    void PrepareAndLoadScene(string sceneName, int waitForInput)
    {
        // Định nghĩa hành động sẽ làm sau khi fade out
        Action loadAction = () => {
            PlayerPrefs.SetString("SceneToLoad", sceneName);
            PlayerPrefs.SetInt("LoadSceneWaitForInput", waitForInput);
            PlayerPrefs.Save();
            SceneManager.LoadScene(loadingSceneName);
        };

        // Kiểm tra xem có SceneFader không để thực hiện hiệu ứng
        if (SceneFader.Instance != null)
        {
            // Nếu có, thực hiện fade out và sau đó chạy loadAction
            SceneFader.Instance.FadeOut(fadeOutDuration, loadAction);
        }
        else
        {
            // Nếu không có SceneFader, thực hiện hành động ngay lập tức
            loadAction();
        }
    }
}