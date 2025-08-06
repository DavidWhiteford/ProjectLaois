using UnityEngine;
using TMPro;
using static GlobalHelpers;
public class Loot_Controller : MonoBehaviour
{
    [SerializeField] GameObject moneyOject;

    InventoryCraftingMenu inventoryCraftingMenu;

    EnemyAttackComponent enemyAttackComponent;

    // Start is called before the first frame update
    void Start()
    {
        enemyAttackComponent = GetComponent<EnemyAttackComponent>();
        inventoryCraftingMenu = new InventoryCraftingMenu();
        if (inventoryCraftingMenu != null)
        {
            SetLootItemsBasedOnType();
        }
    }

    public InventoryCraftingMenu GetInventoryCraftingMenu()
    {
        return inventoryCraftingMenu;
    }

    void SetLootItemsBasedOnType()
    {
        //switch (enemyAttackComponent.GetEnemyType())
        //{
        //    case GlobalHelpers.EnemyType.zombie:
        //        inventoryCraftingMenu.AddItem(new Item(GlobalHelpers.itemTextType.Armour, GlobalHelpers.ItemType.HelmetItem,
        //            1, 0, Item.SlotType.ArmourSlot, GlobalHelpers.ItemLevel.Lvl1, WeaponType.None, false, GlobalHelpers.ElementalEffects.None,
        //            GlobalHelpers.StateTypesResistance.None));
        //        break;
        //    case GlobalHelpers.EnemyType.zombieBoss:
        //        inventoryCraftingMenu.AddItem(new Item(GlobalHelpers.itemTextType.Armour, GlobalHelpers.ItemType.ChestItem,
        //             1, 0, Item.SlotType.ArmourSlot, GlobalHelpers.ItemLevel.Lvl2, WeaponType.None, false, GlobalHelpers.ElementalEffects.None,
        //             GlobalHelpers.StateTypesResistance.MeleeResistance));
        //        break;
        //    case GlobalHelpers.EnemyType.skeleton:
        //        inventoryCraftingMenu.AddItem(new Item(GlobalHelpers.itemTextType.Weapon, GlobalHelpers.ItemType.StandardArrow,
        //            10, 10, Item.SlotType.ArrowSlot, GlobalHelpers.ItemLevel.Lvl1, WeaponType.None, false, GlobalHelpers.ElementalEffects.None,
        //            GlobalHelpers.StateTypesResistance.None));
        //        break;
        //    case GlobalHelpers.EnemyType.beetle:
        //        break;
        //    case GlobalHelpers.EnemyType.spiker:

        //        break;
        //    case GlobalHelpers.EnemyType.slim:

        //        break;
        //    case GlobalHelpers.EnemyType.flying:

        //        break;
        //    case GlobalHelpers.EnemyType.flyingEye:

        //        break;
        //    case GlobalHelpers.EnemyType.flyingBoss:
        //        inventoryCraftingMenu.AddItem(new Item(GlobalHelpers.itemTextType.Armour, GlobalHelpers.ItemType.HelmetItem,
        //            1, 0, Item.SlotType.ArmourSlot, GlobalHelpers.ItemLevel.Lvl1, WeaponType.None, false, GlobalHelpers.ElementalEffects.Air,
        //            GlobalHelpers.StateTypesResistance.FallDamageResistance));
        //        inventoryCraftingMenu.AddItem(new Item(GlobalHelpers.itemTextType.Weapon, GlobalHelpers.ItemType.StandardArrow,
        //            10, 10, Item.SlotType.ArrowSlot, GlobalHelpers.ItemLevel.Lvl1, WeaponType.None, false, GlobalHelpers.ElementalEffects.None,
        //            GlobalHelpers.StateTypesResistance.None));
        //        break;
        //    case GlobalHelpers.EnemyType.dragonBoss:

        //        break;
        //    case GlobalHelpers.EnemyType.mushroomBoss:
        //        inventoryCraftingMenu.AddItem(new Item(GlobalHelpers.itemTextType.Armour, GlobalHelpers.ItemType.legArmour,
        //             1, 0, Item.SlotType.ArmourSlot, GlobalHelpers.ItemLevel.Lvl3, WeaponType.None, false, GlobalHelpers.ElementalEffects.Poison,
        //             GlobalHelpers.StateTypesResistance.None));
        //        break;
        //    case GlobalHelpers.EnemyType.fireSkeletonBoss:
        //        inventoryCraftingMenu.AddItem(new Item(GlobalHelpers.itemTextType.Weapon, GlobalHelpers.ItemType.FireArrowItem,
        //            15, 15, Item.SlotType.ArrowSlot, GlobalHelpers.ItemLevel.Lvl1, WeaponType.None, false, GlobalHelpers.ElementalEffects.Fire,
        //            GlobalHelpers.StateTypesResistance.FireResisitance));
        //        inventoryCraftingMenu.AddItem(new Item(GlobalHelpers.itemTextType.Armour, GlobalHelpers.ItemType.HelmetItem,
        //             1, 0, Item.SlotType.ArmourSlot, GlobalHelpers.ItemLevel.Lvl4, WeaponType.None, false, GlobalHelpers.ElementalEffects.Fire,
        //             GlobalHelpers.StateTypesResistance.FireResisitance));
        //        break;
        //    case GlobalHelpers.EnemyType.skeletonBoss:
        //        inventoryCraftingMenu.AddItem(new Item(GlobalHelpers.itemTextType.Weapon, GlobalHelpers.ItemType.BowItem,
        //            1, 0, Item.SlotType.ToolBarSlot, GlobalHelpers.ItemLevel.Lvl4, WeaponType.Bow, true, GlobalHelpers.ElementalEffects.None,
        //        GlobalHelpers.StateTypesResistance.RangeResitance));

        //        inventoryCraftingMenu.AddItem(new Item(GlobalHelpers.itemTextType.Weapon, GlobalHelpers.ItemType.StandardArrow,
        //             15, 15, Item.SlotType.ArrowSlot, GlobalHelpers.ItemLevel.Lvl4, WeaponType.None, false, GlobalHelpers.ElementalEffects.None,
        //             GlobalHelpers.StateTypesResistance.None));
        //        break;
        //}

    }

    public GameObject GetCoinGameObject()
    {
        return moneyOject;
    }
}
