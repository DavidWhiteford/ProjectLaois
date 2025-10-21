using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public static class GlobalHelpers
{
    public enum BiomeType { Grassland, Desert, Snow }

    public enum TerrainType
    {
        Plains,
        Lake,
        Hills,
        Mountains,
        Ocean,
        Snow,
    }

    public enum TileType
    {
        None,
        Grass,
        SnowGrass,
        Dirt,
        FrozenDirt,
        Stone,
        SandStone,
        Sand,
        Water
    }

    public enum SlotType
    {
        None,
        Inventory,
        Helmet,
        Chest,
        Legs,
        Toolbar,
        Arrows
    }

    public enum PlayerState
    {
        Attack,
        Defend,
        Move,
        Jump,
        Idle
    }

    public enum AbsoluteSingleMovement
    {
        None,
        Up,
        Down,
        Left,
        Right,
    }

    public enum WeaponCategories
    {
        None,
        Projectile,
        Melee,
        ArrowProjectileWithLowRateOfFire,
        ScatterProjectile,
        SingleProjectileWithLowRateOfFire,
        SingleProjectileWithMediumRateOfFire,
        SingleProjectileWithHighRateOfFire,
        SingleSniperProjectile,
        SingleRocketProjectile,
        SingleTrackerRocketProjectile,
        SingleGrenadeProjectile,
    }

    public enum WeaponType
    {
        None,
        Sword,
        Dagger,
        Custom,
        Greatsword,
        FireSword,
        Axe,
        Mace,
        LongSword,
        Bow
    }


    public enum EnemyType
    {
        none,
        zombie,
        skeleton,
        slim,
        beetle,
        arrowTrap,
        spiker,
        flying,
        flyingEye,
        iceGolem,
        ice,

        zombieBoss,
        flyingBoss,
        dragonBoss,
        fireSkeletonBoss,
        skeletonBoss,
        mushroomBoss
    }

    public struct EnemyRangeVals
    {
        public float chaseRange;
        public float closeRangeAttackRange;
        public EnemyRangeVals(float t_chaseRange, float t_closeRangeAttackRange)
        {
            chaseRange = t_chaseRange;
            closeRangeAttackRange = t_closeRangeAttackRange;
        }

        public float ChaseRange()
        {
            return chaseRange;
        }

        public float CloseRangeAttackRange()
        {
            return closeRangeAttackRange;
        }


    }


    public enum AttackTypes
    {
        Roar,
        Melee,
        Sword,
        HeavySword,
        ChargeAttack,
        QuickAttack,
        SpawnEnemies,
        ArrowTrap,
        Defence,
        FirebalLTrap,
        Projectile,
        DamamgeableTile,
        LaserEye,
        FlameThrower,
        MultipleArrow
    }

    public enum StatusEffects
    {
        None,
        Bleeding,
        SlowDown,
        Sinking
    }


    public enum GAMESTATUS
    {
        DEBUG,
        RELEASE
    }

    public enum PlayerLootLevel
    {
        None,
        Lvl1,
        Lvl2,
        Lvl3,
        Lvl4,
        Lvl5,
    }

    public enum LevelTyep
    {
        Normal,
        Boss
    }

    public struct BossDamageOnBodyPartsValues
    {
        public float head;
        public float chest;
        public float legs;

        public BossDamageOnBodyPartsValues(float t_chest, float t_legs, float t_head)
        {
            head = t_head;
            chest = t_chest;
            legs = t_legs;
        }

    }

    public class EnemyEventArgs : EventArgs
    {
        public GameObject spawnedEnemy;
    }

    public class StatusEffectObject
    {
        public CountDown _attackCountDown;
        public bool _isEffectActive;
        public StatusEffects _statusEffectType;

        public StatusEffects GetStatusEffectType()
        {
            return _statusEffectType;
        }

        public CountDown GetAttackCountDown()
        {
            return _attackCountDown;
        }

        public void SetIsEffectActive(bool t_isEffectActive)
        {
            _isEffectActive = t_isEffectActive;
        }

        public bool GetIsEffectActive()
        {
            return _isEffectActive;
        }
    }

    public class SlowDownStatusEffectOnObject : StatusEffectObject
    {
        int _slowDownAmount = 0;

        public SlowDownStatusEffectOnObject(float t_countDownLength,
            int t_slowDownAmount,
            bool t_isEffectActive,
            StatusEffects t_statusEffectType)
        {
            _attackCountDown = new CountDown(t_countDownLength);
            _slowDownAmount = t_slowDownAmount;
            _isEffectActive = t_isEffectActive;
            _statusEffectType = t_statusEffectType;
        }

        public void SetSlowDownAmount(int t_slowDownAmount)
        {
            _slowDownAmount = t_slowDownAmount;
        }

        public int GetSlowDownAmount()
        {
            return _slowDownAmount;
        }
    }

    public class SinkuingStatusEffectOnObject : StatusEffectObject
    {
        float _sinkingAmount = 0;

        public SinkuingStatusEffectOnObject(float t_countDownLength,
            float t_slowDownAmount,
            bool t_isEffectActive,
            StatusEffects t_statusEffectType)
        {
            _attackCountDown = new CountDown(t_countDownLength);
            _sinkingAmount = t_slowDownAmount;
            _isEffectActive = t_isEffectActive;
            _statusEffectType = t_statusEffectType;
        }

        public void SetSinkingAmount(int t_sinkingAmount)
        {
            _sinkingAmount = t_sinkingAmount;
        }

        public float GetSinkingAmount()
        {
            return _sinkingAmount;
        }
    }

    public class AnimationClipOverrides : List<KeyValuePair<AnimationClip, AnimationClip>>
    {
        public AnimationClipOverrides(int capacity) : base(capacity)
        {

        }

        public AnimationClip this[string name]
        {
            get { return this.Find(x => x.Key.name.Equals(name)).Value; }
            set
            {
                int index = this.FindIndex(x => x.Key.name.Equals(name));
                if (index != -1)
                {
                    this[index] = new KeyValuePair<AnimationClip, AnimationClip>(this[index].Key, value);
                }
            }
        }
    }

    public class AttackData
    {
        public float _maxAttackDamage;
        public float _minAttackDamage;
        public float _attackRange;
        public float _meleeAttackRange;
        public bool _isProjectileAttack;
        public bool _canDefend;
        public bool _canAttack;
        public bool _canDamage;
        public bool _isAttacking;
        public bool _isOverHeating;
        public bool _isExplosive;
        public float _countDownLength;
        public int _attackPriority;
        public float _attackKnockback;
        public int _projectileCount;
        public int _projectileSpeed;
        public float _range;
        public float _fireRate;
        public float _overHeatCurrentValue;
        public float _overHeatMaxValue;

        [Range(0f, 1f)] public float attackSpeed = 0.5f;

        public AttackTypes _attackTypeTag;

        CountDown attackCountDown;

        public AttackData(float t_maxAttackDamage, float t_minAttackDamage, float t_attackRange,
            float t_meleeAttackRange, bool t_isProjectileAttack, bool t_canDefend,
            bool t_canAttack, bool t_canDamage, bool t_isAttacking, bool t_isExplosive,
            float t_countDownLength, float t_attackKnockback, int projectileCount, float range, float fireRate,
            AttackTypes t_attackTypeTag, int shootSpeed, float attackSpeed)
        {
            _maxAttackDamage = t_maxAttackDamage;
            _minAttackDamage = t_minAttackDamage;
            _attackRange = t_attackRange;
            _meleeAttackRange = t_meleeAttackRange;
            _isProjectileAttack = t_isProjectileAttack;
            _canDefend = t_canDefend;
            _canAttack = t_canAttack;
            _canDamage = t_canDamage;
            _isAttacking = t_isAttacking;
            _isExplosive = t_isExplosive;
            _countDownLength = t_countDownLength;
            _attackKnockback = t_attackKnockback;
            _projectileCount = projectileCount;
            _range = range;
            _fireRate = fireRate;
            _projectileSpeed = shootSpeed;
            _attackTypeTag = t_attackTypeTag;
            _isOverHeating = false;
            _attackPriority = 0;
            _overHeatMaxValue = 100.0f;
            _overHeatCurrentValue = 100.0f;
            attackCountDown = new CountDown(_countDownLength);
            this.attackSpeed = attackSpeed;
        }

        public void SetIsExplosive(bool isExplosiveIn)
        {
            _isExplosive = isExplosiveIn;
        }

        public bool GetIsExplosive()
        {
            return _isExplosive;
        }

        public float GetFireRate()
        {
            return _fireRate;
        }


        public int GetAttackPriority()
        {
            return _attackPriority;
        }

        public void IncreasePriority()
        {
            _attackPriority++;
        }

        public void ResetPriority()
        {
            _attackPriority = 0;
        }

        public float GetAttackRange()
        {
            return _attackRange;
        }

        public CountDown GetAttackCountDown()
        {
            return attackCountDown;
        }

        public bool GetIsAttacking()
        {
            return _isAttacking;
        }

        public void SetIsAttacking(bool t_isAttacking)
        {
            _isAttacking = t_isAttacking;
        }

        public void SetCanAttack(bool t_canAttack)
        {
            _canAttack = t_canAttack;
        }

        public void SetCanDamage(bool t_canDamage)
        {
            _canDamage = t_canDamage;
        }

        public void DamageStates(PlayerLootLevel lootLevel, bool isEnraged)
        {
            switch (lootLevel)
            {
                case PlayerLootLevel.Lvl1:
                    _maxAttackDamage = UnityEngine.Random.Range(10, 15);
                    _minAttackDamage = 6;
                    break;
                case PlayerLootLevel.Lvl2:
                    _maxAttackDamage = UnityEngine.Random.Range(15, 35);
                    _minAttackDamage = 16;
                    break;
                case PlayerLootLevel.Lvl3:
                    _maxAttackDamage = UnityEngine.Random.Range(35, 50);
                    _minAttackDamage = 36;
                    break;
                case PlayerLootLevel.Lvl4:
                    _maxAttackDamage = UnityEngine.Random.Range(50, 65);
                    _minAttackDamage = 51;
                    break;
                case PlayerLootLevel.Lvl5:
                    _maxAttackDamage = UnityEngine.Random.Range(65, 80);
                    _minAttackDamage = 66;
                    break;
            }

            if (isEnraged)
            {
                _maxAttackDamage += _maxAttackDamage * 0.5f;
                _minAttackDamage += _minAttackDamage * 0.5f;
            }
        }

        public void IncreaseHeatValue(float t_increaseHeatAmont)
        {
            if (_canAttack)
            {
                if (_overHeatCurrentValue < _overHeatMaxValue)
                {
                    _overHeatCurrentValue += t_increaseHeatAmont;
                    return;
                }
            }
        }

        public void DecreaseHeatValue()
        {
            if (_canAttack)
            {
                if (_overHeatCurrentValue >= 0.0f)
                {
                    _overHeatCurrentValue -= 1.0f;
                    return;
                }
            }
        }


        public void ResetHeatValue()
        {
            _overHeatCurrentValue = _overHeatMaxValue;
        }

        public float GetAttackRandomDamage()
        {
            return UnityEngine.Random.Range(_minAttackDamage, _maxAttackDamage);
        }

        public float GetAttackMinDamage()
        {
            return _minAttackDamage;
        }

        public float GetAttackMaxDamage()
        {
            return _maxAttackDamage;
        }

    }



    public struct RaycastOrigins
    {
        public Vector2 topLeft, topRight;
        public Vector2 bottomLeft, bottomRight;
    }

    public struct CollisionInfo
    {
        public bool above, below, left, right;

        public void Reset()
        {
            above = below = left = right = false;
        }
    }

    public enum FullResistance
    {
        None,
        Fire,
        Water,
        Air,
        Stone,
    }

    public enum WhenDamageCanBeApplied
    {
        None,
        WhenMoving,
        OnEnteredCollider,
        OnFalling,
        OnFiringUp,
    }

    public enum TakeDamageType
    {
        None,
        //vulanerable to any character in game e.g Player, Enemy, Ai, etc
        vulnerableToCharacter,
        //vulanerable to any world object in game e.g Explosive Barrel, Lava, Spikes, etc
        vulnerableToWorldObject,
        //vulanerable to any pierce in game
        vulnerableToPierce,
        //vulanerable to any fire in game
        vulnerableToFire,
        //vulanerable to any water in game
        vulnerableToWater,
        //vulanerable to any air in game
        vulnerableToAir,
        //vulanerable to any stone in game
        vulnerableToStone
    }

    public enum TakeDamageDuringStance
    {
        None,
        //only take damage when staggered
        Staggered,
        //Always ttake damage
        Always
    }


    public struct CoolDownTimerValues
    {
        public float startTime;
        public float currentTime;
        public float coolDownRate;

        public CoolDownTimerValues(float startTime, float currentTime, float coolDownRate)
        {
            this.startTime = startTime;
            this.currentTime = currentTime;
            this.coolDownRate = coolDownRate;
        }
    }

    //public static CoolDownTimerValues coolDownTimerValues = new CoolDownTimerValues();

    public enum ElementalEffects
    {
        None,
        Fire,
        Water,
        Stone,
        Air,
        Poison
    }

    public enum DamageImmunityTypes
    {
        None,
        Fire,
        Water,
        Stone,
        Air,
        Poison,
        FireHeal,
        WaterHeal,
        StoneHeal,
        AirHeal,
        PoisonHeal
    }

    public enum ArrowUses
    {
        None,
        Climable,
        Firework
    }


    public struct ElementalEffectsData
    {
        public int damage;
        public int speed;
        public bool canBeDamaged;
        public bool isOnFire;
        public Vector3 gameObjectPos;
        public float coolDownTime;
        public float CoolDownRate;
        public float timeToLast;

        public ElementalEffectsData(int t_damage, int t_speed, bool t_canBeDamaged, bool t_isOnFire,
            Vector3 t_gameObjectPos, float t_coolDownTime, float t_CoolDownRate, float t_timeToLast)
        {
            damage = t_damage;
            speed = t_speed;
            canBeDamaged = t_canBeDamaged;
            isOnFire = t_isOnFire;
            gameObjectPos = t_gameObjectPos;
            coolDownTime = t_coolDownTime;
            CoolDownRate = t_CoolDownRate;
            timeToLast = t_timeToLast;
        }
    }

    public enum StateTypesResistance
    {
        None,
        FireResisitance,
        WaterResisitance,
        StoneResisitance,
        PhysicalResistance,
        MeleeResistance,
        RangeResitance,
        FallDamageResistance,
    }

    public struct ResistancesStateValues
    {
        public float fireResisitance;
        public float waterResisitance;
        public float stoneResisitance;
        public float physicalResistance;
        public float meleeResistance;
        public float rangeResitance;
        public float fallDamageResistance;

        public ResistancesStateValues(float t_fireResisitance, float t_waterResisitance, float t_stoneResisitance,
                float t_physicalResistance, float t_meleeResistance, float t_rangeResitance, float t_fallDamageResistance)
        {
            fireResisitance = t_fireResisitance;
            waterResisitance = t_waterResisitance;
            stoneResisitance = t_stoneResisitance;
            physicalResistance = t_physicalResistance;
            meleeResistance = t_meleeResistance;
            rangeResitance = t_rangeResitance;
            fallDamageResistance = t_fallDamageResistance;
        }
    }

    public struct ArmourStates
    {
        public int Defence;
        public int SpeedDecrease;
        public int SpeedIncrease;
        public int PierceDefence;
        public int ElementalResistance;
        public int ExplosiveResistance;

        public ArmourStates(int t_Defence, int t_SpeedDecrease, int t_SpeedIncrease, int t_PierceDefence, int t_elementalResisitance, int t_explosiveResistance)
        {
            Defence = t_Defence;
            SpeedDecrease = t_SpeedDecrease;
            SpeedIncrease = t_SpeedIncrease;
            PierceDefence = t_PierceDefence;
            ElementalResistance = t_elementalResisitance;
            ExplosiveResistance = t_explosiveResistance;
        }
    }

    public struct WeaponStates
    {
        public int Damage;
        public int PierceDamage;
        public int ElementalDamage;

        public WeaponStates(int t_damage, int t_pierceDamage, int t_elementalDamage)
        {
            Damage = t_damage;
            PierceDamage = t_pierceDamage;
            ElementalDamage = t_elementalDamage;
        }
    }


    public enum ItemLevel
    {
        None,
        Lvl1,
        Lvl2,
        Lvl3,
        Lvl4,
        Lvl5,
    }

    public enum ItemType
    {
        legArmour,
        BowItem,
        SwordItem,
        HelmetItem,
        ChestItem,
        ToolBarItem,
        FireArrowItem,
        StoneArrowItem,
        WaterArrowItem,
        PoisonArrowItem,
        AirArrowItem,
        StandardArrow,
        MachineGun,
        ShotGun,
        Pistol,
        HeavyPistol,
        Revolver,
        Sniper,
        TrackerRocketLauncher,
        RocketLauncher,
        None
    }

    public enum AmmoType
    {
        None,
        RedCell,
        GreenCell,
        BlueCell,
        Arrow,
    }


    public enum itemTextType
    {
        Weapon,
        Armour
    }

    //public static void DoCoolDownTimer(float startTime, float currentTime, float coolDownRate)
    //{
    //    CoolDownTimerValues timerValues = new CoolDownTimerValues();

    //    currentTime -= 0.01f;
    //    if (currentTime <= 0)
    //    {
    //       currentTime
    //    }

    //}

    public static Vector3 GetVectorFromAngle(float angle)
    {
        float angleRadians = angle * (Mathf.PI / 180.0f);
        return new Vector3(Mathf.Cos(angleRadians), Mathf.Sin(angleRadians));
    }

    public static bool IsWeapon(ItemType itemType)
    {
        switch (itemType)
        {
            case ItemType.MachineGun:
                return true;
            case ItemType.ShotGun:
                return true;
            case ItemType.Pistol:
                return true;
            case ItemType.HeavyPistol:
                return true;
            case ItemType.Revolver:
                return true;
            case ItemType.Sniper:
                return true;
            case ItemType.RocketLauncher:
                return true;
            case ItemType.TrackerRocketLauncher:
                return true;
            case ItemType.SwordItem:
                return true;
        }
        return false;
    }



    public static ResistancesStateValues SetResistanceStateVal(ItemLevel itemLevel, ref ResistancesStateValues t_resistancesStateValues, StateTypesResistance t_stateTypesResistance)
    {
        switch (t_stateTypesResistance)
        {
            case StateTypesResistance.None:
                break;
            case StateTypesResistance.FireResisitance:
                t_resistancesStateValues.fireResisitance = GetResistanceTypeBasedOnLevel(itemLevel);
                break;
            case StateTypesResistance.WaterResisitance:
                t_resistancesStateValues.fireResisitance = GetResistanceTypeBasedOnLevel(itemLevel);
                break;
            case StateTypesResistance.StoneResisitance:
                t_resistancesStateValues.fireResisitance = GetResistanceTypeBasedOnLevel(itemLevel);
                break;
            case StateTypesResistance.PhysicalResistance:
                t_resistancesStateValues.fireResisitance = GetResistanceTypeBasedOnLevel(itemLevel);
                break;
            case StateTypesResistance.MeleeResistance:
                t_resistancesStateValues.fireResisitance = GetResistanceTypeBasedOnLevel(itemLevel);
                break;
            case StateTypesResistance.RangeResitance:
                t_resistancesStateValues.fireResisitance = GetResistanceTypeBasedOnLevel(itemLevel);
                break;
            case StateTypesResistance.FallDamageResistance:
                t_resistancesStateValues.fireResisitance = GetResistanceTypeBasedOnLevel(itemLevel);
                break;
        }


        return t_resistancesStateValues;
    }

    public static int GetResistanceTypeBasedOnLevel(ItemLevel itemLevel)
    {
        switch (itemLevel)
        {
            case ItemLevel.Lvl1:
                return UnityEngine.Random.Range(0, 10);
            case ItemLevel.Lvl2:
                return UnityEngine.Random.Range(10, 20);
            case ItemLevel.Lvl3:
                return UnityEngine.Random.Range(20, 30);
            case ItemLevel.Lvl4:
                return UnityEngine.Random.Range(30, 40);
            case ItemLevel.Lvl5:
                return UnityEngine.Random.Range(40, 50);
        }
        return 0;
    }


    public static WeaponStates RollItemStates(ItemLevel itemLevel, GlobalHelpers.ItemType itemType, bool hasElementalDamage = false)
    {
        WeaponStates weaponfStates;
        int damage = 0;
        int pierceDamage = 0;
        int elementalDamage = 0;

        switch (itemLevel)
        {
            case ItemLevel.Lvl1:
                pierceDamage = (itemType == ItemType.BowItem ? UnityEngine.Random.Range(1, 10) : 0);
                damage = (itemType == ItemType.SwordItem ? UnityEngine.Random.Range(1, 8) : 0);
                elementalDamage = (hasElementalDamage ? UnityEngine.Random.Range(1, 4) : 0);
                break;
            case ItemLevel.Lvl2:
                pierceDamage = (itemType == ItemType.BowItem ? UnityEngine.Random.Range(10, 20) : 0);
                damage = (itemType == ItemType.SwordItem ? UnityEngine.Random.Range(8, 16) : 0);
                elementalDamage = (hasElementalDamage ? UnityEngine.Random.Range(4, 8) : 0);
                break;
            case ItemLevel.Lvl3:
                pierceDamage = (itemType == ItemType.BowItem ? UnityEngine.Random.Range(20, 30) : 0);
                damage = (itemType == ItemType.SwordItem ? UnityEngine.Random.Range(16, 24) : 0);
                elementalDamage = (hasElementalDamage ? UnityEngine.Random.Range(8, 12) : 0);
                break;
            case ItemLevel.Lvl4:
                pierceDamage = (itemType == ItemType.BowItem ? UnityEngine.Random.Range(30, 40) : 0);
                damage = (itemType == ItemType.SwordItem ? UnityEngine.Random.Range(24, 32) : 0);
                elementalDamage = (hasElementalDamage ? UnityEngine.Random.Range(12, 15) : 0);
                break;
            case ItemLevel.Lvl5:
                pierceDamage = (itemType == ItemType.BowItem ? UnityEngine.Random.Range(40, 50) : 0);
                damage = (itemType == ItemType.SwordItem ? UnityEngine.Random.Range(32, 40) : 0);
                elementalDamage = (hasElementalDamage ? UnityEngine.Random.Range(15, 18) : 0);
                break;
        }

        weaponfStates = new WeaponStates(damage, pierceDamage, elementalDamage);
        return weaponfStates;
    }

    public static WeaponStates RollStatesByLevel(ItemLevel itemLevel)
    {
        WeaponStates weaponfStates;
        int damage = 0;
        int pierceDamage = 0;
        int elementalDamage = 0;

        switch (itemLevel)
        {
            case ItemLevel.Lvl1:   
                damage = UnityEngine.Random.Range(1, 8);
                break;
            case ItemLevel.Lvl2:
                damage = UnityEngine.Random.Range(8, 16);
                break;
            case ItemLevel.Lvl3:
                damage = UnityEngine.Random.Range(16, 24);
                break;
            case ItemLevel.Lvl4:
                damage = UnityEngine.Random.Range(24, 32);
                break;
            case ItemLevel.Lvl5:
                damage = UnityEngine.Random.Range(32, 40);
                break;
        }

        weaponfStates = new WeaponStates(damage, pierceDamage, elementalDamage);
        return weaponfStates;
    }



    public static void DamageStates(PlayerLootLevel lootLevel)
    {
        float _maxAttackDamage = 0.0f;
        float _minAttackDamage = 0.0f;

        switch (lootLevel)
        {
            case PlayerLootLevel.Lvl1:
                _maxAttackDamage = UnityEngine.Random.Range(10, 15);
                _minAttackDamage = 6;
                break;
            case PlayerLootLevel.Lvl2:
                _maxAttackDamage = UnityEngine.Random.Range(15, 35);
                _minAttackDamage = 16;
                break;
            case PlayerLootLevel.Lvl3:
                _maxAttackDamage = UnityEngine.Random.Range(35, 50);
                _minAttackDamage = 36;
                break;
            case PlayerLootLevel.Lvl4:
                _maxAttackDamage = UnityEngine.Random.Range(50, 65);
                _minAttackDamage = 51;
                break;
            case PlayerLootLevel.Lvl5:
                _maxAttackDamage = UnityEngine.Random.Range(65, 80);
                _minAttackDamage = 66;
                break;
        }


    }


    public static ArmourStates RollArmourVal(ItemLevel itemLevel, GlobalHelpers.ItemType itemType)
    {
        ArmourStates armourChestStates;
        int defence = 0;
        int speedDecrease = 0;
        int speedIncrease = 0;
        int pierceDefence = 0;
        int elementalResitance = 0;
        int explosiveResitance = 0;

        switch (itemLevel)
        {
            case ItemLevel.Lvl1:
                defence = UnityEngine.Random.Range(1, 10);
                speedDecrease = UnityEngine.Random.Range(0, 1);
                speedIncrease = UnityEngine.Random.Range(0, 1);
                pierceDefence = UnityEngine.Random.Range(1, 5);
                elementalResitance = UnityEngine.Random.Range(1, 8);
                explosiveResitance = UnityEngine.Random.Range(1, 10);
                break;
            case ItemLevel.Lvl2:
                defence = UnityEngine.Random.Range(15, 35);
                speedDecrease = UnityEngine.Random.Range(1, 2);
                speedIncrease = UnityEngine.Random.Range(1, 2);
                pierceDefence = UnityEngine.Random.Range(3, 7);
                elementalResitance = UnityEngine.Random.Range(4, 10);
                explosiveResitance = UnityEngine.Random.Range(10, 20);
                break;
            case ItemLevel.Lvl3:
                defence = UnityEngine.Random.Range(25, 35);
                speedDecrease = UnityEngine.Random.Range(1, 3);
                speedIncrease = UnityEngine.Random.Range(1, 2);
                pierceDefence = UnityEngine.Random.Range(7, 12);
                elementalResitance = UnityEngine.Random.Range(7, 14);
                explosiveResitance = UnityEngine.Random.Range(20, 25);
                break;
            case ItemLevel.Lvl4:
                defence = UnityEngine.Random.Range(35, 40);
                speedDecrease = UnityEngine.Random.Range(1, 4);
                speedIncrease = UnityEngine.Random.Range(1, 2);
                pierceDefence = UnityEngine.Random.Range(8, 15);
                elementalResitance = UnityEngine.Random.Range(10, 19);
                explosiveResitance = UnityEngine.Random.Range(25, 30);
                break;
            case ItemLevel.Lvl5:
                defence = UnityEngine.Random.Range(48, 75);
                speedDecrease = UnityEngine.Random.Range(2, 5);
                speedIncrease = UnityEngine.Random.Range(1, 2);
                pierceDefence = UnityEngine.Random.Range(17, 19);
                elementalResitance = UnityEngine.Random.Range(12, 24);
                explosiveResitance = UnityEngine.Random.Range(30, 35);
                break;
        }

        if (itemType == GlobalHelpers.ItemType.HelmetItem || itemType == GlobalHelpers.ItemType.legArmour)
        {
            defence = defence / 2;
            speedDecrease = speedDecrease / 2;
            speedIncrease = speedIncrease / 2;
            pierceDefence = pierceDefence / 2;
            elementalResitance = elementalResitance / 2;
            explosiveResitance = explosiveResitance / 2;
        }
        Debug.Log("" + itemType + " " + "defence: " + defence);
        armourChestStates = new ArmourStates(defence, speedDecrease, speedIncrease, pierceDefence, elementalResitance, explosiveResitance);
        return armourChestStates;
    }

    public const string _prompString = "Press E to Use";
    public const string _debugString = "Promp To Be Added";
    public const string _prompLootEnemy = "Press E to Loot";

    public static bool HorizontalCollisions(ref Vector3 velocity, float horRayCount, float skinWidth, float horRaySpacing, LayerMask obstacleMask)
    {
        RaycastOrigins raycastOrigins = new RaycastOrigins();

        float directionX = Mathf.Sign(velocity.x);
        float rayLength = Mathf.Abs(velocity.x) + skinWidth;

        for (int i = 0; i < horRayCount; i++)
        {
            Vector2 rayOrigin = (directionX == -1) ? raycastOrigins.bottomLeft : raycastOrigins.bottomRight;
            rayOrigin += Vector2.up * (horRaySpacing * i);
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.right * directionX, rayLength, obstacleMask);

            Debug.DrawRay(rayOrigin, Vector2.right * directionX * rayLength, Color.red);

            if (hit)
            {
                return true;
            }
        }
        return false;
    }

    public static bool VerticalCollisions(ref Vector3 velocity, float vertRayCount, float skinWidth, float vertRaySpacing, LayerMask obstacleMask)
    {
        RaycastOrigins raycastOrigins = new RaycastOrigins();

        float directionY = Mathf.Sign(velocity.y);
        float rayLength = Mathf.Abs(velocity.y) + skinWidth;

        for (int i = 0; i < vertRayCount; i++)
        {
            Vector2 rayOrigin = (directionY == -1) ? raycastOrigins.bottomLeft : raycastOrigins.topLeft;
            rayOrigin += Vector2.right * (vertRaySpacing * i + velocity.x);
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.up * directionY, rayLength, obstacleMask);

            Debug.DrawRay(rayOrigin, Vector2.up * directionY * rayLength, Color.red);

            if (hit)
            {
                return true;
            }
        }
        return false;
    }

    public static bool IsLookingAtPlayer(GameObject gameObject, bool isLeft)
    {
        LayerMask layerMask = LayerMask.GetMask("Player");
        if (layerMask != 0)
        {
            float extraLength = 0.5f;
            BoxCollider2D boxCollider = gameObject.GetComponent<BoxCollider2D>();
            if (boxCollider != null)
            {
                RaycastHit2D hitLeft;
                if (isLeft)
                {
                    hitLeft = Physics2D.Raycast(boxCollider.bounds.center, Vector2.right, boxCollider.bounds.extents.x + extraLength, layerMask);
                    Debug.DrawRay(boxCollider.bounds.center, Vector2.left * (boxCollider.bounds.extents.x + extraLength), Color.red);
                }
                else
                {
                    hitLeft = Physics2D.Raycast(boxCollider.bounds.center, Vector2.left, boxCollider.bounds.extents.x + extraLength, layerMask);
                    Debug.DrawRay(boxCollider.bounds.center, Vector2.right * (boxCollider.bounds.extents.x + extraLength), Color.red);
                }
                if (hitLeft)
                {
                    return true;
                }
            }
        }
        return false;
    }


    public static bool IsPlayerLeft(GameObject gameObject)
    {
        LayerMask layerMask = LayerMask.GetMask("Player");
        if (layerMask != 0)
        {
            float extraLength = 0.1f;
            BoxCollider2D boxCollider = gameObject.GetComponent<BoxCollider2D>();
            if (boxCollider != null)
            {
                RaycastHit2D hitLeft = Physics2D.Raycast(boxCollider.bounds.center, Vector2.right, boxCollider.bounds.extents.x + extraLength, layerMask);
                if (hitLeft)
                {
                    return true;
                }

                Debug.DrawRay(boxCollider.bounds.center, Vector2.left * (boxCollider.bounds.extents.x + extraLength), Color.red);
            }
        }
        return false;
    }

    public static bool IsPlayerRight(GameObject gameObject)
    {
        LayerMask layerMask = LayerMask.GetMask("Player");
        if (layerMask != 0)
        {
            float extraLength = 0.1f;
            BoxCollider2D boxCollider = gameObject.GetComponent<BoxCollider2D>();
            if (boxCollider != null)
            {
                RaycastHit2D hitRight = Physics2D.Raycast(boxCollider.bounds.center, Vector2.left, boxCollider.bounds.extents.x + extraLength, layerMask);
                if (hitRight)
                {
                    return true;
                }

                Debug.DrawRay(boxCollider.bounds.center, Vector2.right * (boxCollider.bounds.extents.x + extraLength), Color.red);
            }
        }
        return false;
    }

    public static bool IsHittingWallLeft(GameObject gameObject)
    {
        LayerMask layerMask = LayerMask.GetMask("Player");
        if (layerMask != 0)
        {
            float extraLength = 0.1f;
            BoxCollider2D boxCollider = gameObject.GetComponent<BoxCollider2D>();
            if (boxCollider != null)
            {
                RaycastHit2D hitLeft = Physics2D.Raycast(boxCollider.bounds.center, Vector2.right, boxCollider.bounds.extents.x + extraLength, layerMask);
                if (hitLeft)
                {
                    return true;
                }

                Debug.DrawRay(boxCollider.bounds.center, Vector2.left * (boxCollider.bounds.extents.x + extraLength), Color.red);
            }
        }
        return false;
    }

    public static bool IsHittingWallRight(GameObject gameObject)
    {
        LayerMask layerMask = LayerMask.GetMask("Player");
        if (layerMask != 0)
        {
            float extraLength = 0.1f;
            BoxCollider2D boxCollider = gameObject.GetComponent<BoxCollider2D>();
            if (boxCollider != null)
            {
                RaycastHit2D hitRight = Physics2D.Raycast(boxCollider.bounds.center, Vector2.left, boxCollider.bounds.extents.x + extraLength, layerMask);
                if (hitRight)
                {
                    return true;
                }

                Debug.DrawRay(boxCollider.bounds.center, Vector2.right * (boxCollider.bounds.extents.x + extraLength), Color.red);
            }
        }
        return false;
    }

    public static Vector3 GetWorldMousePos(Vector3 mousePos, Camera worldCamera)
    {
        Vector3 vector = GetWorldMousePosWithZ(mousePos, worldCamera);
        vector.z = 0;
        return vector;
    }

    public static Vector3 GetWorldMousePosWithZ(Vector3 ScreenPos, Camera worldCamera)
    {
        Vector3 WorldPos = worldCamera.WorldToScreenPoint(ScreenPos);
        return WorldPos;
    }

    public static class SwingCurvePresets
    {
        public static AnimationCurve FastStartSlowEnd => new AnimationCurve(
            new Keyframe(0f, 0f, 5f, 5f),
            new Keyframe(1f, 1f, 0f, 0f)
        );

        public static AnimationCurve SlowStartFastEnd => new AnimationCurve(
            new Keyframe(0f, 0f, 0f, 0f),
            new Keyframe(0.3f, 0.05f),
            new Keyframe(0.6f, 0.4f),
            new Keyframe(1f, 1f, 2.5f, 2.5f)
        );

        public static AnimationCurve Smooth => AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        public static AnimationCurve Linear => AnimationCurve.Linear(0f, 0f, 1f, 1f);
    }

    //TERRAIN GEN STUFF
    [System.Serializable]
    public class BiomeTiles
    {
        public Tile surfaceTile;
        public Tile dirtTile;
        public Tile stoneTile;
    }

    [System.Serializable]
    public class TerrainWeight
    {
        public TerrainType terrainType;
        public float baseTerrainWeight;
        public float currentTerrainWeight;
    }

    public class TerrainSelector
    {
        List<TerrainWeight> terrainWeights;

        public TerrainSelector()
        {

        }


        public TerrainSelector(List<TerrainWeight> t_terrainWeights)
        {
            terrainWeights = t_terrainWeights;

            foreach (TerrainWeight weight in terrainWeights)
            {
                weight.currentTerrainWeight = weight.baseTerrainWeight;
            }
        }

        public TerrainType GetNextTerrain()
        {
            float total = 0.0f;

            foreach (TerrainWeight weight in terrainWeights)
            {
                total +=  weight.currentTerrainWeight;
            }

            float roll = UnityEngine.Random.Range(0.0f, total);

            float cumulative = 0.0f;

            TerrainWeight chosenTerrain = null;

            foreach (TerrainWeight weight in terrainWeights)
            {
                cumulative += weight.currentTerrainWeight;
                if (roll <= cumulative)
                {
                    chosenTerrain = weight;
                    break;
                }
            }

            foreach (TerrainWeight weight in terrainWeights)
            {
                if (weight == chosenTerrain)
                {
                    weight.currentTerrainWeight = Mathf.Max(1.0f, weight.currentTerrainWeight * 0.5f);
                }
                else
                {
                    weight.currentTerrainWeight += 1.0f;
                }
            }

            return chosenTerrain.terrainType;
        }
    }
}
