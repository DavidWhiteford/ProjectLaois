using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mushroom_Boss_Idle : StateMachineBehaviour
{
    LayerMask layerMask;
    Rigidbody2D rigidbody2D;
    Transform playerTransform;
    EnemyAttackComponent enemyAttackComponent;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        layerMask = GameObject.FindGameObjectWithTag("Player").layer;
        rigidbody2D = animator.GetComponent<Rigidbody2D>();
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        RaycastHit2D hitLeft = Physics2D.Raycast(rigidbody2D.position, Vector3.left, 6.0f, layerMask);
        RaycastHit2D hitRight = Physics2D.Raycast(rigidbody2D.position, Vector3.right, 6.0f, layerMask);

        Debug.DrawRay(rigidbody2D.position, Vector3.left * 6.0f, Color.blue);
        Debug.DrawRay(rigidbody2D.position, Vector3.right * 6.0f, Color.blue);

        //if (zombieBossController.CanSeePlayer())
        //{
        //    animator.SetBool("Idle", false);
        //}
        //else
        //{
        //    animator.SetBool("Idle", true);
        //}

        if (Vector2.Distance(playerTransform.position, rigidbody2D.position) <= enemyAttackComponent.GetEnemyRangeValues().chaseRange && 
            Vector2.Distance(playerTransform.position, rigidbody2D.position) >= enemyAttackComponent.GetEnemyRangeValues().closeRangeAttackRange)
        {
            animator.SetBool("Idle", false);
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    //override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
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
