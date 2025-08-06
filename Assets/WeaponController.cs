using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GlobalHelpers;

public class WeaponController : MonoBehaviour
{
    [field: SerializeField] public WeaponDataSO Data { get; private set; }

    public event Action OnExit;

    public event Action OnEnter;

    private AnimationEventHandler _animationEventHandler;

    private Animator animator;
    public GameObject BaseGameObject { get; private set; }
 
    public int CurrentAttackCounter { get => currentAttackCounter; private set { currentAttackCounter = value >= Data.NumberOfAttacks ? 0: value; } }

    public float AttackCounterResetCooldown { get; private set; }

    public int currentAttackCounter;

    public GlobalHelpers.PlayerState PlayerState { get; private set; }

    Timer timer;

    public void SetAnimatorIdleState(bool val)
    {
        animator.SetBool("Idle", val);
    }

    public AnimationEventHandler GetAnimationEventHandler()
    {
        return _animationEventHandler;
    }

    public void SetWeaponDataSO(WeaponDataSO weaponDataSO)
    {
        Data = weaponDataSO;
    }

    public void SetPlayerState(GlobalHelpers.PlayerState playerState)
    {
        PlayerState = playerState;
    }

    public void SetAttackCounterResetCooldown(float AttackCounterResetCooldown)
    {
        this.AttackCounterResetCooldown = AttackCounterResetCooldown;
    }

    public void Enter()
    {
        animator.runtimeAnimatorController = Data.animatorController;

        switch (PlayerState)
        {
            case GlobalHelpers.PlayerState.Move:
                animator.SetBool("Moving", true);
                break;
            case GlobalHelpers.PlayerState.Defend:
                animator.SetBool("Defend", true);
                break;
            case GlobalHelpers.PlayerState.Attack:
                animator.SetBool("Active", true);
                //animator.SetInteger("Counter", CurrentAttackCounter);
                //timer.StopTimer();
                break;
            case GlobalHelpers.PlayerState.Jump:
                animator.SetBool("Jump", true);
                break;
            case GlobalHelpers.PlayerState.Idle:
                animator.SetBool("Idle", true);
                break;
        }

        OnEnter?.Invoke();
    }

    // Start is called before the first frame update
    void Awake()
    {
        BaseGameObject = transform.Find("Base").gameObject;
        animator = BaseGameObject.GetComponent<Animator>();

        _animationEventHandler = BaseGameObject.GetComponent<AnimationEventHandler>();
        timer = new Timer(AttackCounterResetCooldown);
    }

    private void ResetAttackCounter() => CurrentAttackCounter = 0;

    private void OnEnable()
    {
        _animationEventHandler.OnFinihed += Exit;
        timer.OnTimerDone += ResetAttackCounter;
    }

    private void OnDisable()
    {
        _animationEventHandler.OnFinihed -= Exit;
        timer.OnTimerDone -= ResetAttackCounter;
    }

    private void Exit()
    {
        animator.SetBool("Moving", false);
        animator.SetBool("Defend", false);
        animator.SetBool("Jump", false);
        animator.SetBool("Active", false);
        animator.SetBool("Idle", false);
        //CurrentAttackCounter++;
        //timer.StartTimer();
        OnExit?.Invoke();
    }
}

