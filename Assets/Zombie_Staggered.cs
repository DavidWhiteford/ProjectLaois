using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zombie_Staggered : StateMachineBehaviour
{
    HealthComponent healthComponent;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        healthComponent = animator.GetComponent<HealthComponent>();
        healthComponent._canTakeDamage = true;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (healthComponent)
        {
            if (healthComponent.DoStaggerCooldown(true))
            {
                healthComponent.isStaggered = false;
                healthComponent._staggerValue = 0;
                healthComponent._currentStaggerTime = healthComponent._staggerTimeCooldown;
                animator.SetBool("IsStaggered", false);
                animator.SetBool("Idle", true);
                healthComponent._canTakeDamage = false;
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.SetBool("Idle", true);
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
