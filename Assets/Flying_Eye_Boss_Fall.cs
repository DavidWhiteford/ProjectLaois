using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Flying_Eye_Boss_Fall : StateMachineBehaviour
{
    AIPath aIPath;
    AIDestinationSetter aIDestinationSetter;
    FlyingEnemyAi flyingEnemyAi = null;
    Rigidbody2D rb;
    EnemyAttackComponent enemyAttackComponent;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();
        aIDestinationSetter = animator.GetComponent<AIDestinationSetter>();
        aIPath = animator.GetComponent<AIPath>();
        flyingEnemyAi = animator.GetComponent<FlyingEnemyAi>();
        rb = animator.GetComponent<Rigidbody2D>();

        aIPath.canMove = false;
        aIPath.maxSpeed = 0.0f;
        aIDestinationSetter.target = null;

        if (enemyAttackComponent)
        {
            enemyAttackComponent.SetCanPreventAttack(true);
        }

        if (flyingEnemyAi != null)
        {
            flyingEnemyAi.SetCanMove(false);
            if (!flyingEnemyAi.GetIsGrounded())
            {
                if (rb != null)
                {
                    rb.gravityScale = 1.0f;
                }
            }
        }
    }
    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (flyingEnemyAi != null)
        {

            if (flyingEnemyAi.GetIsGrounded())
            {
                animator.SetBool("IsGrounded", true);
                animator.SetBool("IsLunging", false);
                animator.SetBool("IsStuck", false);
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{

    //}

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
