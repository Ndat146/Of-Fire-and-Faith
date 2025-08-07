// File: ResetLayerWeightBehaviour.cs
using UnityEngine;

public class ResetLayerWeightBehaviour : StateMachineBehaviour
{
    // Hàm này sẽ được gọi khi Animator vào state Empty (nghĩa là mọi đòn tấn công đã kết thúc)
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Tắt Layer Tấn công đi để Layer Di chuyển có thể hiển thị
        animator.SetLayerWeight(1, 0f);
    }
}
