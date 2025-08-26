using Firebase.Auth;
using Firebase.Extensions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using System.Collections;

public class Login : MonoBehaviour
{
    //Đăng ký
    [Header("Register")]
    public InputField ipRegisterEmail;
    public InputField ipRegisterPassword;
    public Button buttonRegister;

    //Đăng nhập
    [Header("Login")]
    public InputField ipLoginEmail;
    public InputField ipLoginPassword;
    public Button buttonLogin;

    //Quên mật khẩu
    [Header("Forgot Password")]
    public InputField ipForgotPasswordEmail;
    public Button buttonForgotPassword;
    public GameObject forgotPasswordForm;

    // Firebase Authentication --> đăng kí, đăng nhập
    private FirebaseAuth auth;

    //Chuyển đổi qua lại giữa đăng ký, đăng nhập
    [Header("Switch form")]
    public Button buttonMoveToSignIn;
    public Button buttonMoveToRegister;
    public Button buttonMoveToForgotPassword;
    public Button buttonBackToLogin;

    public GameObject loginForm;
    public GameObject registerForm;

    [Header("Email Verification")]
    public Button buttonResendVerification;
    public Text verificationStatusText; // Hiển thị trạng thái xác minh

    [Header("Scene Names")]
    public string loadingSceneName = "LoadScene";
    public string mainMenuSceneName = "MainMenu";

    private void Start()
    {
        if (SceneFader.Instance != null)
        {
            // Ra lệnh cho màn hình mờ dần vào (từ đen sang trong suốt)
            SceneFader.Instance.FadeIn(0.5f); // 0.5f là thời gian, bạn có thể thay đổi
        }
        auth = FirebaseAuth.DefaultInstance;

        buttonRegister.onClick.AddListener(RegisterAccountWithFirebase);
        buttonLogin.onClick.AddListener(SignInAndLoadData);
        buttonMoveToRegister.onClick.AddListener(SwitchToRegisterForm);
        buttonMoveToSignIn.onClick.AddListener(SwitchToLoginForm);
        buttonResendVerification.onClick.AddListener(ResendVerificationEmail);
        buttonForgotPassword.onClick.AddListener(SendPasswordResetEmail);
        buttonMoveToForgotPassword.onClick.AddListener(SwitchToForgotPasswordForm);
        buttonBackToLogin.onClick.AddListener(SwitchToLoginForm);
    }

    public void RegisterAccountWithFirebase()
    {
        string email = ipRegisterEmail.text;
        string password = ipRegisterPassword.text;

        auth.CreateUserWithEmailAndPasswordAsync(email, password)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    Debug.LogError("Đăng ký bị hủy.");
                    if (verificationStatusText != null)
                        verificationStatusText.text = "Đăng ký bị hủy.";
                    return;
                }

                if (task.IsFaulted)
                {
                    Debug.LogError("Đăng ký thất bại: " + task.Exception.Message);
                    if (verificationStatusText != null)
                        verificationStatusText.text = "Đăng ký thất bại: " + task.Exception.Message;
                    return;
                }

