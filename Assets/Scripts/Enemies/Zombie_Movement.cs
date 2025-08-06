using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class Zombie_Movement : StateMachineBehaviour
{
    [SerializeField] float speed = 5.0f;
    ZombieController zombieController = null;
    EnemyAttackComponent enemyAttackComponent = null;

    Transform playerTransform;
    Rigidbody2D rigidbody2D;

    float chaseRange = 2.0f;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        rigidbody2D = animator.GetComponent<Rigidbody2D>();
        zombieController = animator.GetComponent<ZombieController>();
        enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if(!animator.GetBool("CanMove"))
        {
            return;
        }

        zombieController.LookAtPlayer();
        zombieController.UpdateRaycastOrigins();
        Vector2 targetPos = new Vector2(playerTransform.position.x, rigidbody2D.position.y);
        Vector2 newPos = Vector2.MoveTowards(rigidbody2D.position, targetPos, speed * Time.fixedDeltaTime);

        float distance = Vector3.Distance(playerTransform.position,rigidbody2D.position);

        if (distance >= chaseRange)
        {
           rigidbody2D.MovePosition(newPos);
        }
        else if (distance <= chaseRange ||
            zombieController.IsHittingWall())
        {
            rigidbody2D.velocity = Vector2.zero;
            animator.SetBool("Idle", true);
        }

        if (zombieController.IsHittingWall())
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

}
