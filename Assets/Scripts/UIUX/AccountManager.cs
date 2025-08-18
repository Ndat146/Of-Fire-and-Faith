// AccountManager.cs
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Firebase.Auth;
using System; // Cần thiết để dùng DateTimeOffset

public class AccountManager : MonoBehaviour
{
    [Header("UI Elements")]
    public TextMeshProUGUI emailText;
    public TextMeshProUGUI userIDText;
    public TextMeshProUGUI joinDateText;

    // Hàm OnEnable() được gọi mỗi khi GameObject được kích hoạt.
    // Rất phù hợp để cập nhật thông tin cho panel UI.
    private void OnEnable()
    {
        // Lấy người dùng đang đăng nhập hiện tại từ Firebase
        FirebaseUser user = FirebaseAuth.DefaultInstance.CurrentUser;

        if (user != null)
        {
            // Điền thông tin vào các trường Text
            emailText.text = user.Email;
            userIDText.text = user.UserId;

            // Metadata chứa thông tin về thời gian tạo tài khoản
            // Dữ liệu trả về là Unix Time (milliseconds), cần chuyển đổi
            if (user.Metadata != null)
            {
                DateTimeOffset creationDate = DateTimeOffset.FromUnixTimeMilliseconds((long)user.Metadata.CreationTimestamp);
                joinDateText.text = creationDate.ToString("dd/MM/yyyy"); // Format ngày tháng theo ý muốn
            }
            else
            {
                joinDateText.text = "Không có dữ liệu";
            }
        }
        else
        {
            // Trường hợp người dùng chưa đăng nhập mà vào được đây (khó xảy ra)
            emailText.text = "Không có dữ liệu";
            userIDText.text = "Không có dữ liệu";
            joinDateText.text = "Không có dữ liệu";
            Debug.LogError("AccountManager: Không tìm thấy người dùng đã đăng nhập!");
        }
    }

    // Hàm này sẽ được gọi bởi nút Đăng xuất
    public void Logout()
    {
        // Đăng xuất khỏi Firebase
        FirebaseAuth.DefaultInstance.SignOut();

        // Quay trở lại màn hình đăng nhập
        // Hãy chắc chắn bạn thay "LoginScene" bằng tên scene đăng nhập thực tế của bạn
        Debug.Log("Người dùng đã đăng xuất. Quay về màn hình Login.");
        SceneManager.LoadScene("Login"); // <<< THAY TÊN SCENE CỦA BẠN VÀO ĐÂY
    }
}