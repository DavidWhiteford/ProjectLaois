using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class MenuManager : MonoBehaviour
{
    public GameObject _craftingMenu;
    public GameObject _inventoryMenu;
    public GameObject _shopMenu;
    public GameObject _cookingMenu;
    public GameObject _ConstructionUi;
    public GameObject _gameUi;
    public GameObject _pauseGameMenu;
    public GameObject _GameoverMenu;
    public GameObject _buyPropertyMenu;
    public GameObject _constructionArea;
    public TimeOfDayController _TimeOfDayController;
    public InventoryCraftingMenu _inventoryCraftingMenu;

    public void SetActivateConstructionUi()
    {
        _ConstructionUi.SetActive(true);
        _constructionArea.SetActive(true);
        _gameUi.SetActive(false);
        _pauseGameMenu.SetActive(false);
        _TimeOfDayController.SetPauseTime(true);
    }
    public void SetActivateGameUi()
    {
        _ConstructionUi.SetActive(false);
        _gameUi.SetActive(true);
        _pauseGameMenu.SetActive(true);
        _TimeOfDayController.SetPauseTime(false);
        _constructionArea.SetActive(false);
    }
    /// <summary>
    /// Set and Get the activation of the Pause Menu
    /// </summary>
    public void SetActivatePauseMenu()
    {
        _pauseGameMenu.SetActive(true);
        _TimeOfDayController.SetPauseTime(true);
    }
    public void SetDeActivatePauseMenu()
    {
        _pauseGameMenu.SetActive(false);
        _TimeOfDayController.SetPauseTime(false);
    }

    public void SetActiveGameOverScreen()
    {
        _GameoverMenu.SetActive(false);
        _TimeOfDayController.SetPauseTime(false);
    }

    public void SetDeActiveGameOverScreen()
    {
        _GameoverMenu.SetActive(false);
        _TimeOfDayController.SetPauseTime(false);
    }

    public bool GetPauseMenuActive()
    {
        if(_pauseGameMenu.activeSelf)
        {
            return true;
        }
        else
        {
            return false;
        }  
    }
    /// <summary>
    /// Activate the crafting menu 
    /// </summary>
    /// <param name="_isAtfridge"></param>
    public void SetActivateCraftingMenu(bool _isAtfridge)
    {
        _inventoryMenu.SetActive(true);
        _craftingMenu.SetActive(true);
        _TimeOfDayController.SetPauseTime(true);
    }
    public void SetDeactivateCraftingMenu()
    {
        _inventoryMenu.SetActive(false);
        _craftingMenu.SetActive(false);
        _TimeOfDayController.SetPauseTime(false);
    }

    public void SetActivateCookingMenu()
    {
        _inventoryMenu.SetActive(true);
        _cookingMenu.SetActive(true);
        _TimeOfDayController.SetPauseTime(true);
    }
 
    public void SetDeActivateCookingMenu()
    {
        _inventoryMenu.SetActive(false);
        _cookingMenu.SetActive(false);
        _TimeOfDayController.SetPauseTime(false);
    }

    public void SetActivateBuyPropertyMenu(GameObject t_propertyGameObject = null)
    {
        _buyPropertyMenu.SetActive(true);
        _constructionArea.SetActive(true);
        _TimeOfDayController.SetPauseTime(false);
    }
    public void SetDeActivateBuyPropertyMenu()
    {
        _buyPropertyMenu.SetActive(false);
        _constructionArea.SetActive(false);
        _TimeOfDayController.SetPauseTime(false);
    }
    public void ActivateShopMenu()
    {  
        _shopMenu.SetActive(true);
        _TimeOfDayController.SetPauseTime(true);
    }
    public void SetDeactivateShopMenu()
    {
        _shopMenu.SetActive(false);
        _TimeOfDayController.SetPauseTime(false);
    }
    public bool GetCraftingMenuActive()
    {
        bool _isMenuActive = false;
        if(_craftingMenu.activeInHierarchy == true)
        {
            _isMenuActive = true;
        }
        else
        {
            _isMenuActive = false;
        }
        return _isMenuActive;
    }
    public bool GetInventoryMenuActive()
    {
        bool _isMenuActive = false;
        if (_inventoryMenu.activeInHierarchy == true)
        {
            _isMenuActive = true;
        }
        else
        {
            _isMenuActive = false;
        }
        return _isMenuActive;
    }
}
