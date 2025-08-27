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


    public static void TriggerJump()
    {
        // <<< THÊM KIỂM TRA: Nếu đang ở Edit Mode hoặc input bị khóa, không làm gì cả >>>
        if (MobileControlManager.IsInEditMode || !isInputEnabled) return;
        OnJumpPressed?.Invoke();
    }

    public static void TriggerDash()
    {
        if (MobileControlManager.IsInEditMode || !isInputEnabled) return;
        OnDashPressed?.Invoke();
    }

    public static void TriggerLightAttack()
    {
        if (MobileControlManager.IsInEditMode || !isInputEnabled) return;
        OnLightAttackPressed?.Invoke();
    }

    public static void TriggerHeavyAttack()
    {
        if (MobileControlManager.IsInEditMode || !isInputEnabled) return;
        OnHeavyAttackPressed?.Invoke();
    }

    public static void TriggerSkill1()
    {
        if (MobileControlManager.IsInEditMode || !isInputEnabled) return;
        OnSkill1Pressed?.Invoke();
    }

    public static void TriggerSkill2()
    {
        if (MobileControlManager.IsInEditMode || !isInputEnabled) return;
        OnSkill2Pressed?.Invoke();
    }

    public static void TriggerSkill3()
    {
        if (MobileControlManager.IsInEditMode || !isInputEnabled) return;
        OnSkill3Pressed?.Invoke();
    }

    public static void TriggerSkill4()
    {
        if (MobileControlManager.IsInEditMode || !isInputEnabled) return;
        OnSkill4Pressed?.Invoke();
    }
}