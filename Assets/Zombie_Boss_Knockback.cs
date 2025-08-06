using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zombie_Boss_Knockback : StateMachineBehaviour
{
    ZombieBossController zombieBossController = null;
   
    public float knockBackForce;
    Rigidbody2D rigidbody2D;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        zombieBossController = animator.GetComponent<ZombieBossController>();
        rigidbody2D = animator.GetComponent<Rigidbody2D>();
        rigidbody2D.velocity = Vector2.zero;
        knockBackForce = 4;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        zombieBossController.UpdateRaycastOrigins();
        //enemyAttackKnockback.CheckIfObjectBeingKnockedBack(zombieBossController.IsOnGround());
        //if (!enemyAttackKnockback.canMove)
        //{
        //    enemyAttackKnockback.KnockbackGameObject(knockBackForce);
        //}
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        rigidbody2D.velocity = Vector2.zero;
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
