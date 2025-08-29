// File: VFXSettingApplicator.cs (Phiên bản cuối cùng - Dùng Events)
using UnityEngine;

[RequireComponent(typeof(ParticleSystemRenderer))]
public class VFXSettingApplicator : MonoBehaviour
{
    private ParticleSystemRenderer psRenderer;

    void Awake()
    {
        psRenderer = GetComponent<ParticleSystemRenderer>();
    }

    // OnEnable được gọi khi GameObject được bật
    void OnEnable()
    {
        // Đăng ký lắng nghe tín hiệu
        GameSettingsManager.OnVFXSettingChanged += HandleVFXSettingChange;

        // Đọc cài đặt hiện tại từ PlayerPrefs
        bool isVFXEnabled = PlayerPrefs.GetInt("VFXEnabled", 1) == 1;

        // Tự áp dụng cài đặt
        if (psRenderer != null)
        {
            psRenderer.enabled = isVFXEnabled;
        }

        // <<< THÊM DÒNG LOG CHI TIẾT NÀY VÀO >>>
        Debug.Log($"[VFX Applicator] Đối tượng '{gameObject.name}' đã chạy OnEnable. Đọc PlayerPrefs 'VFXEnabled' = {isVFXEnabled}. Trạng thái Renderer được đặt thành: {psRenderer.enabled}", this.gameObject);
    }

    // OnDisable được gọi khi GameObject bị tắt, rất quan trọng để hủy đăng ký
    void OnDisable()
    {
        // Hủy đăng ký để tránh lỗi
        GameSettingsManager.OnVFXSettingChanged -= HandleVFXSettingChange;
    }

    // Hàm này sẽ được tự động gọi bởi event mỗi khi có tín hiệu mới
    private void HandleVFXSettingChange(bool isEnabled)
    {
        if (psRenderer != null)
        {
            // Cập nhật trạng thái renderer dựa trên tín hiệu nhận được
            psRenderer.enabled = isEnabled;
        }
    }
}