using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GlobalHelpers;

public class BaseAttackData : MonoBehaviour
{
    public float _maxAttackDamage;
    public float _minAttackDamage;
    public float _attackRange;
    public float _meleeAttackRange;
    public bool _isProjectileAttack;
    public bool _canDefend;
    public bool _canAttack;
    public bool _canDamage;
    public float _countDownLength;
    public float _countdownRate;

    public string _attackTypeTag;

    public bool GetCanDefend()
    {
        return _canDefend;
    }

    public float GetAttackRandomDamage()
    {
        return Random.Range(_minAttackDamage, _maxAttackDamage);
    }

    public float GetAttackMaxDamage()
    {
        return _maxAttackDamage;
    }

    public float GetAttackMinDamage()
    {
        return _minAttackDamage;
    }

    public virtual CountDown GetAttackCountDown()
    {
        return null;
    }

    public virtual void DamageStates(PlayerLootLevel lootLevel)
    {
    }
}
