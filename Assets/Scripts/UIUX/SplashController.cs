using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;
using Firebase;
using Firebase.Auth;

public class SplashController : MonoBehaviour
{
    [Header("Scene Names")]
    public string loginSceneName = "Login";
    public string mainMenuSceneName = "MainMenu";

    async void Start()
    {
        // 1. Đợi Firebase sẵn sàng
        var dependencyStatus = await FirebaseApp.CheckAndFixDependenciesAsync();
        if (dependencyStatus != DependencyStatus.Available)
        {
            Debug.LogError($"Could not resolve all Firebase dependencies: {dependencyStatus}");
            // Nếu Firebase lỗi, vào thẳng Login và dừng lại
            SceneManager.LoadScene(loginSceneName);
            return;
        }

        FirebaseAuth auth = FirebaseAuth.DefaultInstance;

        // 2. Kiểm tra xem đã có người dùng đăng nhập từ phiên trước chưa
        if (auth.CurrentUser != null)
        {
            Debug.Log($"[Splash] Người dùng {auth.CurrentUser.Email} đã đăng nhập. Bắt đầu tải dữ liệu...");
            
            // 3. Nếu đã đăng nhập, tiến hành Initialize và Load Data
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
            // 4. Nếu chưa có ai đăng nhập, chuyển đến scene Login
            Debug.Log("[Splash] Chưa có người dùng. Chuyển đến Login Scene.");
            SceneManager.LoadScene(loginSceneName);
        }
    }
}