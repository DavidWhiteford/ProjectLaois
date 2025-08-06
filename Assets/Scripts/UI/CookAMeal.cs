using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CookAMeal : MonoBehaviour
{
    public string _mealWanted = "";
    public InventoryCraftingMenu _inventoryCraftingMenu;
    int _mealWantedIndex = 0;
    public TimeOfDayController _timeOfDayController;
    public bool _mealCreated = false;

    //public bool GetAMeal()
    //{
    //    int ArraySize = _inventoryCraftingMenu.GetRecipes().Length;
    //    int RandomArrayIndex = Random.Range(0, ArraySize);
    //    _mealWanted = _inventoryCraftingMenu.GetRecipes()[RandomArrayIndex];
    //    if(_mealWanted != "")
    //    {
    //        return true;
    //    }
    //    return false;
    //}
    public void CheckMealWanted(string t_mealCreated)
    {
        if(t_mealCreated == _mealWanted)
        {
            _mealCreated = true;
        }
        _mealCreated = false;
    }
    public void AdvanceTimeOnComplete()
    {
        if (_mealCreated)
        {
            _timeOfDayController.SetTimeToAdd(4, 0, 0);
        }
        this.gameObject.SetActive(false);
    }
    public void OpenMenu()
    {
        if(!_mealCreated)
        {
            this.gameObject.SetActive(true);
        }
    }
    public void SetCustomerArea(bool t_isAtWork)
    {
        if(t_isAtWork)
        {

        }
    }
}
