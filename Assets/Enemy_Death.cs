using UnityEngine;

public class Enemy_Death : StateMachineBehaviour
{
    EnemyAttackComponent enemyAttackComponent;
    Camera playerCam;

    public float additionalWidth = 0.0f;
    bool inCam = true;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();
        playerCam = GameObject.FindGameObjectWithTag("PlayerCam").gameObject.GetComponent<Camera>();
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{
    //    
    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.enabled = false;

        float cameraHeight = 2f * playerCam.orthographicSize;
        float cameraWidth = cameraHeight * playerCam.aspect;

        // Calculate the camera bounds including the additional width
        float leftBound = playerCam.transform.position.x - (cameraWidth / 2) - additionalWidth;
        float rightBound = playerCam.transform.position.x + (cameraWidth / 2) + additionalWidth;
        float bottomBound = playerCam.transform.position.y - (cameraHeight / 2);
        float topBound = playerCam.transform.position.y + (cameraHeight / 2);

        // Get the position of the object
        Vector3 objectPosition = animator.transform.position;

        // Check if the object is within the bounds
        if (objectPosition.x >= leftBound && objectPosition.x <= rightBound &&
            objectPosition.y >= bottomBound && objectPosition.y <= topBound)
        {
            inCam = true;
        }
        else
        {
            inCam = false;
        }


        if (enemyAttackComponent != null)
        {
            if(!enemyAttackComponent.IsBoss())
            {
                if (playerCam != null)
                {
                    if (!inCam)
                    {
                        Destroy(animator.gameObject);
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
