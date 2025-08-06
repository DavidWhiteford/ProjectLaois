using UnityEngine;
using TMPro;
using static GlobalHelpers;
using System;

[Serializable]
public class Item
{
    Slot currentSlot;
    public GlobalHelpers.ItemLevel currentLevel = GlobalHelpers.ItemLevel.None;
    GlobalHelpers.StateTypesResistance stateTypesResistance = GlobalHelpers.StateTypesResistance.None;
    GlobalHelpers.ArmourStates armourStates;
    GlobalHelpers.WeaponStates weaponStates;
    public GlobalHelpers.ItemType itemType;
    public GlobalHelpers.AmmoType ammoType = AmmoType.None;
    public GlobalHelpers.itemTextType itemTextType;
    GlobalHelpers.ResistancesStateValues resistancesStateValues;
    GlobalHelpers.ElementalEffects elementalEffect;
    GlobalHelpers.WeaponCategories weaponCategories;
    GlobalHelpers.WeaponType weaponType;
    ArrowUses arrowUses = GlobalHelpers.ArrowUses.None;

    GameObject projectile = null;

    public GlobalHelpers.AttackData attackData = null;

    GameObject InstantiatedGameObject = null;

    GameObject GameObjectToInstantiateForItem = null;

    bool isProjectileWeapon;

    public Item(GlobalHelpers.itemTextType t_itemTextType, GlobalHelpers.ItemType t_itemType,
        int t_amount, int t_ammoAmount, Item.SlotType t_slotType, GlobalHelpers.ItemLevel t_currentLevel,
        WeaponType t_weaponType, bool t_canBeUsedInToolBar,
        GlobalHelpers.ElementalEffects t_elementalEffect, GlobalHelpers.StateTypesResistance t_stateTypesResistance,
        GlobalHelpers.AttackData t_attackData, GlobalHelpers.WeaponCategories t_weaponCategory, 
        GameObject t_gameObjectToInstantiateForItem)
    {
        itemTextType = t_itemTextType;
        itemType = t_itemType;
        amount = t_amount;
        ammoAmount = t_ammoAmount;
        slotType = t_slotType;
        currentLevel = t_currentLevel;
        canBeUsedInToolBar = t_canBeUsedInToolBar;
        elementalEffect = t_elementalEffect;
        stateTypesResistance = t_stateTypesResistance;
        attackData = t_attackData;
        GameObjectToInstantiateForItem = t_gameObjectToInstantiateForItem;
        weaponCategories = t_weaponCategory;
        weaponType = t_weaponType;

        SetIsProjectileWeaponBasedOnWeaponType();
        SetProjectileType();
    }

    //public WeaponType weaponType = WeaponType.None;
    public AmmoType AmmoType = AmmoType.BlueCell;

    public enum SlotType
    {
        ArmourSlot,
        ToolBarSlot,
        ArrowSlot,
        None
    }

    public SlotType slotType;

    public int amount;
    public int ammoAmount = 0;

    public int _shopCost;
    /// <summary>
    /// Fooditems
    /// </summary>
    public float _itemFoodVal;
    public bool _isEdible;

    public bool _canBeEaten = false;
    public bool _readyToEat = false;
    public bool _canbeCooked;

    public bool _IsFrozen = false;
    public bool _IsGoneOff = false;
    public bool _canReload = false;
    public bool canBeUsedInToolBar = false;
    bool areClimable;

    public float itemDmageReduction = 0.0f;

    public TextMeshProUGUI _textMeshProUGUI;

    public GameObject GetGameObjectToInstantiateForItem()
    {
        return GameObjectToInstantiateForItem;
    }

    public void SetArrowBasedOnElementalEffect()
    {
        switch (elementalEffect)
        {
            case GlobalHelpers.ElementalEffects.None:
                projectile = Assets.Instance.arrowBasic;
                break;
            case GlobalHelpers.ElementalEffects.Fire:
                projectile = Assets.Instance.arrowFire;
                break;
            case GlobalHelpers.ElementalEffects.Stone:
                projectile = Assets.Instance.arrowStone;
                break;
            case GlobalHelpers.ElementalEffects.Air:
                projectile = Assets.Instance.arrowAir;
                break;
            case GlobalHelpers.ElementalEffects.Water:
                projectile = Assets.Instance.arrowWater;
                break;
            case GlobalHelpers.ElementalEffects.Poison:
                projectile = Assets.Instance.arrowPoison;
                break;
        }
    }

    void SetProjectileType()
    {
        switch (weaponCategories)
        {
            case GlobalHelpers.WeaponCategories.None:
                projectile = null;
                break;
            case GlobalHelpers.WeaponCategories.ScatterProjectile:
                projectile = Assets.Instance.laserProjectileSmall;
                break;
            case GlobalHelpers.WeaponCategories.SingleProjectileWithHighRateOfFire:
                projectile = Assets.Instance.laserProjectileSmall;
                break;
            case GlobalHelpers.WeaponCategories.SingleProjectileWithMediumRateOfFire:
                projectile = Assets.Instance.laserProjectileSmall;
                break;
            case GlobalHelpers.WeaponCategories.SingleProjectileWithLowRateOfFire:
                projectile = Assets.Instance.laserProjectileSmall;
                break;
            case GlobalHelpers.WeaponCategories.SingleRocketProjectile:
                projectile = Assets.Instance.rocketProjectile;
                break;
            case GlobalHelpers.WeaponCategories.SingleTrackerRocketProjectile:
                projectile = Assets.Instance.rocketProjectile;
                break;
            case GlobalHelpers.WeaponCategories.SingleSniperProjectile:
                projectile = Assets.Instance.sniperProjectile;
                break;
        }
    }

