// File: ChaseBehaviour.cs

using UnityEngine;

public class ChaseBehaviour : StateMachineBehaviour
{
    private EnemyBase enemyBase;

    // OnStateEnter được gọi khi transition vào state này bắt đầu
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Lấy script EnemyBase từ đối tượng có Animator này
        if (enemyBase == null)
        {
            enemyBase = animator.GetComponent<EnemyBase>();
        }
    }

    // OnStateUpdate được gọi ở mỗi frame khi đang ở trong state này
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Ra lệnh cho EnemyBase di chuyển
        enemyBase?.MoveTowardsPlayer();
    }
}