                if (task.IsCompleted)
                {
                    FirebaseUser user = task.Result.User;
                    Debug.Log("Đăng ký thành công");
                    if (verificationStatusText != null)
                        verificationStatusText.text = "Đăng ký thành công. Vui lòng kiểm tra email để xác minh.";

                    // Gửi email xác minh
                    SendVerificationEmail(user);
                }
            });
    }
    // Trong Login.cs
    // Thay đổi chữ ký hàm để có "async void"
    public async void SignInAndLoadData()
    {
        string email = ipLoginEmail.text;
        string password = ipLoginPassword.text;

        Debug.Log("[Login] Bắt đầu quá trình đăng nhập...");
        if (verificationStatusText != null) verificationStatusText.text = "Đang đăng nhập...";

        try
        {
            // 1. ĐỢI ĐĂNG NHẬP THÀNH CÔNG
            var authResult = await auth.SignInWithEmailAndPasswordAsync(email, password);
            FirebaseUser user = authResult.User;
            
            Debug.Log($"[Login] Đăng nhập thành công với user: {user.Email}");

            if (user.IsEmailVerified)
            {
                // 2. KHỞI TẠO & LẤY USER ID
                FirebaseDataManager.Instance.Initialize();
                Debug.Log("[Login] FirebaseDataManager đã được khởi tạo.");
                
                // 3. TẢI DỮ LIỆU NGƯỜI CHƠI
                if (verificationStatusText != null) verificationStatusText.text = "Đang tải dữ liệu...";
                bool loadSuccess = await FirebaseDataManager.Instance.LoadPlayerData();

                if (loadSuccess)
                {
                    // 4. CHUYỂN SCENE KHI MỌI THỨ HOÀN TẤT
                    Debug.Log("[Login] Tải dữ liệu thành công! Chuyển sang MainMenu.");
                    SceneManager.LoadScene(mainMenuSceneName);
                }
                else
                {
                    Debug.LogError("[Login] Tải dữ liệu thất bại sau khi đăng nhập.");
                    if (verificationStatusText != null) verificationStatusText.text = "Lỗi: Không thể tải dữ liệu.";
                }
            }
            else
            {
                Debug.LogWarning("[Login] Đăng nhập thành công nhưng email chưa được xác minh.");
                if (verificationStatusText != null) verificationStatusText.text = "Vui lòng xác minh email của bạn.";
            }
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"[Login] Đăng nhập thất bại: {ex.Message}");
            if (verificationStatusText != null)
            {
                // Hiển thị chi tiết lỗi ra màn hình để bạn có thể đọc khi build
                verificationStatusText.text = $"Lỗi: {ex.Message}";
            }
        }
    }

    private void SendVerificationEmail(FirebaseUser user)
    {
        if (user != null)
        {
            user.SendEmailVerificationAsync().ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    Debug.LogError("Gửi email xác minh bị hủy.");
                    if (verificationStatusText != null)
                        verificationStatusText.text = "Gửi email xác minh bị hủy.";
                    return;
                }
                if (task.IsFaulted)
                {
                    Debug.LogError("Gửi email xác minh thất bại: " + task.Exception.Message);
                    if (verificationStatusText != null)
                        verificationStatusText.text = "Gửi email xác minh thất bại.";
                    return;
                }
                if (task.IsCompleted)
                {
                    Debug.Log("Email xác minh đã được gửi đến " + user.Email);
                    if (verificationStatusText != null)
                        verificationStatusText.text = "Email xác minh đã được gửi. Vui lòng kiểm tra hộp thư.";
                }
            });
        }
    }

    public void ResendVerificationEmail()
    {
        FirebaseUser user = auth.CurrentUser;
        if (user != null)
        {
            if (!user.IsEmailVerified)
            {
                SendVerificationEmail(user);
            }
            else
            {
                Debug.Log("Email đã được xác minh.");
                if (verificationStatusText != null)
                    verificationStatusText.text = "Email đã được xác minh.";
            }
        }
        else
        {
            Debug.Log("Không tìm thấy người dùng. Vui lòng đăng nhập lại.");
            if (verificationStatusText != null)
                verificationStatusText.text = "Vui lòng đăng nhập để gửi lại email xác minh.";
        }
    }

    public void SendPasswordResetEmail()
    {
        string email = ipForgotPasswordEmail.text;

        if (string.IsNullOrEmpty(email))
        {
            Debug.LogError("Vui lòng nhập email để đặt lại mật khẩu.");
            if (verificationStatusText != null)
                verificationStatusText.text = "Vui lòng nhập email để đặt lại mật khẩu.";
            return;
        }

        auth.SendPasswordResetEmailAsync(email).ContinueWithOnMainThread(task =>
        {
            if (task.IsCanceled)
            {
                Debug.LogError("Gửi email đặt lại mật khẩu bị hủy.");
                if (verificationStatusText != null)
                    verificationStatusText.text = "Gửi email đặt lại mật khẩu bị hủy.";
                return;
            }
            if (task.IsFaulted)
            {
                Debug.LogError("Gửi email đặt lại mật khẩu thất bại: " + task.Exception.Message);
                if (verificationStatusText != null)
                    verificationStatusText.text = "Gửi email đặt lại mật khẩu thất bại.";
                return;
            }
            if (task.IsCompleted)
            {
                Debug.Log("Email đặt lại mật khẩu đã được gửi đến " + email);
                if (verificationStatusText != null)
                    verificationStatusText.text = "Email đặt lại mật khẩu đã được gửi. Vui lòng kiểm tra hộp thư.";
            }
        });
    }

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