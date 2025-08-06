using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class Flying_Eye_Boss_Stuck : StateMachineBehaviour
{
    EnemyAttackComponent enemyAttackComponent;
    AIDestinationSetter aIDestinationSetter;
    AIPath aIPath;
    CountDown stuckCountDown = null;
    FlyingEnemyAi flyingEnemyAi = null;
    Rigidbody2D rb;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();
        aIDestinationSetter = animator.GetComponent<AIDestinationSetter>();
        aIPath = animator.GetComponent<AIPath>();
        flyingEnemyAi = animator.GetComponent<FlyingEnemyAi>();
        rb = animator.GetComponent<Rigidbody2D>();
        stuckCountDown = new CountDown(10.0f);
        animator.SetBool("IsDizzy", true);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (stuckCountDown.DoAttackCooldown(true))
        {
            animator.SetBool("IsDizzy", false);
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (rb != null)
        {
            rb.gravityScale = 0;
        }
        aIPath.canMove = true;
        aIPath.maxSpeed = 10;
        aIDestinationSetter.target = animator.gameObject.transform;
        flyingEnemyAi.SetCanMove(true);
        if (enemyAttackComponent)
        {
            enemyAttackComponent.SetCanPreventAttack(false);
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
