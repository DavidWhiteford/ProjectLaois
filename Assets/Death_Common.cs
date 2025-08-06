using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Death_Common : StateMachineBehaviour
{

    public float shrinkDuration = 2.0f;
    private Vector3 targetScale = Vector3.zero;
    private Vector3 initialScale;
    private float timer = 0.0f;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        initialScale = animator.transform.localScale;

        //Adjust this to use a death effect
        Instantiate(Assets.Instance.bloodEffect, animator.gameObject.transform.position, Quaternion.identity);
        Destroy(animator.gameObject);
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        // Update the timer based on the elapsed time
        timer += Time.deltaTime;
        float progress = timer / shrinkDuration;

        animator.transform.localScale = Vector3.Lerp(initialScale, targetScale, progress);

        if (animator.transform.localScale.x < 0)  animator.transform.localScale = Vector3.zero;
        if (progress >= 1.0f)
        {
            // Set the final scale to zero to ensure precision
            animator.transform.localScale = Vector3.zero;

            //Adjust this to use a death effect
            Instantiate(Assets.Instance.bloodEffect, animator.gameObject.transform.position, Quaternion.identity);
            Destroy(animator.gameObject);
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