    public WeaponCategories GetWeaponCategories()
    {
        return weaponCategories;
    }

    public WeaponType GetWeaponType()
    {
        return weaponType;
    }

    public GameObject GetProjectile()
    {
        return projectile;
    }

    public GlobalHelpers.AttackData GetAttackData()
    {
        return attackData;
    }

    public void SetAttackData(GlobalHelpers.AttackData t_attackData)
    {
        attackData = t_attackData;
    }

    public void SetInstantiatedGameObject(GameObject InstantiatedGameObject)
    {
        this.InstantiatedGameObject = InstantiatedGameObject;
    }

    public GameObject GetInstantiatedGameObject()
    {
        return this.InstantiatedGameObject;
    }

    public void SetIsProjectileWeapon(bool isProjectileWeapon)
    {
        this.isProjectileWeapon = isProjectileWeapon;
    }

    public void SetIsProjectileWeaponBasedOnWeaponType()
    {
        if (weaponCategories == WeaponCategories.Projectile)
        {
            isProjectileWeapon = true;
        }
    }

    public bool GetIsProjectileWeapon()
    {
        return this.isProjectileWeapon;
    }

    public void SetIsItemExplosive(bool isItemExplosiveIn)
    {
        attackData.SetIsExplosive(isItemExplosiveIn);
    }

    public void SetArrowUses(GlobalHelpers.ArrowUses arrowUses)
    {
        this.arrowUses = arrowUses;
        switch (arrowUses)
        {
            case ArrowUses.None:
                break;
            case ArrowUses.Climable:
                areClimable = true;
                break;
        }
    }

    public void SetAreClimable(bool areClimable)
    {
        this.areClimable = areClimable;
    }

    public bool GetCanReload()
    {
        return this._canReload;
    }

    public bool GetAreClimable()
    {
        return areClimable;
    }

    public Slot GetCurrentSlot()
    {
        return currentSlot;
    }

    public int GetITemAmount()
    {
        return amount;
    }

    public GlobalHelpers.ArrowUses GetArrowUses()
    {
        return arrowUses;
    }

    public GlobalHelpers.ArmourStates GetArmourStates()
    {
        return armourStates;
    }

    public GlobalHelpers.WeaponStates GetWeaponStates()
    {
        return weaponStates;
    }

    public GlobalHelpers.ItemType GetItemType()
    {
        return itemType;
    }

    public bool GetIsItemGun()
    {
        if (itemType == GlobalHelpers.ItemType.MachineGun ||
            itemType == GlobalHelpers.ItemType.ShotGun ||
            itemType == GlobalHelpers.ItemType.Pistol ||
            itemType == GlobalHelpers.ItemType.Revolver ||
            itemType == GlobalHelpers.ItemType.HeavyPistol)
        {
            return true;
        }
        return false;
    }

    public enum ItemDamageReductions
    {
        None,
        LongFallReduction,
        FireDamageReduction,
        IceSpeedReduction,
        ProjectileDamageReduction,
        SharpItemDamageReduction
    }
    public ItemDamageReductions _itemDamageReductions = ItemDamageReductions.None;

    void CheckItemTypeAndReductions()
    {
        itemDmageReduction = 0.0f;
        switch (_itemDamageReductions)
        {
            case ItemDamageReductions.None:
                itemDmageReduction = 10.0f;
                break;
            case ItemDamageReductions.LongFallReduction:
                itemDmageReduction = 10.0f;
                break;
            case ItemDamageReductions.FireDamageReduction:
                itemDmageReduction = 10.0f;
                break;
        }
    }

    public GlobalHelpers.ResistancesStateValues GetResistancesStateValues()
    {
        return resistancesStateValues;
    }

    public GlobalHelpers.StateTypesResistance GetStateTypesResistance()
    {
        return stateTypesResistance;
    }

    public GlobalHelpers.ElementalEffects GetElementalEffect()
    {
        return elementalEffect;
    }

    public void SetItemLevel(GlobalHelpers.ItemLevel itemLevel)
    {
        currentLevel = itemLevel;
    }

    public void SetItemElementalEffect(GlobalHelpers.ElementalEffects t_elementalEffect)
    {
        elementalEffect = t_elementalEffect;
    }

