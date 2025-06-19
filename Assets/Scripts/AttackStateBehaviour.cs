using UnityEngine;

public class AttackStateBehaviour : StateMachineBehaviour
{
    // OnStateEnter được gọi khi một transition bắt đầu và state machine bắt đầu đánh giá state này
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Khi bắt đầu vào một state tấn công, đặt weight của Attack Layer (layer 1) thành 1
        animator.SetLayerWeight(1, 1f);
    }

    // OnStateExit được gọi khi một transition kết thúc và state machine kết thúc đánh giá state này
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Khi thoát khỏi một state tấn công, đặt weight của Attack Layer (layer 1) về lại 0
        // Điều này chỉ xảy ra khi animation kết thúc và chuyển về state "Empty"
        animator.SetLayerWeight(1, 0f);
    }
}