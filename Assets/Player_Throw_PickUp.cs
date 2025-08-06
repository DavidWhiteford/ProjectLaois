using UnityEngine;

public class Player_Throw_PickUp : StateMachineBehaviour
{
    Player player = null;
    Camera _playerCamera;
    [SerializeField] int clampOffset = 7;
    [SerializeField] float LaunchingForce = 2;


    float directionX;
    GameObject objectHeld;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (animator != null)
        {
            player = animator.gameObject.GetComponent<Player>();
            _playerCamera = player.transform.GetChild(0).gameObject.GetComponent<Camera>();
            objectHeld = animator.gameObject.GetComponent<Grabber>().GetHeldObject();
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (player != null)
        {
            if (animator != null)
            {
                Vector3 throwPos = animator.gameObject.GetComponent<Grabber>()._objectHeldPos.position;

                Vector3 mouseScreenPos = Input.mousePosition;
                mouseScreenPos.z = 10;
                Vector2 mousePos = _playerCamera.ScreenToWorldPoint(mouseScreenPos);
                float clampYMin = player.transform.position.y - clampOffset;
                float clampYMax = player.transform.position.y + clampOffset;
                float clampedMouseY = Mathf.Clamp(mousePos.y, clampYMin, clampYMax);
                Vector2 dir = new Vector2(mousePos.x, clampedMouseY) - new Vector2(throwPos.x, throwPos.y);

                if (player.GetIsLeft())
                {
                    directionX = -10;
                }
                else
                {
                    directionX = 10;
                }
                if (objectHeld)
                {
                    objectHeld.GetComponent<Rigidbody2D>().velocity = new Vector2(directionX * LaunchingForce, dir.y * LaunchingForce);
                    objectHeld.GetComponent<Rigidbody2D>().gravityScale = 1;
                    objectHeld.GetComponent<CapsuleCollider2D>().enabled = false;

                    animator.SetBool("ObjectHeld", false);
                    CarryObject carryObject = objectHeld.GetComponent<CarryObject>();
                    if (carryObject != null)
                    {
                        carryObject.SetHoldingObject(animator.gameObject);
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
                        carryObject.SetObjectHeld(false);
                        carryObject.SetHoldingObject(null);
                        objectHeld.GetComponent<Grabber>().SetHeldObject(null);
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
