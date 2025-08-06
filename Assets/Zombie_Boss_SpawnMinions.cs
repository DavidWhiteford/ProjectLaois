using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Zombie_Boss_SpawnMinions : StateMachineBehaviour
{
    [SerializeField] List<Vector3> enemySpawnPositions = new List<Vector3>();
    [SerializeField] GameObject enemyGameObjectToSpawn = null;

    Rigidbody2D rigidbody2D;
    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        rigidbody2D = animator.GetComponent<Rigidbody2D>();

        if (enemyGameObjectToSpawn != null)
        { 
            foreach(Vector3 spawnPos in enemySpawnPositions)
            {
                Instantiate(enemyGameObjectToSpawn, spawnPos, Quaternion.identity);
            }

            rigidbody2D.velocity = Vector2.zero;
            animator.SetBool("Idle", true);
        }
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    //override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    //{

    //}

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger("SpawnEnemies");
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
