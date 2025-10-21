using System.Collections.Generic;
using Laois;
using UnityEngine;
using static GlobalHelpers;

public class EnemyAttackComponent : MonoBehaviour
{
    [SerializeField] EnemyDataSO EnemyDataSO;

    GlobalHelpers.EnemyRangeVals enemyRangeValues = new GlobalHelpers.EnemyRangeVals(10, 2);

    LevelAndStatesController enemyLootController = null;

    public List<GameObject> arrows = new List<GameObject>();
    public List<GlobalHelpers.AttackData> attacks = new List<GlobalHelpers.AttackData>();
    [SerializeField] GlobalHelpers.ElementalEffects elementalEffect = GlobalHelpers.ElementalEffects.None;
    GlobalHelpers.AttackData meleeAttackData = null;


    GameObject _arrow;

    float _healthDamage = 5.0f;

    public Transform _currentAttackLeftPos;
    public Transform _currentAttackDir;

    public Vector3 firePos = new Vector3(0, 0, 0);
    public Vector3 attackOffset = new Vector3(0, 0, 0);

    public bool canDoAttack = true;
    bool canDoAttackDamage = false;
    bool laserShot = false;

    [SerializeField] bool isDefence = false;

    EnemyController _currentZombieController = null;
    SkeletonController _currentSkeletonController = null;

    [SerializeField] Animator _animator;
    [SerializeField] LineRenderer laserLine;

    GameObject gameModeGameobject;
    ElementalEffects elementalEffects;

    [SerializeField] float LaunchingForce;
    

    public float directionX;

    public int clampOffset = 4;

    CountDown canDoAttackCountDown = null;


    //new variables for refactor
    public float delayBetweenAttacks = 1f;
    private bool isAttacking = false;

    private bool preventAttackFromHappening = false;

    public EnemyType enemyType = EnemyType.none;

    public EnemyType GetEnemyType()
    {
        return enemyType;
    }

    // Start is called before the first frame update
    void Start()
    {
        enemyLootController = GetComponent<LevelAndStatesController>();

        if (_animator == null)
        {
            _animator = GetComponent<Animator>();
        }
        gameModeGameobject = GameObject.FindGameObjectWithTag("GameController");
        elementalEffects = gameModeGameobject.GetComponent<Gamemode>().GetElementalEffects();
        canDoAttackCountDown = new CountDown(10.0f);
        SetAttackDataForEnemyType();
        SetArrowImageBasedOnType();
    }

    public bool IsBoss()
    {
        if (enemyType != GlobalHelpers.EnemyType.zombieBoss || enemyType != GlobalHelpers.EnemyType.fireSkeletonBoss
            || enemyType != GlobalHelpers.EnemyType.flyingBoss || enemyType != GlobalHelpers.EnemyType.skeletonBoss
            || enemyType != GlobalHelpers.EnemyType.dragonBoss || enemyType != GlobalHelpers.EnemyType.mushroomBoss)
        {
            return true;
        }
        return false;
    }

    public void ClearMultiArrowList()
    {
        arrows.Clear();
    }

    public void DestroyMuliArrowsInList()
    {
        foreach (var arrow in arrows)
        {
            Destroy(arrow);
        }
    }

    public void SetCanPreventAttack(bool canPreventAttack)
    {
        preventAttackFromHappening = canPreventAttack;
    }


    public GlobalHelpers.EnemyRangeVals GetEnemyRangeValues()
    {
        return enemyRangeValues;
    }

    public LineRenderer GetLaserLineRenderer()
    {
        return laserLine;
    }

    void SetLaserShot()
    {
        laserShot = true;
    }

    void SetLaserNotShot()
    {
        laserShot = false;
    }

