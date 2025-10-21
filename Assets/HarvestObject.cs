using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GlobalHelpers;

namespace Laois
{
    public class HarvestObject : MonoBehaviour
    {
        [SerializeField] WorldObjectDataSO worldObjectDataSO;
        public SliderBar harvestBar = null;

        float currentHarvestValue = 100.0f;

        // Start is called before the first frame update
        void Start()
        {
            harvestBar = GameReferences.GameReferencesInstance.HarvestSliderBar;
        }

        public void Harvest()
        {
            if (worldObjectDataSO.CanBeHarvested)
            {
                if (currentHarvestValue > 0.0f)
                {
                    ToolbarManager toolbarManager = GameReferences.GameReferencesInstance.Player.GetComponent<ToolbarManager>();
                    if (toolbarManager != null)
                    {
                        Item selectedToolBarItem = toolbarManager.GetItemSelected();
                        if (selectedToolBarItem != null) 
                        {
                            float damageToDeal = 5.0f;

                            WeaponType selectedWeaponType = selectedToolBarItem.GetWeaponType();
                            if (selectedWeaponType == worldObjectDataSO.weaponType)
                            {
                                damageToDeal = GlobalHelpers.RollStatesByLevel
                                    (selectedToolBarItem.currentLevel).Damage;
                            }
                            else
                            {
                                damageToDeal = GlobalHelpers.RollStatesByLevel
                                    (selectedToolBarItem.currentLevel).Damage / 2;
                            }


                            currentHarvestValue -= damageToDeal;
                            //DoDamageFlash();
                            Instantiate(Assets.Instance.harvestEffect, transform.position, Quaternion.identity);
                            if (harvestBar != null)
                            {
                                harvestBar.SetSlider((int)currentHarvestValue);
                            }
                        }
                    }
                }
            }
        }

    
    }
}
