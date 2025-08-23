using System.Collections;
using System.Collections.Generic;
using Laois;
using UnityEngine;

public class SkeletonMovement : StateMachineBehaviour
{
    public bool canMove = true;

    Transform player;
    Rigidbody2D rigidbody2D;
    SkeletonController skeletonController;

    //OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rigidbody2D = animator.GetComponent<Rigidbody2D>();
        skeletonController = animator.GetComponent<SkeletonController>();
    }

    //OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (skeletonController != null)
        {
            skeletonController.LookAtPlayer();
        }

        EnemySimpleAnimationController enemySimpleAnimationController = animator.GetComponent<EnemySimpleAnimationController>();
        if (enemySimpleAnimationController)
        {
            enemySimpleAnimationController.FlipSprite();
        }

        if (Vector2.Distance(player.position, rigidbody2D.position) < skeletonController.attackRange
            && !skeletonController.isBeingKnockedBack
            && skeletonController.enemyAttackComponent.GetCanAttack(GlobalHelpers.AttackTypes.Projectile))
        {
            skeletonController.moveEnemy = false;
            skeletonController.velocity.x = 0;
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
