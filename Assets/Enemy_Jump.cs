using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Laois
{
    public class Enemy_Jump : StateMachineBehaviour
    {
        float jumpForce = 12.0f;
        float forwardForce = 5.0f;

        Rigidbody2D rigidbody2D;


        // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
        override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            animator.SetBool("IsOnGround", false);
            if(rigidbody2D == null)
            {
                rigidbody2D = animator.gameObject.GetComponent<Rigidbody2D>();
            }

            if(rigidbody2D != null)
            {
                rigidbody2D.velocity = new Vector2(rigidbody2D.velocity.x, 0.0f);

                float moveDir = Mathf.Sign(rigidbody2D.velocity.x);
                Vector2 jumpInpulse = new Vector2(moveDir * forwardForce, jumpForce);

                rigidbody2D.AddForce(jumpInpulse, ForceMode2D.Impulse);
            }
        }

        // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
        override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            
        }
    }
}
