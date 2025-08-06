
using UnityEngine;

public class Player_Pickup : StateMachineBehaviour
{
    float moveTowardsSpeed = 4.0f;
    Rigidbody2D rigidbody2D;
    Player player;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator != null)
        {
            player = animator.GetComponent<Player>();
            player.SetPlayerCanMover(false);
            player.velocity = Vector3.zero;
            GameObject objectHeld = animator.gameObject.GetComponent<Grabber>().GetHeldObject();
            if (objectHeld != null)
            {
                if (objectHeld.GetComponent<CarryObject>() != null)
                {
                    objectHeld.GetComponent<Rigidbody2D>().gravityScale = 0;
                    Destroy(objectHeld.GetComponent<CapsuleCollider2D>());
                    Destroy(objectHeld.GetComponent<BoxCollider2D>());
                }
            }
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator != null)
        {
            GameObject objectHeld = animator.gameObject.GetComponent<Grabber>().GetHeldObject();
            if (objectHeld != null)
            {
                if (objectHeld.GetComponent<CarryObject>() != null)
                {
                    rigidbody2D = objectHeld.GetComponent<Rigidbody2D>();

                    Vector3 newPos = Vector3.MoveTowards(objectHeld.transform.position,
                        animator.gameObject.GetComponent<Grabber>()._objectHeldPos.position, moveTowardsSpeed * Time.fixedDeltaTime);

                    if (Vector2.Distance(animator.gameObject.GetComponent<Grabber>()._objectHeldPos.position, 
                        objectHeld.transform.position) >= 0.3f)
                    {
                        rigidbody2D.MovePosition(newPos);
                    }
                    else if (Vector2.Distance(animator.gameObject.GetComponent<Grabber>()._objectHeldPos.position,
                        objectHeld.transform.position) <= 0.3f)
                    {
                        rigidbody2D.velocity = Vector2.zero;
                        animator.SetBool("ObjectHeld", true);
                        objectHeld.transform.position = animator.gameObject.GetComponent<Grabber>()._objectHeldPos.position;
                        objectHeld.transform.parent = animator.gameObject.transform;
                    }
                }
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator != null)
        {
            GameObject objectHeld = animator.gameObject.GetComponent<Grabber>().GetHeldObject();
            if (objectHeld != null)
            {
                if (objectHeld.GetComponent<CarryObject>() != null)
                {
                    CarryObject carryObject = objectHeld.GetComponent<CarryObject>();
                    if (carryObject != null)
                    {
                        carryObject.SetObjectHeld(true);
                        objectHeld.transform.position = animator.gameObject.GetComponent<Grabber>()._objectHeldPos.position;
                        objectHeld.transform.parent = animator.gameObject.transform;
                        
                        if (player)
                        {
                            player.SetPlayerCanMover(true);
                        }
                    }
                }
            }
        }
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
