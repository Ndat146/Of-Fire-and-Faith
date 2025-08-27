// File: UIInputBridge.cs
using UnityEngine;

public class UIInputBridge : MonoBehaviour
{
    // [Header("Movement Buttons")]
    // [Tooltip("Kéo đối tượng UI chứa nút di chuyển TRÁI vào đây")]
    // public UIMovementButton leftButton;
    //
    // [Tooltip("Kéo đối tượng UI chứa nút di chuyển PHẢI vào đây")]
    // public UIMovementButton rightButton;
    // // Các hàm này sẽ được gọi bởi sự kiện OnClick() của các Button
    public void HandleJumpButton()
    {
        PlayerInputManager.TriggerJump();
    }

    public void HandleDashButton()
    {
        PlayerInputManager.TriggerDash();
    }

    public void HandleLightAttackButton()
    {
        PlayerInputManager.TriggerLightAttack();
    }

    public void HandleHeavyAttackButton()
    {
        PlayerInputManager.TriggerHeavyAttack();
    }
    // ✨ THÊM CÁC HÀM HANDLE MỚI CHO SKILL
    public void HandleSkill1Button()
    {
        PlayerInputManager.TriggerSkill1();
    }

    public void HandleSkill2Button()
    {
        PlayerInputManager.TriggerSkill2();
    }

    public void HandleSkill3Button()
    {
        PlayerInputManager.TriggerSkill3();
    }
    public void HandleSkill4Button()
    {
        PlayerInputManager.TriggerSkill4();
    }
}