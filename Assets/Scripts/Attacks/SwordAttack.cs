using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GlobalHelpers;

public class SwordAttack : BaseAttackData
{
    CountDown attackCountDown = null;

    public SwordAttack(float t_attackRange, float t_meleeAttackRange,
        float countDownLength, float countdownRate,
        bool t_canAttack, bool t_canDamage,
        string t_attackTypeTag)
    {
        _maxAttackDamage = 0;
        _minAttackDamage = 0;
        _attackRange = t_attackRange;
        _meleeAttackRange = t_meleeAttackRange;
        _canAttack = t_canAttack;
        _attackTypeTag = t_attackTypeTag;
        _countDownLength = countDownLength;
        _countdownRate = countdownRate;
        _canDamage = t_canDamage;

        attackCountDown = new CountDown(countDownLength);
    }

    public override CountDown GetAttackCountDown()
    {
        return attackCountDown;
    }

    public override void DamageStates(PlayerLootLevel lootLevel)
    {
        switch (lootLevel)
        {
            case PlayerLootLevel.Lvl1:
                _maxAttackDamage = Random.Range(10, 15);
                _minAttackDamage = 6;
                break;
            case PlayerLootLevel.Lvl2:
                _maxAttackDamage = Random.Range(15, 35);
                _minAttackDamage = 16;
                break;
            case PlayerLootLevel.Lvl3:
                _maxAttackDamage = Random.Range(35, 50);
                _minAttackDamage = 36;
                break;
            case PlayerLootLevel.Lvl4:
                _maxAttackDamage = Random.Range(50, 65);
                _minAttackDamage = 51;
                break;
            case PlayerLootLevel.Lvl5:
                _maxAttackDamage = Random.Range(65, 80);
                _minAttackDamage = 66;
                break;
        }
    }

}
