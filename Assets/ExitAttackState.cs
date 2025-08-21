using UnityEngine;

public class ExitAttackState : StateMachineBehaviour
{
    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        FantasyWarriorController boss = animator.GetComponent<FantasyWarriorController>();
        if (boss != null)
        {
            boss.EndAttack();
        }

        
    }
}
