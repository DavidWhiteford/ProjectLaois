using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Laois
{
    public class Jumping_Movement : StateMachineBehaviour
    {
        Rigidbody2D rigidbody2D;
        bool jumped = false;
        float jumpForceX = 5.0f, jumpForceY = 5.0f;
        

        //OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
        override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            EnemySimpleController enemySimpleController = animator.GetComponent<EnemySimpleController>();
            if (enemySimpleController != null)
            {
                Vector2 directionToPlayer = (GameReferences.Instance.Player.transform.position - animator.transform.position).normalized;
                rigidbody2D = animator.GetComponent<Rigidbody2D>();
                if (rigidbody2D && !jumped)
                {
                    rigidbody2D.velocity = new Vector2(directionToPlayer.x * jumpForceX, jumpForceY);
                    jumped = true;
                }
            }
        }

        //OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
        override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {

        }

        //OnStateExit is called when a transition ends and the state machine finishes evaluating this state
        override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
        {
            jumped = false;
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
}
