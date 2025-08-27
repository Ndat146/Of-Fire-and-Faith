// File: UsernameController.cs
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class UsernameController : MonoBehaviour
{
    [SerializeField] private TMP_InputField nameInputField;
    [SerializeField] private Button confirmButton;
    [SerializeField] private TextMeshProUGUI statusText;

    private void Start()
    {
        confirmButton.onClick.AddListener(OnConfirmClicked);
    }

    private async void OnConfirmClicked()
    {
        string username = nameInputField.text.Trim();

        // Kiểm tra tên hợp lệ (ví dụ: không trống và dài 3-15 ký tự)
        if (string.IsNullOrEmpty(username) || username.Length < 3 || username.Length > 15)
        {
            statusText.text = "Tên phải từ 3-15 ký tự.";
            return;
        }

        statusText.text = "Đang lưu...";
        confirmButton.interactable = false;

        await FirebaseDataManager.Instance.UpdateUsername(username);

        // Tắt panel sau khi hoàn tất
        gameObject.SetActive(false);
    }
}