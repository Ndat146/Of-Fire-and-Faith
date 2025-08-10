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
    public static event Action OnSkill1Pressed; // Dành cho Kiếm khí
    public static event Action OnSkill2Pressed; // Dành cho Hồi máu
    public static event Action OnSkill3Pressed; // Dành cho Buff
    public static event Action OnSkill4Pressed; // Dành cho Holy Slash
    public static bool isInputEnabled = true;

    // Các hàm để kích hoạt sự kiện từ bên ngoài (ví dụ: từ UI)
    public static void TriggerJump() => OnJumpPressed?.Invoke();
    public static void TriggerDash() => OnDashPressed?.Invoke();
    public static void TriggerLightAttack() => OnLightAttackPressed?.Invoke();
    public static void TriggerHeavyAttack() => OnHeavyAttackPressed?.Invoke();
    public static void TriggerSkill1() => OnSkill1Pressed?.Invoke();
    public static void TriggerSkill2() => OnSkill2Pressed?.Invoke();
    public static void TriggerSkill3() => OnSkill3Pressed?.Invoke();
    public static void TriggerSkill4() => OnSkill4Pressed?.Invoke();
}