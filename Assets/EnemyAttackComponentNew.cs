using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAttackComponentNew : MonoBehaviour
{
    [System.Serializable]
    public class Attack
    {
        public GlobalHelpers.AttackTypes _attackTypeTag;
        public int priority;
        public float cooldown;
        public float _attackRange;
        public bool _canAttack;
        public bool _isAttacking;
        public float cooldownTimer;

        public int GetAttackPriority() => priority;
        public void IncreasePriority() => priority++;
        public void SetCanAttack(bool value) => _canAttack = value;
        public void SetIsAttacking(bool value) => _isAttacking = value;
        public AttackCooldown GetAttackCountDown() => new AttackCooldown(cooldown);

        public void DamageStates(int enemylootLevel, bool enraged)
        {
            // Implementation for DamageStates
        }
    }

    public class AttackCooldown
    {
        private float cooldownTime;
        private float lastAttackTime;

        public AttackCooldown(float cooldown)
        {
            cooldownTime = cooldown;
            lastAttackTime = -cooldown;
        }

        public bool DoAttackCooldown(bool updateLastAttack = false)
        {
            if (Time.time >= lastAttackTime + cooldownTime)
            {
                if (updateLastAttack) lastAttackTime = Time.time;
                return true;
            }
            return false;
        }
    }

    public List<Attack> attacks;
    public float delayBetweenAttacks = 1f;
    private bool canDoAttack = true;
    private Animator _animator;
    private GameObject player;
    private Attack meleeAttackData;

    void Start()
    {
        // Initialize cooldown timers to 0
        foreach (var attack in attacks)
        {
            attack.cooldownTimer = 0;
        }

        // Start the attack loop
        StartCoroutine(AttackLoop());
    }

    IEnumerator AttackLoop()
    {
        while (true)
        {
            if (canDoAttack)
            {
                ExecuteAttackLogic();
            }
            yield return new WaitForSeconds(delayBetweenAttacks);
        }
    }

    void ExecuteAttackLogic()
    {
        if (_animator)
        {
            if (_animator.GetBool("Enraged"))
            {
                foreach (Attack attackData in attacks)
                {
                    if (attackData._attackTypeTag != GlobalHelpers.AttackTypes.Melee || attackData._attackTypeTag != GlobalHelpers.AttackTypes.SpawnEnemies)
                    {
                        attackData.DamageStates(1, _animator.GetBool("Enraged"));
                    }
                }
            }
        }

        if (canDoAttack)
        {
            Attack attackData = SelectAttack();
            if (attackData != null)
            {
                float distance = Vector2.Distance(player.transform.position, GetComponent<Rigidbody2D>().transform.position);
                if (distance <= attackData._attackRange)
                {
                    PerformAttack(attackData);
                }
            }
        }

        UpdateCooldowns();
    }

    Attack SelectAttack()
    {
        List<Attack> availableAttacks = new List<Attack>();
        foreach (var attack in attacks)
        {
            if (attack.cooldownTimer <= 0)
            {
                availableAttacks.Add(attack);
            }
        }

        if (availableAttacks.Count == 0)
        {
            return null;
        }

        int totalPriority = 0;
        foreach (var attack in availableAttacks)
        {
            totalPriority += attack.priority;
        }

        int randomValue = Random.Range(0, totalPriority);
        int cumulativePriority = 0;

        foreach (var attack in availableAttacks)
        {
            cumulativePriority += attack.priority;
            if (randomValue < cumulativePriority)
            {
                return attack;
            }
        }

        return null;
    }

    void PerformAttack(Attack attackData)
    {
        switch (attackData._attackTypeTag)
        {
            case GlobalHelpers.AttackTypes.SpawnEnemies:
                if (_animator.GetBool("IsEnraged"))
                {
                    _animator.SetTrigger("SpawnEnemies");
                }
                break;
            case GlobalHelpers.AttackTypes.Roar:
                _animator.SetTrigger("Roar");
                break;
            case GlobalHelpers.AttackTypes.Sword:
                _animator.SetTrigger("Attack");
                break;
            case GlobalHelpers.AttackTypes.HeavySword:
                _animator.SetTrigger("HeavyAttack");
                break;
            case GlobalHelpers.AttackTypes.QuickAttack:
                _animator.SetTrigger("QuickAttack");
                break;
            case GlobalHelpers.AttackTypes.ChargeAttack:
                _animator.SetTrigger("ChargeAttack");
                break;
            case GlobalHelpers.AttackTypes.Projectile:
                _animator.SetTrigger("RangedAttack");
                break;
            case GlobalHelpers.AttackTypes.LaserEye:
                _animator.SetTrigger("RangedAttack");
                break;
            case GlobalHelpers.AttackTypes.ArrowTrap:
                //ShootArrowStraight();
                break;
        }

        attackData.SetCanAttack(false);
        attackData.SetIsAttacking(true);
        attackData.IncreasePriority();
        canDoAttack = false;
    }

    void UpdateCooldowns()
    {
        if (!canDoAttack)
        {
            if (meleeAttackData.GetAttackCountDown().DoAttackCooldown(true))
            {
                canDoAttack = true;
            }
        }

        foreach (var attack in attacks)
        {
            if (!attack._canAttack)
            {
                if (attack.GetAttackCountDown().DoAttackCooldown(true))
                {
                    attack.SetCanAttack(true);
                }
            }
        }
    }
}