    public void SetItemResistance(GlobalHelpers.StateTypesResistance t_itemResistance)
    {
        switch (itemType)
        {
            case GlobalHelpers.ItemType.SwordItem:

                break;
            case GlobalHelpers.ItemType.legArmour:
                resistancesStateValues = GlobalHelpers.SetResistanceStateVal(currentLevel, ref resistancesStateValues, t_itemResistance);
                break;
            case GlobalHelpers.ItemType.BowItem:

                break;
            case GlobalHelpers.ItemType.HelmetItem:
                resistancesStateValues = GlobalHelpers.SetResistanceStateVal(currentLevel, ref resistancesStateValues, t_itemResistance);
                break;
            case GlobalHelpers.ItemType.ChestItem:
                resistancesStateValues = GlobalHelpers.SetResistanceStateVal(currentLevel, ref resistancesStateValues, t_itemResistance);
                break;
        }
    }

    public void SetitemDataBasedOnLevel(GlobalHelpers.ItemType itemtype)
    {
        switch (itemType)
        {
            case GlobalHelpers.ItemType.SwordItem:
                weaponStates = GlobalHelpers.RollWeaponStates(currentLevel, itemType);
                break;
            case GlobalHelpers.ItemType.legArmour:
                armourStates = GlobalHelpers.RollArmourVal(currentLevel, itemType);
                break;
            case GlobalHelpers.ItemType.BowItem:
                weaponStates = GlobalHelpers.RollWeaponStates(currentLevel, itemType);
                break;
            case GlobalHelpers.ItemType.HelmetItem:
                armourStates = GlobalHelpers.RollArmourVal(currentLevel, itemType);
                break;
            case GlobalHelpers.ItemType.ChestItem:
                armourStates = GlobalHelpers.RollArmourVal(currentLevel, itemType);
                break;
        }
    }


    public void SetSlot(Slot slot)
    {
        //Debug.Log("Slot " + slot);
        this.currentSlot = slot;
    }

    public Sprite GetSprite()
    {
        switch (itemType)
        {
            case GlobalHelpers.ItemType.SwordItem:
                return Assets.Instance.swordSprite;
            case GlobalHelpers.ItemType.legArmour:
                return Assets.Instance.legArmour;
            case GlobalHelpers.ItemType.BowItem:
                return Assets.Instance.bowItem;
            case GlobalHelpers.ItemType.None:
                return Assets.Instance.NoItem;
            case GlobalHelpers.ItemType.ChestItem:
                return Assets.Instance.chestArmour;
            case GlobalHelpers.ItemType.HelmetItem:
                return Assets.Instance.helmetItem;
            case GlobalHelpers.ItemType.FireArrowItem:
                return Assets.Instance.fireArrowItem;
            case GlobalHelpers.ItemType.StoneArrowItem:
                return Assets.Instance.stoneArrowItem;
            case GlobalHelpers.ItemType.AirArrowItem:
                return Assets.Instance.airArrowItem;
            case GlobalHelpers.ItemType.WaterArrowItem:
                return Assets.Instance.waterArrowItem;
            case GlobalHelpers.ItemType.PoisonArrowItem:
                return Assets.Instance.poisonArrowItem;
            case GlobalHelpers.ItemType.StandardArrow:
                return Assets.Instance.standardArrowItem;
            case GlobalHelpers.ItemType.MachineGun:
                return Assets.Instance.machineGunItem;
            case GlobalHelpers.ItemType.ShotGun:
                return Assets.Instance.shotgunItem;
            case GlobalHelpers.ItemType.Pistol:
                return Assets.Instance.pistolItem;
            case GlobalHelpers.ItemType.Revolver:
                return Assets.Instance.revolverItem;
            case GlobalHelpers.ItemType.HeavyPistol:
                return Assets.Instance.heavyPistolItem;
            case GlobalHelpers.ItemType.TrackerRocketLauncher:
                return Assets.Instance.trackerRocketLauncherItem;
            case GlobalHelpers.ItemType.RocketLauncher:
                return Assets.Instance.rocketLauncherItem;
            case GlobalHelpers.ItemType.Sniper:
                return Assets.Instance.sniperItem;
        }
        return null;
    }

    public Color GetColor()
    {
        switch (itemType)
        {
            case GlobalHelpers.ItemType.SwordItem:
                return new Color(0, 0, 0);
            case GlobalHelpers.ItemType.legArmour:
                return new Color(0, 0, 0);
            case GlobalHelpers.ItemType.BowItem:
                return new Color(0, 0, 0);
            default:
                return new Color(0, 0, 0);
        }
    }

    public bool isStackable()
    {
        switch (itemType)
        {
            case GlobalHelpers.ItemType.SwordItem:
                return false;
            case GlobalHelpers.ItemType.legArmour:
                return false;
            case GlobalHelpers.ItemType.BowItem:
                return false;
            case GlobalHelpers.ItemType.FireArrowItem:
                return true;
            case GlobalHelpers.ItemType.StoneArrowItem:
                return true;
            case GlobalHelpers.ItemType.AirArrowItem:
                return true;
            case GlobalHelpers.ItemType.WaterArrowItem:
                return true;
            case GlobalHelpers.ItemType.PoisonArrowItem:
                return true;
            case GlobalHelpers.ItemType.StandardArrow:
                return true;
            default:
                return false;
        }
    }
}

