// File: PlayerInputManager.cs
using System; // Cần thiết để sử dụng Action

// Đây là một lớp tĩnh, không kế thừa từ MonoBehaviour
public static class PlayerInputManager
{
    // Định nghĩa các sự kiện (thông báo) mà các nút bấm có thể phát ra
    public static event Action OnJumpPressed;
    public static event Action OnDashPressed;
    public static event Action OnLightAttackPressed;
    public static event Action OnHeavyAttackPressed;

    // Các hàm để kích hoạt sự kiện từ bên ngoài (ví dụ: từ UI)
    public static void TriggerJump() => OnJumpPressed?.Invoke();
    public static void TriggerDash() => OnDashPressed?.Invoke();
    public static void TriggerLightAttack() => OnLightAttackPressed?.Invoke();
    public static void TriggerHeavyAttack() => OnHeavyAttackPressed?.Invoke();
}