using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player_Lunge : StateMachineBehaviour
{
    [SerializeField] float lungeDistance = 3.0f;
    [SerializeField] float lungeSpeed = 3.0f;
    [SerializeField] float lungeDuration = 0.2f;
    private bool isLunging = false;
    private Vector3 lungeTarget;
    private Vector3 lungeStart;
    private float lungeTime;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        //player = animator.GetComponent<Player>();
        //isLunging = true;

        //lungeStart = animator.transform.position;

        //float lungeDirection = player.isLeft ? 1.0f : -1.0f;
        //lungeTarget = new Vector2(animator.transform.position.x + lungeDirection * lungeDistance, animator.transform.position.y);

        //lungeTime = 0f;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        float movement = Input.GetAxis("Horizontal");
        
        if (isLunging)
        {
            lungeTime += Time.deltaTime;

            float fraction = lungeTime / lungeDuration;

            Vector3 direction = (lungeStart - lungeTarget).normalized;
            animator.GetComponent<Rigidbody2D>().velocity = direction * lungeSpeed * Time.deltaTime;

            if (fraction >= 1f)
            {
                isLunging = false;
            }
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
