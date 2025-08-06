using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Skeleton_Boss_MultiArrow : StateMachineBehaviour
{
    EnemyAttackComponent enemyAttackComponent = null;
    bool arrowsSpawned = false;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();   
        if(enemyAttackComponent != null)
        {
            enemyAttackComponent.DestroyMuliArrowsInList();
            enemyAttackComponent.ClearMultiArrowList();
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (enemyAttackComponent != null)
        {
            if(enemyAttackComponent.SpawnMultiArrow())
            {
                arrowsSpawned = true;
            }
        }
    }

    //OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (arrowsSpawned)
        {
            if (enemyAttackComponent != null)
            {
                enemyAttackComponent.ShootMultiArrow();
            }
        }
    }

    // OnStateMove is called right after Animator.OnAnimatorMove()
    //override public void OnStateMove(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that processes and affects root motion
    //}

    // OnStateIK is called right after Animator.OnAnimatorIK()
    //override public void OnStateIK(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    // Implement code that sets up animation IK (inverse kinematics)
    //}
}
