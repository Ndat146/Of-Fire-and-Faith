using UnityEngine;

// Script này không cần gắn vào GameObject, nó sẽ được thêm vào Animator
public class StateDebugLogger : StateMachineBehaviour
{
    // OnStateEnter được gọi ngay khi Animator bắt đầu chạy state này
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Dùng LogError để có màu đỏ, không thể bỏ sót trong Console
        Debug.LogError($"<color=lime>=== ANIMATOR STATE ENTER ===</color> Vừa vào state LeapAttack trên '{animator.gameObject.name}'");
    }

    // OnStateExit được gọi ngay khi Animator thoát khỏi state này
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Debug.LogError($"<color=red>=== ANIMATOR STATE EXIT ===</color> Vừa thoát khỏi state LeapAttack trên '{animator.gameObject.name}'");
    }
}