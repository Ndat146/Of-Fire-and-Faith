using Firebase;
using Firebase.Auth;
using Firebase.Extensions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class Login : MonoBehaviour
{
    [Header("Register")]
    public InputField ipRegisterEmail;
    public InputField ipRegisterPassword;
    public Button buttonRegister;

    [Header("Login")]
    public InputField ipLoginEmail;
    public InputField ipLoginPassword;
    public Button buttonLogin;

    [Header("Forgot Password")]
    public InputField ipForgotPasswordEmail;
    public Button buttonForgotPassword;
    public GameObject forgotPasswordForm;

    [Header("Switch form")]
    public Button buttonMoveToSignIn;
    public Button buttonMoveToRegister;
    public Button buttonMoveToForgotPassword;
    public Button buttonBackToLogin;

    public GameObject loginForm;
    public GameObject registerForm;

    [Header("Email Verification")]
    public Button buttonResendVerification;
    public Text verificationStatusText;

    [Header("Scene Names")]
    public string mainMenuSceneName = "MainMenu";

    private FirebaseAuth auth;
    private bool firebaseReady = false;

    private IEnumerator Start()
    {
        if (SceneFader.Instance != null)
        {
            SceneFader.Instance.FadeIn(0.5f);
        }

        // Chờ Firebase khởi tạo
        Debug.Log("[Login] Đang chờ Firebase khởi tạo...");
        yield return StartCoroutine(WaitForFirebaseReady());

        if (!firebaseReady)
        {
            Debug.LogError("[Login] Firebase chưa sẵn sàng. Không thể tiếp tục.");
            yield break;
        }

        auth = FirebaseAuth.DefaultInstance;
        Debug.Log("<color=green>[Login] FirebaseAuth đã sẵn sàng!</color>");

        // Gán sự kiện nút
        buttonRegister.onClick.AddListener(RegisterAccountWithFirebase);
        buttonLogin.onClick.AddListener(SignInAndLoadData);
        buttonMoveToRegister.onClick.AddListener(SwitchToRegisterForm);
        buttonMoveToSignIn.onClick.AddListener(SwitchToLoginForm);
        buttonResendVerification.onClick.AddListener(ResendVerificationEmail);
        buttonForgotPassword.onClick.AddListener(SendPasswordResetEmail);
        buttonMoveToForgotPassword.onClick.AddListener(SwitchToForgotPasswordForm);
        buttonBackToLogin.onClick.AddListener(SwitchToLoginForm);
    }

    private IEnumerator WaitForFirebaseReady()
    {
        var checkTask = FirebaseApp.CheckAndFixDependenciesAsync();
        yield return new WaitUntil(() => checkTask.IsCompleted);

        var status = checkTask.Result;
        if (status == DependencyStatus.Available)
        {
            firebaseReady = true;
            Debug.Log("<color=green>[Firebase] Firebase đã sẵn sàng!</color>");
        }
        else
        {
            Debug.LogError("[Firebase] Firebase lỗi: " + status);
            firebaseReady = false;
        }
    }

    // ======== ĐĂNG KÝ ==========
    public void RegisterAccountWithFirebase()
    {
        Debug.Log("[Login] Bắt đầu đăng ký tài khoản...");
        string email = ipRegisterEmail.text;
        string password = ipRegisterPassword.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            Debug.LogError("[Login] Email hoặc mật khẩu trống!");
            if (verificationStatusText != null)
                verificationStatusText.text = "Email hoặc mật khẩu trống!";
            return;
        }

        if (auth == null)
        {
            Debug.LogError("[Login] FirebaseAuth chưa được khởi tạo!");
            return;
        }

        auth.CreateUserWithEmailAndPasswordAsync(email, password)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    Debug.LogError("[Login] Đăng ký bị hủy.");
                    return;
                }

                if (task.IsFaulted)
                {
                    Debug.LogError("[Login] Đăng ký thất bại: " + task.Exception);
                    if (verificationStatusText != null)
                        verificationStatusText.text = "Đăng ký thất bại: " + task.Exception.Message;
                    return;
                }

                FirebaseUser user = task.Result.User;
                Debug.Log("<color=green>[Login] Đăng ký thành công:</color> " + user.Email);
                if (verificationStatusText != null)
                    verificationStatusText.text = "Đăng ký thành công. Kiểm tra email xác minh.";

                SendVerificationEmail(user);
                registerForm.SetActive(true); // Giữ form không bị ẩn
            });
    }

    // ======== ĐĂNG NHẬP ==========
    public async void SignInAndLoadData()
    {
        Debug.Log("[Login] Bắt đầu đăng nhập...");

        string email = ipLoginEmail.text;
        string password = ipLoginPassword.text;

        if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
        {
            Debug.LogError("[Login] Email hoặc mật khẩu trống!");
            return;
        }

        if (auth == null)
        {
            Debug.LogError("[Login] FirebaseAuth chưa được khởi tạo!");
            return;
        }

        try
        {
            var authResult = await auth.SignInWithEmailAndPasswordAsync(email, password);
            FirebaseUser user = authResult.User;

            if (user == null)
            {
                Debug.LogError("[Login] Không nhận được user từ Firebase!");
                return;
            }

            Debug.Log($"[Login] Đăng nhập thành công: {user.Email}, Verified = {user.IsEmailVerified}");

            if (!user.IsEmailVerified)
            {
                Debug.LogWarning("[Login] Email chưa được xác minh!");
                if (verificationStatusText != null)
                    verificationStatusText.text = "Vui lòng xác minh email trước khi đăng nhập.";
                return;
            }

            // Nếu bạn có FirebaseDataManager
            if (FirebaseDataManager.Instance != null)
            {
                FirebaseDataManager.Instance.Initialize();
                bool loadSuccess = await FirebaseDataManager.Instance.LoadPlayerData();
                Debug.Log("[Login] LoadPlayerData trả về: " + loadSuccess);

                if (loadSuccess)
                {
                    Debug.Log("[Login] Tải dữ liệu thành công → chuyển scene MainMenu");
                    SceneManager.LoadScene(mainMenuSceneName);
                }
                else
                {
                    Debug.LogError("[Login] Lỗi tải dữ liệu người chơi!");
                }
            }
            else
            {
                Debug.LogWarning("[Login] FirebaseDataManager chưa tồn tại, vào MainMenu luôn.");
                SceneManager.LoadScene(mainMenuSceneName);
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[Login] Đăng nhập thất bại: {ex.Message}");
            if (verificationStatusText != null)
                verificationStatusText.text = $"Lỗi đăng nhập: {ex.Message}";
        }
    }

    // ======== EMAIL XÁC MINH ==========
    private void SendVerificationEmail(FirebaseUser user)
    {
        if (user == null)
        {
            Debug.LogError("[Login] Không có user để gửi email xác minh.");
            return;
        }

        user.SendEmailVerificationAsync().ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("[Login] Gửi email xác minh bị hủy.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("[Login] Gửi email xác minh thất bại: " + task.Exception);
                return;
            }

            Debug.Log("[Login] Email xác minh đã được gửi đến " + user.Email);
            if (verificationStatusText != null)
                verificationStatusText.text = "Đã gửi email xác minh. Kiểm tra hộp thư.";
        });
    }

    public void ResendVerificationEmail()
    {
        FirebaseUser user = auth.CurrentUser;
        if (user == null)
        {
            Debug.LogWarning("[Login] Không tìm thấy người dùng. Đăng nhập lại trước khi gửi email xác minh.");
            return;
        }

        if (!user.IsEmailVerified)
        {
            SendVerificationEmail(user);
        }
        else
        {
            Debug.Log("[Login] Email đã được xác minh.");
            if (verificationStatusText != null)
                verificationStatusText.text = "Email đã được xác minh.";
        }
    }

    // ======== QUÊN MẬT KHẨU ==========
    public void SendPasswordResetEmail()
    {
        string email = ipForgotPasswordEmail.text;
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogError("[Login] Vui lòng nhập email để đặt lại mật khẩu.");
            return;
        }

        auth.SendPasswordResetEmailAsync(email).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("[Login] Gửi email đặt lại mật khẩu bị hủy.");
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("[Login] Gửi email đặt lại mật khẩu thất bại: " + task.Exception);
                return;
            }

            Debug.Log("[Login] Email đặt lại mật khẩu đã được gửi đến " + email);
            if (verificationStatusText != null)
                verificationStatusText.text = "Đã gửi email đặt lại mật khẩu.";
        });
    }

    // ======== SWITCH UI ==========
    public void SwitchToRegisterForm()
    {
        loginForm.SetActive(false);
        registerForm.SetActive(true);
        forgotPasswordForm.SetActive(false);
    }

    public void SwitchToLoginForm()
    {
        loginForm.SetActive(true);
        registerForm.SetActive(false);
        forgotPasswordForm.SetActive(false);
    }

    public void SwitchToForgotPasswordForm()
    {
        loginForm.SetActive(false);
        registerForm.SetActive(false);
        forgotPasswordForm.SetActive(true);
    }
}
