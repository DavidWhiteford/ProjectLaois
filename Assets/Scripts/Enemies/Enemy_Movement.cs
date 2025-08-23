using System.Collections;
using System.Collections.Generic;
using Laois;
using UnityEngine;

public class Enemy_Movement : StateMachineBehaviour
{
    public bool canMove = true;

    Transform player;
    Rigidbody2D rigidbody2D;
    EnemySimpleController slimController;
    AttackKnockback attackKnockback;
    //OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        rigidbody2D = animator.GetComponent<Rigidbody2D>();
        slimController = animator.GetComponent<EnemySimpleController>();
        attackKnockback = animator.GetComponent<AttackKnockback>();
    }

    //OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        EnemySimpleAnimationController enemySimpleAnimationController = animator.GetComponent<EnemySimpleAnimationController>();
        if(enemySimpleAnimationController)
        {
            enemySimpleAnimationController.FlipSprite();
        }

        if (attackKnockback)
        {

            //if(enemyAttackKnockback.canMove)
            //{
            //    if (slimController != null)
            //    {
            //        slimController.LookAtPlayer();
            //    }
            //}
            //else
            //{
            //    enemyAttackKnockback.KnockbackEnemy();
            //}
        }

        if(slimController.IsHittingWall())
        {
            animator.SetBool("ChasePlayer", false);
        }
    }
}
