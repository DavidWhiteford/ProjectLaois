using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimationEventHandler : MonoBehaviour
{
    public event Action OnFinihed;

    AttackComponent attackComponent;

    private void Start()
    {
        attackComponent = gameObject.transform.parent.gameObject.transform.parent.gameObject.GetComponent<AttackComponent>();
    }

    public void AnimationFinishedTrigger()
    {
        OnFinihed?.Invoke();
    }

    public void SetCanDoAttackDamage()
    {
        attackComponent.CanDoAttackDamage();
    }

    public void SetCantDoAttackDamage()
    {
        attackComponent.CantDoAttackDamage();
    }
}

