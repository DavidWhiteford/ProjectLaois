using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class ArmourController : MonoBehaviour
{
    //public event Action OnExit;

    //public event Action OnEnter;
    //[field: SerializeField] public ArmourDataSO Data { get; private set; }

    //private AnimationEventHandler _animationEventHandler;

    //private Animator animator;
    //public GameObject BaseGameObject { get; private set; }

    //public GlobalHelpers.PlayerState PlayerState { get; private set; }
    
    //public AnimationEventHandler GetAnimationEventHandler()
    //{
    //    return _animationEventHandler;
    //}

    //public void SetPlayerState(GlobalHelpers.PlayerState playerState)
    //{
    //    PlayerState = playerState;
    //}
  
    //public void SetArmourDataSO(ArmourDataSO armourDataSO)
    //{
    //    Data = armourDataSO;
    //}

    //public void Enter()
    //{
    //    animator.runtimeAnimatorController = Data.AnimatorController;

    //    switch(PlayerState)
    //    {
    //        case GlobalHelpers.PlayerState.Move:
    //            animator.SetBool("Moving", true);
    //            break;
    //        case GlobalHelpers.PlayerState.Defend:
    //            animator.SetBool("Defend", true);
    //            break;
    //        case GlobalHelpers.PlayerState.Attack:
    //            animator.SetBool("Attack", true);
    //            break;
    //        case GlobalHelpers.PlayerState.Jump:
    //            animator.SetBool("Jump", true);
    //            break;
    //        case GlobalHelpers.PlayerState.Idle:
    //            animator.SetBool("Idle", true);
    //            break;
    //    }

    //    OnEnter?.Invoke();
    //}

    //// Start is called before the first frame update
    //void Awake()
    //{
    //    BaseGameObject = transform.Find("Base").gameObject;
    //    animator = BaseGameObject.GetComponent<Animator>();

    //    _animationEventHandler = BaseGameObject.GetComponent<AnimationEventHandler>();
    //}

    //private void OnEnable()
    //{
    //    _animationEventHandler.OnFinihed += Exit;
    //}

    //private void OnDisable()
    //{
    //    _animationEventHandler.OnFinihed -= Exit;
    //}

    //private void Exit()
    //{
    //    animator.SetBool("Moving", false);
    //    animator.SetBool("Defend", false);
    //    animator.SetBool("Attack", false);
    //    animator.SetBool("Jump", false);
    //    animator.SetBool("Idle", false);
    //    OnExit?.Invoke();
    //}
}
