using Pathfinding;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GlobalHelpers;

public class Flying_Attack : StateMachineBehaviour
{
    float attackSpeed = 15.0f;
    float lungeMaxDuration = 7.0f;
    float lungeStartTime = 0.0f;

    EnemyAttackComponent enemyAttackComponent;

    Transform playerTransform;

    Rigidbody2D rb;

    int doOnce = 0;

    Vector3 direction = Vector3.zero;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("IsLunging", true);

        lungeStartTime = Time.time;

        enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();
        enemyAttackComponent.SetCanDoAttackDamage();

        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;

        rb = animator.GetComponent<Rigidbody2D>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (doOnce < 1)
        {
            doOnce++;
            direction = (playerTransform.position - animator.transform.position).normalized;
        }
        animator.transform.position += direction * attackSpeed * Time.deltaTime;

        EnemyAttackComponent enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();
        if (enemyAttackComponent != null)
        {
            enemyAttackComponent.DoAttack();
        }


        if (Vector3.Distance(animator.transform.position, playerTransform.position) < 0.5f)
        {
            rb.velocity = Vector3.zero;
            animator.SetBool("IsLunging", false);
        }

        float elapsedTime = Time.time - lungeStartTime;
        if(elapsedTime > lungeMaxDuration)
        {
            rb.velocity = Vector3.zero;
            animator.SetBool("IsLunging", false);
        }

        Collider2D[] enemyHitColliders = Physics2D.OverlapCircleAll(animator.transform.position, 1);

        foreach (Collider2D enemyHitCollider in enemyHitColliders)
        {
            if (enemyHitCollider.gameObject.tag == "Player" || enemyHitCollider.gameObject.tag == "Obstacles" 
                || enemyHitCollider.gameObject.tag == "DamageTile")
            {
                rb.velocity = Vector3.zero;
                animator.SetBool("IsLunging", false);
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        doOnce = 0;
        direction = Vector3.zero;
        rb.velocity = Vector3.zero;
        animator.ResetTrigger("HeavyAttack");
        enemyAttackComponent.SetCantDoAttackDamage();
        animator.transform.eulerAngles = new Vector3(0, 0, 0);
        animator.SetBool("IsStuck", true);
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
