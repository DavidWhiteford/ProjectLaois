using System.Collections;
using System.Collections.Generic;
using Laois;
using Unity.Mathematics;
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
    float minDelayToRandomJump = 3.0f;
    float maxDelayToRandomJump = 9.0f;
    float nextRandomJump = 0.0f;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        rigidbody2D = animator.GetComponent<Rigidbody2D>();
        zombieController = animator.GetComponent<ZombieController>();
        enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();
        ScheduleNextRandomJump();

    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if(!animator.GetBool("CanMove"))
        {
            return;
        }

        EnemySimpleAnimationController enemySimpleAnimationController = animator.GetComponent<EnemySimpleAnimationController>();
        if (enemySimpleAnimationController)
        {
            enemySimpleAnimationController.FlipSprite();
        }

        float distance = Vector3.Distance(playerTransform.position,rigidbody2D.position);

        if (distance >= chaseRange)
        {
            float moveDir = math.sign(playerTransform.position.x - rigidbody2D.position.x);
            rigidbody2D.velocity = new Vector2(moveDir * speed, rigidbody2D.velocity.y);
            Debug.Log("RigidBody Vel: " + rigidbody2D.velocity);
        }
        else if (distance <= chaseRange)
        {
            rigidbody2D.velocity = new Vector2(0, rigidbody2D.velocity.y);
            animator.SetBool("Idle", true);
        }

        if (zombieController.IsHittingWall() /*||*/)
        {
            animator.SetTrigger("Jump");
        }

        if(Time.time >= nextRandomJump)
        {
            animator.SetTrigger("Jump");
            ScheduleNextRandomJump();
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        rigidbody2D.velocity = Vector2.zero;
    }

    void ScheduleNextRandomJump()
    {
        float jumpDelay = UnityEngine.Random.Range(minDelayToRandomJump, maxDelayToRandomJump);
        nextRandomJump = Time.time + jumpDelay;
    }
}
