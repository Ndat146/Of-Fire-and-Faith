// File: AttackBehaviour.cs
using UnityEngine;

public class AttackBehaviour : StateMachineBehaviour
{
    private EnemyBase enemyBase;

    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (enemyBase == null)
        {
            enemyBase = animator.GetComponent<EnemyBase>();
        }
    }

    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Liên tục ra lệnh cho EnemyBase cố gắng tấn công
        enemyBase?.AttemptToAttack();
    }
}