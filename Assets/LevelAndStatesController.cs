using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelAndStatesController : MonoBehaviour
{
    [SerializeField] GlobalHelpers.PlayerLootLevel lootLevel;

    public GlobalHelpers.PlayerLootLevel GetLootLevel()
    {
        return lootLevel;
    }

    GlobalHelpers.ItemLevel CheckPlayerLootLevel(GlobalHelpers.PlayerLootLevel playerLootLevel)
    {
        switch (playerLootLevel)
        {
            case GlobalHelpers.PlayerLootLevel.Lvl1:
                return GlobalHelpers.ItemLevel.Lvl1;
            case GlobalHelpers.PlayerLootLevel.Lvl2:
                return GlobalHelpers.ItemLevel.Lvl2;
            case GlobalHelpers.PlayerLootLevel.Lvl3:
                return GlobalHelpers.ItemLevel.Lvl3;
            case GlobalHelpers.PlayerLootLevel.Lvl4:
                return GlobalHelpers.ItemLevel.Lvl4;
            case GlobalHelpers.PlayerLootLevel.Lvl5:
                return GlobalHelpers.ItemLevel.Lvl5;
            default:
                return GlobalHelpers.ItemLevel.None;
        }
    }
    public void SetUpArmourStates()
    {
        GlobalHelpers.ArmourStates chestArmourStates = GlobalHelpers.RollArmourVal(CheckPlayerLootLevel(lootLevel), GlobalHelpers.ItemType.ChestItem);
        GlobalHelpers.ArmourStates legArmourStates = GlobalHelpers.RollArmourVal(CheckPlayerLootLevel(lootLevel), GlobalHelpers.ItemType.legArmour);
        GlobalHelpers.ArmourStates helmetArmourStates = GlobalHelpers.RollArmourVal(CheckPlayerLootLevel(lootLevel), GlobalHelpers.ItemType.HelmetItem);

        HealthComponent healthComponent = GetComponent<HealthComponent>();
        if (healthComponent != null)
        {
            healthComponent.IncreaseSetArmourStates(legArmourStates);
            healthComponent.IncreaseSetArmourStates(chestArmourStates);
            healthComponent.IncreaseSetArmourStates(helmetArmourStates);
        }
    }

    public void SetResistanceState()
    {

    }

}
