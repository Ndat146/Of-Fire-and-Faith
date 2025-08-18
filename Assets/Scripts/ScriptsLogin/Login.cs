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

    private void Start()
    {
        auth = FirebaseAuth.DefaultInstance;

        buttonRegister.onClick.AddListener(RegisterAccountWithFirebase);
        buttonLogin.onClick.AddListener(SignInAccountWithFirebase);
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
    private IEnumerator LoadMainMenuAfterDelay()
    {
        // 1. Đợi 1 giây
        yield return new WaitForSeconds(1f);

        // 2. Tải trực tiếp Scene MainMenu
        // Hãy chắc chắn tên "MainMenu" là chính xác
        SceneManager.LoadScene("MainMenu");
    }
    public void SignInAccountWithFirebase()
    {
        string email = ipLoginEmail.text;
        string password = ipLoginPassword.text;

        auth.SignInWithEmailAndPasswordAsync(email, password)
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled)
                {
                    Debug.Log("Đăng nhập bị hủy");
                    if (verificationStatusText != null)
                        verificationStatusText.text = "Đăng nhập bị hủy.";
                    return;
                }
                if (task.IsFaulted)
                {
                    Debug.LogError("Đăng nhập thất bại: " + task.Exception.Message);
                    if (verificationStatusText != null)
                        verificationStatusText.text = "Đăng nhập thất bại: " + task.Exception.Message;
                    return;
                }
                if (task.IsCompleted)
                {
                    FirebaseUser user = task.Result.User;
                    if (user.IsEmailVerified)
                    {
                        Debug.Log("Đăng nhập thành công");
                        if (verificationStatusText != null)
                            verificationStatusText.text = "Đăng nhập thành công!";
                        StartCoroutine(LoadMainMenuAfterDelay());
                    }
                    else
                    {
                        Debug.Log("Email chưa được xác minh. Vui lòng xác minh email trước khi đăng nhập.");
                        if (verificationStatusText != null)
                            verificationStatusText.text = "Vui lòng xác minh email trước khi đăng nhập.";
                    }
                }
            });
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