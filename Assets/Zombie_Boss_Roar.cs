using System.Collections;
using System.Collections.Generic;
using Laois;
using UnityEngine;

public class Zombie_Boss_Roar : StateMachineBehaviour
{
    GameObject playerGameObject;
    Rigidbody2D rigidbody2D;
    public bool damageComplete;

    // OnStateEnter is called when a transition starts and the state machine starts to evaluate this state
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        playerGameObject = GameReferences.GameReferencesInstance.Player;
        rigidbody2D = animator.GetComponent<Rigidbody2D>();
        damageComplete = false;
    }

    // OnStateUpdate is called on each Update frame between OnStateEnter and OnStateExit callbacks
    override public void OnStateUpdate(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if(playerGameObject != null)
        {
            HealthComponent healthComponent = playerGameObject.GetComponent<HealthComponent>();
            Player player = playerGameObject.GetComponent<Player>();
            EnemyAttackComponent enemyAttackComponent = animator.GetComponent<EnemyAttackComponent>();

            if(player != null)
            {
                player.AddToStatusEffect(new GlobalHelpers.SlowDownStatusEffectOnObject(15, 2, false, GlobalHelpers.StatusEffects.SlowDown),
                    GlobalHelpers.StatusEffects.SlowDown);
            }

            float roarDamage = enemyAttackComponent.GetAttackWithTag(GlobalHelpers.AttackTypes.Roar).GetAttackRandomDamage();
            float damageRange = enemyAttackComponent.GetAttackWithTag(GlobalHelpers.AttackTypes.Roar).GetAttackRange() / 2;

            if (Vector2.Distance(playerGameObject.transform.position, rigidbody2D.position) >= damageRange)
            {
                if (healthComponent != null)
                {
                    if (!damageComplete)
                    {
                        healthComponent.DoDamageToHealth(roarDamage);
                        damageComplete = true;
                    }
                }
            }
        }
    }

    // OnStateExit is called when a transition ends and the state machine finishes evaluating this state
    override public void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        animator.ResetTrigger("Roar");
        animator.gameObject.GetComponent<EnemyAttackComponent>().GetAttackWithTag(GlobalHelpers.AttackTypes.Roar).SetIsAttacking(false);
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
