using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Mushroom_Boss_Move : StateMachineBehaviour
{
    [SerializeField] float speed = 7.0f;
    ZombieBossController zombieBossController = null;
    EnemyAttackComponent enemyAttackComponent = null;

    Transform playerTransform;
    Rigidbody2D rigidbody2D;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        rigidbody2D = animator.GetComponent<Rigidbody2D>();
        zombieBossController = animator.GetComponent<ZombieBossController>();
        enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //zombieBossController.LookAtPlayer();
        zombieBossController.UpdateRaycastOrigins();
        Vector2 targetPos = new Vector2(playerTransform.position.x, rigidbody2D.position.y);
        Vector2 newPos = Vector2.MoveTowards(rigidbody2D.position, targetPos, speed * Time.fixedDeltaTime);

        if (Vector2.Distance(playerTransform.position, rigidbody2D.position) > enemyAttackComponent.GetEnemyRangeValues().closeRangeAttackRange)
        {
            rigidbody2D.MovePosition(newPos);
        }
        else if (Vector2.Distance(playerTransform.position, rigidbody2D.position) <= enemyAttackComponent.GetEnemyRangeValues().closeRangeAttackRange || zombieBossController.IsHittingWall())
        {
            rigidbody2D.velocity = Vector2.zero;
            animator.SetBool("Idle", true);
        }

        if (zombieBossController.IsHittingWall())
        {
            rigidbody2D.velocity = Vector2.zero;
            animator.SetBool("Idle", true);
        }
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