    void SetArrowImageBasedOnType()
    {
        switch (elementalEffect)
        {
            case GlobalHelpers.ElementalEffects.None:
                _arrow = Assets.Instance.arrowBasic;
                break;
            case GlobalHelpers.ElementalEffects.Fire:
                _arrow = Assets.Instance.arrowFire;
                break;
            case GlobalHelpers.ElementalEffects.Stone:
                _arrow = Assets.Instance.arrowStone;
                break;
            case GlobalHelpers.ElementalEffects.Water:
                _arrow = Assets.Instance.arrowWater;
                break;
            case GlobalHelpers.ElementalEffects.Air:
                _arrow = Assets.Instance.arrowAir;
                break;
        }
    }
    void SetAttackDataForEnemyType()
    {
        //attacks.Add(new GlobalHelpers.AttackData(
        // EnemyDataSO._maxDamageVal, EnemyDataSO._minDamageVal,
        // EnemyDataSO._weaponAttackRange, EnemyDataSO._weaponMeleeAttackRange,
        // EnemyDataSO._isProjectileAttack, EnemyDataSO._canDefend, EnemyDataSO._canAttack,
        // EnemyDataSO._canDamage, EnemyDataSO._isAttacking, EnemyDataSO._isExplosive,
        // EnemyDataSO._countDownLength, EnemyDataSO._attackKnockback, EnemyDataSO._projectileCount,
        // EnemyDataSO._range, EnemyDataSO._itemFireRateVal,
        // EnemyDataSO.attackTypes, EnemyDataSO._shootSpeed, EnemyDataSO._attackSpeed));

        //switch(EnemyDataSO.enemyType)

        switch (enemyType)
        {
            case EnemyType.zombie:
                _currentZombieController = GetComponent<ZombieController>();
                canDoAttackCountDown = new CountDown(7.0f);
                attacks.Add(new GlobalHelpers.AttackData(10, 6, 3, 1, false, false, true, true, false, false, 12, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Sword, 2, 0));
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2,0 );
                break;
            case EnemyType.zombieBoss:
                _currentZombieController = GetComponent<ZombieBossController>();
                canDoAttackCountDown = new CountDown(10.0f);
                attacks.Add(new GlobalHelpers.AttackData(15, 15, 3, 1, false, false, true, true, false, false, 12, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Sword, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(20, 15, 3, 1, false, false, false, false, false, false, 15, 4, 3, 3, 3, GlobalHelpers.AttackTypes.QuickAttack, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(30, 15, 3, 1, false, false, true, true, false, false, 20, 10, 0, 0, 0, GlobalHelpers.AttackTypes.HeavySword, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(5, 2, 10, 1, false, false, true, true, false, false, 50, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Roar, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(3, 1, 12, 1, false, false, true, true, false, false, 100, 6, 0, 0, 0, GlobalHelpers.AttackTypes.SpawnEnemies, 2, 0));
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                break;
            case EnemyType.skeleton:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentSkeletonController = GetComponent<SkeletonController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                attacks.Add(new GlobalHelpers.AttackData(15, 8, 10, 0, true, false, true, true, false, false, 3, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Projectile, 2, 0));
                break;
            case EnemyType.iceGolem:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentSkeletonController = GetComponent<SkeletonController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                attacks.Add(new GlobalHelpers.AttackData(15, 8, 10, 0, true, false, true, true, false, false, 3, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Projectile, 2, 0));
                break;
            case EnemyType.beetle:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentZombieController = GetComponent<EnemySimpleController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                break;
            case EnemyType.spiker:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentZombieController = GetComponent<EnemySimpleController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                break;
            case EnemyType.slim:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentZombieController = GetComponent<EnemySimpleController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                break;
            case EnemyType.ice:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentZombieController = GetComponent<EnemySimpleController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                break;
            case EnemyType.flying:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentZombieController = GetComponent<EnemySimpleController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                attacks.Add(new GlobalHelpers.AttackData(20, 15, 8, 1, false, false, true, true, false, false, 10, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Sword, 2, 0));
                break;
            case EnemyType.flyingEye:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentZombieController = GetComponent<EnemySimpleController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                attacks.Add(new GlobalHelpers.AttackData(15, 10, 1, 10, false, false, true, true, false, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Sword, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(20, 15, 10, 1, false, false, true, true, false, false, 20, 6, 0, 0, 0, GlobalHelpers.AttackTypes.HeavySword, 2, 0));
                break;
            case EnemyType.flyingBoss:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentZombieController = GetComponent<EnemySimpleController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                attacks.Add(new GlobalHelpers.AttackData(20, 10, 1, 1, false, false, true, true, false, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Sword, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(30, 18, 10, 1, false, false, true, true, false, false, 30, 6, 0, 0, 0, GlobalHelpers.AttackTypes.HeavySword, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(40, 20, 10, 1, false, false, true, true, false, false, 50, 6, 0, 0, 0, GlobalHelpers.AttackTypes.LaserEye, 2, 0));
                break;
            case EnemyType.dragonBoss:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentZombieController = GetComponent<EnemySimpleController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                attacks.Add(new GlobalHelpers.AttackData(15, 10, 1, 1, false, false, true, true, false, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Sword, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(20, 15, 10, 1, false, false, true, true, false, false, 20, 6, 0, 0, 0, GlobalHelpers.AttackTypes.HeavySword, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(30, 15, 10, 1, false, false, true, true, false, false, 50, 6, 0, 0, 0, GlobalHelpers.AttackTypes.FlameThrower, 2, 0));
                break;
            case EnemyType.mushroomBoss:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentZombieController = GetComponent<ZombieBossController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                attacks.Add(new GlobalHelpers.AttackData(15, 10, 3, 1, false, false, true, true, false, false, 12, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Sword, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(20, 15, 3, 1, false, false, true, true, false, false, 15, 4, 0, 0, 0, GlobalHelpers.AttackTypes.QuickAttack, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(30, 15, 3, 1, false, false, true, true, false, false, 20, 10, 0, 0, 0, GlobalHelpers.AttackTypes.HeavySword, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(5, 2, 10, 1, false, false, true, true, false, false, 50, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Roar, 2, 0));
                break;
            case EnemyType.fireSkeletonBoss:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentSkeletonController = GetComponent<SkeletonController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                attacks.Add(new GlobalHelpers.AttackData(15, 8, 10, 0, true, false, true, true, false, false, 3, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Projectile, 2, 0));
                break;
            case EnemyType.skeletonBoss:
                canDoAttackCountDown = new CountDown(3.0f);
                _currentSkeletonController = GetComponent<SkeletonController>();
                meleeAttackData = new GlobalHelpers.AttackData(20, 8, 0, 1, true, false, true, true, true, false, 5, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Melee, 2, 0);
                attacks.Add(new GlobalHelpers.AttackData(30, 8, 10, 0, true, false, true, true, false, false, 3, 6, 0, 0, 0, GlobalHelpers.AttackTypes.Projectile, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(30, 8, 10, 0, true, false, true, true, false, false, 3, 6, 0, 0, 0, GlobalHelpers.AttackTypes.MultipleArrow, 2, 0));
                attacks.Add(new GlobalHelpers.AttackData(30, 8, 10, 0, true, false, true, true, false, false, 3, 6, 0, 0, 0, GlobalHelpers.AttackTypes.HeavySword, 2, 0));
                break;
        }

        foreach (GlobalHelpers.AttackData attackData in attacks)
        {
            if (attackData._attackTypeTag != GlobalHelpers.AttackTypes.Melee || attackData._attackTypeTag != GlobalHelpers.AttackTypes.SpawnEnemies)
            {
                attackData.DamageStates(enemyLootController.GetLootLevel(), _animator.GetBool("Enraged"));
            }
        }
    }

    public void SetElementalEffectActiveOnPlayer()
    {
        if (elementalEffects != null)
        {
            if (elementalEffect != GlobalHelpers.ElementalEffects.None)
            {
                elementalEffects.ActiveEffectOnObject(GameReferences.GameReferencesInstance.Player, true, elementalEffect);
            }
        }
    }


    public GlobalHelpers.AttackData GetAttackWithTag(GlobalHelpers.AttackTypes attackType)
    {
        foreach (GlobalHelpers.AttackData attackData in attacks)
        {
            if (attackData._attackTypeTag == attackType)
            {
                return attackData;
            }
        }
        return null;
    }

    public bool GetCAnDoAttackDamage()
    {
        return canDoAttackDamage;
    }

    public void SetCanDoAttackDamage()
    {
        canDoAttackDamage = true;
    }

    public void SetCantDoAttackDamage()
    {
        canDoAttackDamage = false;
    }

    public bool GetIsDefence()
    {
        return isDefence;
    }

    public void SetIsDefence(bool t_isDefence)
    {
        isDefence = t_isDefence;
    }


    GlobalHelpers.AttackData SelectAttack()
    {
        List<GlobalHelpers.AttackData> availableAttacks = new List<GlobalHelpers.AttackData>();
        foreach (var attack in attacks)
        {
            if (attack.GetAttackCountDown()._currentCountDownTime <= 0)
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
            totalPriority += attack._attackPriority;
        }

        int randomValue = Random.Range(0, totalPriority);
        int cumulativePriority = 0;

        foreach (var attack in availableAttacks)
        {
            cumulativePriority += attack._attackPriority;
            if (randomValue < cumulativePriority)
            {
                return attack;
            }
        }

        return null;
    }

    void ChangeAttackDamage()
    {
        if (_animator)
        {
            if (_animator.GetBool("Enraged"))
            {
                foreach (GlobalHelpers.AttackData attackData in attacks)
                {
                    if (attackData._attackTypeTag != GlobalHelpers.AttackTypes.Melee || attackData._attackTypeTag != GlobalHelpers.AttackTypes.SpawnEnemies)
                    {
                        attackData.DamageStates(enemyLootController.GetLootLevel(), _animator.GetBool("Enraged"));
                    }
                }
            }
        }
    }

    void AttackController()
    {
        ChangeAttackDamage();

        if (canDoAttack && !preventAttackFromHappening)
        {
            if (attacks.Count > 0)
            {
                if (!_animator.GetBool("IsBeingKnockedBack") && !_animator.GetBool("IsDead") && !_animator.GetBool("IsStuck"))
                {
                    GlobalHelpers.AttackData randomAttackData = attacks[Random.Range(0, attacks.Count)];
                    GlobalHelpers.AttackData attackData = null;

                    int lowestPriority = int.MaxValue;

                    foreach (var attack in attacks)
                    {
                        if (attack.GetAttackPriority() < lowestPriority)
                        {
                            lowestPriority = attack.GetAttackPriority();
                            attackData = attack;
                        }
                    }

                    bool isInRange = false;
                    float distance = Vector2.Distance(GameReferences.GameReferencesInstance.Player.transform.position,
                        GetComponent<Rigidbody2D>().transform.position);

                    if (attackData != null)
                    {
                        if (attackData._canAttack)
                        {
                            if (distance <= attackData._attackRange)
                            {
                                isInRange = true;
                            }
                            if (isInRange)
                            {
                                switch (attackData._attackTypeTag)
                                {
                                    case GlobalHelpers.AttackTypes.SpawnEnemies:
                                        if (attackData._canAttack)
                                        {
                                            if (_animator.GetBool("IsEnraged"))
                                            {
                                                _animator.SetTrigger("SpawnEnemies");
                                            }
                                        }
                                        break;
                                    case GlobalHelpers.AttackTypes.Roar:
                                        if (attackData._canAttack)
                                        {
                                            _animator.SetTrigger("Roar");
                                        }
                                        break;
                                    case GlobalHelpers.AttackTypes.Sword:
                                        if (attackData._canAttack)
                                        {
                                            _animator.SetTrigger("Attack");
                                        }
                                        break;
                                    case GlobalHelpers.AttackTypes.HeavySword:
                                        if (attackData._canAttack)
                                        {
                                            _animator.SetTrigger("HeavyAttack");
                                        }
                                        break;
                                    case GlobalHelpers.AttackTypes.QuickAttack:
                                        if (attackData._canAttack)
                                        {
                                            _animator.SetTrigger("QuickAttack");
                                        }
                                        break;
                                    case GlobalHelpers.AttackTypes.ChargeAttack:
                                        if (attackData._canAttack)
                                        {
                                            _animator.SetTrigger("ChargeAttack");
                                        }
                                        break;
                                    case GlobalHelpers.AttackTypes.Defence:
                                        break;
                                    case GlobalHelpers.AttackTypes.Projectile:
                                        if (attackData._canAttack)
                                        {
                                            _animator.SetTrigger("RangedAttack");
                                        }
                                        break;
                                    case GlobalHelpers.AttackTypes.LaserEye:
                                        if (attackData._canAttack)
                                        {
                                            _animator.SetTrigger("RangedAttack");
                                        }
                                        break;
                                    case GlobalHelpers.AttackTypes.MultipleArrow:
                                        if (attackData._canAttack)
                                        {
                                            _animator.SetTrigger("MultiArrow");
                                        }
                                        break;
                                    case GlobalHelpers.AttackTypes.ArrowTrap:
                                        ShootArrowStraight();
                                        break;
                                }

                                attackData.SetCanAttack(false);
                                attackData.SetIsAttacking(true);
                                attackData.IncreasePriority();
                                canDoAttack = false;
                            }
                        }
                    }
                }
            }
        }
    }

    private void Update()
    {
        AttackController();
        CloseRangeAttack(GameReferences.GameReferencesInstance.Player);
        DoAttackCoolDowns();
    }

    void DoAttackCoolDowns()
    {
        if (!canDoAttack)
        {
            if (canDoAttackCountDown.DoAttackCooldown(true))
            {
                canDoAttack = true;
            }
        }

        if (meleeAttackData.GetAttackCountDown().DoAttackCooldown(true))
        {
            meleeAttackData.SetCanAttack(true);
            meleeAttackData.SetIsAttacking(true);
        }

        if (attacks.Count > 0)
        {
            for (int i = 0; i < attacks.Count; i++)
            {
                if (!attacks[i]._canAttack)
                {
                    if (attacks[i].GetAttackCountDown().DoAttackCooldown(true))
                    {
                        attacks[i].SetCanAttack(true);
                    }
                }
            }
        }
    }


    public void SetCanAttack(bool t_canAttack, GlobalHelpers.AttackTypes t_attackTypes)
    {
        foreach (GlobalHelpers.AttackData attackData in attacks)
        {
            if (attackData._attackTypeTag == t_attackTypes)
            {
                attackData.SetCanAttack(t_canAttack);
            }
        }
    }

    public bool GetCanDoAttack()
    {
        return canDoAttack;
    }

    public bool GetCanAttack(GlobalHelpers.AttackTypes t_attackTypes)
    {
        foreach (GlobalHelpers.AttackData attackData in attacks)
        {
            if (attackData._attackTypeTag == t_attackTypes)
            {
                return attackData._canAttack;
            }
        }
        return false;
    }

    public void CloseRangeAttack(GameObject collidingObject)
    {
        if (Vector2.Distance(GameReferences.GameReferencesInstance.Player.transform.position, GetComponent<Rigidbody2D>().transform.position) >= meleeAttackData._meleeAttackRange)
        {
            return;
        }
        if (meleeAttackData._attackTypeTag == GlobalHelpers.AttackTypes.Melee)
        {
            if (meleeAttackData.GetIsAttacking())
            {
                if (!meleeAttackData._canDamage)
                {
                    return;
                }

                SetElementalEffectActiveOnPlayer();

                if (!GameReferences.GameReferencesInstance.Player.GetComponent<AttackComponent>().GetIsDefending())
                {
                    HealthComponent playerHealthComponent = GameReferences.GameReferencesInstance.Player.GetComponent<HealthComponent>();
                    if (playerHealthComponent != null)
                    {
                        if (playerHealthComponent.GetIsAlive())
                        {
                            meleeAttackData.SetCanAttack(false);
                            KnockPlayerBack(collidingObject, meleeAttackData);
                            GameReferences.GameReferencesInstance.Player.GetComponent<HealthComponent>().DoDamageToHealth(_healthDamage);
                            meleeAttackData.SetIsAttacking(false);
                        }
                    }
                }
            }
        }
    }

    public void DoAttack()
    {
        if (_currentZombieController == null || !canDoAttackDamage)
        {
            return;
        }
        foreach (GlobalHelpers.AttackData attackData in attacks)
        {
            if (attackData._attackTypeTag == GlobalHelpers.AttackTypes.Sword
                || attackData._attackTypeTag == GlobalHelpers.AttackTypes.HeavySword
                || attackData._attackTypeTag == GlobalHelpers.AttackTypes.QuickAttack)
            {
                if (attackData.GetIsAttacking())
                {
                    if (!attackData._canDamage )
                    {
                        return;
                    }

                    Vector3 pos = transform.position;
                    pos += transform.right * attackOffset.x;
                    pos += transform.up * attackOffset.y;

                    Collider2D[] enemyHitColliders = Physics2D.OverlapCircleAll(pos, attackData._attackRange, LayerMask.GetMask("Player"));
                    if (Assets.Instance._GAMESTATUS == GlobalHelpers.GAMESTATUS.DEBUG)
                    {
                        Vector3 debugAttackPos = pos;
                    }

                    foreach (Collider2D enemyHitCollider in enemyHitColliders)
                    {
                        if (enemyHitCollider.gameObject.tag == "Player")
                        {
                            SetElementalEffectActiveOnPlayer();

                            if (!enemyHitCollider.gameObject.GetComponent<AttackComponent>().GetIsDefending())
                            {
                                Player player = enemyHitCollider.gameObject.GetComponent<Player>();
                                if (player != null)
                                {
                                    player.SetKnockbackStarted(true);
                                    player.SetKnockBackVector(attackData._attackKnockback, attackData._attackKnockback);
                                    player.knockBackCount = player.knockBackTime;
                                    player.SetPlayerCanMover(false);
                                    if (enemyHitCollider.gameObject.transform.position.x <= transform.position.x)
                                    {
                                        player.knockBackFromRight = true;
                                    }
                                    if (enemyHitCollider.gameObject.transform.position.x >= transform.position.x)
                                    {
                                        player.knockBackFromRight = false;
                                    }
                                }

                                enemyHitCollider.gameObject.GetComponent<HealthComponent>().DoDamageToHealth
                                (
                                    attackData.GetAttackRandomDamage()
                                );
                                canDoAttackDamage = false;
                            }
                            else
                            {
                                AttackKnockback attackKnockback = GetComponent<AttackKnockback>();

                                if (attackKnockback != null)
                                {
                                  
                                }
                            }
                            attackData.SetCanDamage(false);
                            attackData.SetIsAttacking(false);
                        }
                    }
                }
            }
        }
    }

    void ShootArrow()
    {
        Transform playerTrans = GameReferences.GameReferencesInstance.Player.transform;
        Player player = playerTrans.gameObject.GetComponent<Player>();
        EnemySimpleAnimationController enemySimpleAnimationController = GetComponent<EnemySimpleAnimationController>();

        if (_currentSkeletonController == null)
        {
            return;
        }
        Vector2 bowPos = _currentAttackLeftPos.position;
        Vector2 playerPos = player.transform.position;

        Vector2 dir = new Vector2(playerPos.x, playerPos.y) - bowPos;
        GameObject arrowSpawned = Instantiate(_arrow, _currentAttackLeftPos.position, _currentAttackLeftPos.rotation);
        if (enemySimpleAnimationController != null)
        {
            if (enemySimpleAnimationController.GetIsLeft())
            {
                directionX = -10;
            }
            else
            {
                directionX = 10;
            }
        }

        Projectile arrowScript = arrowSpawned.GetComponent<Projectile>();
        arrowScript.SetArrowElementalEffect(elementalEffect);
        arrowScript.SetFiringObject(this.gameObject);
        foreach (GlobalHelpers.AttackData attack in attacks)
        {
            if (attack._attackTypeTag == GlobalHelpers.AttackTypes.Projectile)
            {
                arrowScript.SetAttackDamageData(attack);
            }
        }

        Physics2D.IgnoreCollision(arrowSpawned.GetComponent<BoxCollider2D>(), GetComponent<BoxCollider2D>());
        arrowSpawned.GetComponent<Rigidbody2D>().velocity = new Vector2(directionX * LaunchingForce, dir.y * LaunchingForce);
    }

    public void ShootLaser()
    {
        Transform playerTrans = GameReferences.GameReferencesInstance.Player.transform;
        Player player = playerTrans.gameObject.GetComponent<Player>();
        SkeletonController skeletonController = GetComponent<SkeletonController>();

        Vector2 attackPos = _currentAttackLeftPos.position;
        Vector2 playerPos = player.transform.position;

        Vector2 dir = new Vector2(playerPos.x, playerPos.y) - attackPos;
        GameObject arrowSpawned = Instantiate(Assets.Instance.laserProjectileBasic, _currentAttackLeftPos.position, _currentAttackLeftPos.rotation);
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();

        //flip x is false then its facing left
        if (spriteRenderer.flipX == false)
        {
            directionX = -10;
        }
        else
        {
            directionX = 10;
        }

        Projectile arrowScript = arrowSpawned.GetComponent<Projectile>();
        arrowScript.SetArrowElementalEffect(elementalEffect);
        arrowScript.SetFiringObject(this.gameObject);
        arrowScript.SetAttackType(AttackTypes.LaserEye);
        foreach (GlobalHelpers.AttackData attack in attacks)
        {
            if (attack._attackTypeTag == GlobalHelpers.AttackTypes.LaserEye)
            {
                arrowScript.SetAttackDamageData(attack);
            }
        }
        arrowSpawned.GetComponent<Rigidbody2D>().velocity = new Vector2(directionX * LaunchingForce, dir.y * LaunchingForce);
    }

    public void ShootArrowStraight()
    {
        foreach (GlobalHelpers.AttackData attackData in attacks)
        {
            if (attackData._attackTypeTag == GlobalHelpers.AttackTypes.Sword)
            {

                if (!attackData._canAttack)
                {
                    return;
                }
                attackData.SetCanAttack(false);
            }
        }

        Vector2 bowPos = _currentAttackLeftPos.position;
        Vector2 firePos = _currentAttackDir.position;
        Vector2 dir = firePos - bowPos;

        GameObject arrowSpawned = Instantiate(_arrow, _currentAttackLeftPos.position, _currentAttackLeftPos.rotation);

        Projectile arrowScript = arrowSpawned.GetComponent<Projectile>();
        arrowScript.SetFiringObject(this.gameObject);
        Physics2D.IgnoreCollision(arrowSpawned.GetComponent<BoxCollider2D>(), GetComponent<BoxCollider2D>());
        arrowSpawned.GetComponent<Rigidbody2D>().velocity = dir * LaunchingForce;
    }

    public bool SpawnMultiArrow()
    {
        if (canDoAttackDamage)
        {
            float radius = 5f;
            int numberOfRaycasts = 36;
            LayerMask layerMask = 9; // To specify which layers the raycasts should interact with

            Vector2 center = transform.position;

            for (int i = 0; i < numberOfRaycasts; i++)
            {
                float angle = i * Mathf.PI * 2 / numberOfRaycasts;
                Vector2 rayOrigin = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * radius + center;
                Vector2 direction = center - rayOrigin;

                bool spawnHalfArrows = false;
                Animator animator = GetComponent<Animator>();
                if (animator)
                {
                    if (!animator.GetBool("IsEnraged"))
                    {
                        spawnHalfArrows = true;
                    }
                }

                if (spawnHalfArrows)
                {
                    if (i % 2 == 0)
                    {
                        if (rayOrigin.y >= transform.position.y - 5)
                        {
                            SpawnArrows(rayOrigin, direction);
                        }
                    }
                }
                else
                {
                    if (rayOrigin.y >= transform.position.y - 5)
                    {
                        SpawnArrows(rayOrigin, direction);
                    }
                }


                if (arrows.Count >= numberOfRaycasts / 2)
                {
                    canDoAttackDamage = false;
                    return true;
                }

                // Visualize raycasts in the Scene view for debugging purposes
                Debug.DrawLine(rayOrigin, center, Color.yellow);
                Debug.Log("I VAl" + i);
            }
        }

        return false;
    }

    void SpawnArrows(Vector2 rayOrigin, Vector2 direction)
    {
        if (rayOrigin.y >= transform.position.y - 5)
        {
            // Instantiate the arrow at the rayOrigin
            GameObject arrow = Instantiate(Assets.Instance.arrowBasic, rayOrigin, Quaternion.identity);
            // Calculate the angle to rotate the arrow
            float angleDegrees = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

            // Rotate the arrow to face the direction of the raycast
            arrow.transform.rotation = Quaternion.Euler(0, 0, angleDegrees);
            arrow.GetComponent<SpriteRenderer>().flipX = false;
            arrow.GetComponent<Rigidbody2D>().gravityScale = 0;
            Projectile arrowScript = arrow.GetComponent<Projectile>();
            arrowScript.SetFiringObject(this.gameObject);

            foreach (GlobalHelpers.AttackData attack in attacks)
            {
                if (attack._attackTypeTag == GlobalHelpers.AttackTypes.MultipleArrow)
                {
                    arrowScript.SetAttackDamageData(attack);
                }
            }


            arrows.Add(arrow);
        }
    }

    public void ShootMultiArrow()
    {
        float launchForce = 1.5f;
        int i = 0;

        foreach (var arrow in arrows)
        {
            if (arrow)
            {
                Vector2 aiPos = transform.position;
                float angle = i * Mathf.PI * 2 / 36;
                Vector2 rayOrigin = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * 5 + aiPos;
                Vector2 direction = aiPos - rayOrigin;

                arrow.GetComponent<Rigidbody2D>().gravityScale = 1;
                Projectile arrowScript = arrow.GetComponent<Projectile>();
                if (arrowScript)
                {
                    arrowScript.SetFiringObject(this.gameObject);
                }

                Physics2D.IgnoreCollision(arrow.GetComponent<BoxCollider2D>(), GetComponent<BoxCollider2D>());

                arrow.GetComponent<Rigidbody2D>().velocity = new Vector2(-direction.x * launchForce, -direction.y * launchForce);
                arrow.GetComponent<SpriteRenderer>().flipX = true;
                i += 2;
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            CloseRangeAttack(collision.gameObject);
        }
    }

    public void KnockPlayerBack(GameObject playerGameobject, GlobalHelpers.AttackData attackData)
    {
        GameReferences.GameReferencesInstance.PlayerClass.SetKnockbackStarted(true);
        GameReferences.GameReferencesInstance.PlayerClass.SetKnockBackVector(attackData._attackKnockback, attackData._attackKnockback);
        GameReferences.GameReferencesInstance.PlayerClass.knockBackCount = GameReferences.GameReferencesInstance.PlayerClass.knockBackTime;
        if (playerGameobject.transform.position.x <= transform.position.x)
        {
            GameReferences.GameReferencesInstance.PlayerClass.knockBackFromRight = true;
        }
        if (playerGameobject.transform.position.x >= transform.position.x)
        {
            GameReferences.GameReferencesInstance.PlayerClass.knockBackFromRight = false;
        }
    }

    private void OnDrawGizmos()
    {
        Vector3 pos = transform.position;
        pos += transform.right * attackOffset.x;
        pos += transform.up * attackOffset.y;

        foreach (GlobalHelpers.AttackData attackData in attacks)
        {
            //if (attackData._attackTypeTag == AttackTypes.Sword)
            //{
            //    Gizmos.DrawWireSphere(pos, attackData._attackRange);
            //    Gizmos.color = Color.red;
            //}
            //if (attackData._attackTypeTag == AttackTypes.QuickAttack)
            //{
            //    Gizmos.DrawWireSphere(pos, attackData._attackRange);
            //    Gizmos.color = Color.green;
            //}
            //if (attackData._attackTypeTag == AttackTypes.HeavySword)
            //{
            //    Gizmos.DrawWireSphere(pos, attackData._attackRange);
            //    Gizmos.color = Color.yellow;
            //}
            if (attackData._attackTypeTag == AttackTypes.Roar)
            {
                Gizmos.DrawWireSphere(pos, attackData._attackRange);
                Gizmos.color = Color.black;
            }
        }
    }
}

