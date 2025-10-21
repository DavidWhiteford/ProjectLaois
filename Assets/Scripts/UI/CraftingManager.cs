using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using Laois;

public class CraftingManager : MonoBehaviour
{
    [SerializeField] GameObject canvasObject;

    public GameObject _craftingMenu;
    public GameObject _inventoryMenu;
    public GameObject _statesMenu;
    public GameObject _shopMenu;
    public GameObject _cookingMenu;
    public GameObject _fridgeMenu;
    public GameObject _gameUi;
    public GameObject _pauseGameMenu;
    public GameObject _deathMenu;
    public GameObject _saveGameWarning;
    public GameObject _optionsMenu;

    public TimeOfDayController _TimeOfDayController;
    public InventoryCraftingMenu _inventoryCraftingMenu;

    private void Start()
    {
        ActiveCanvas();
    }

    private void ActiveCanvas()
    {
        canvasObject.SetActive(true);
    }


    public void CloseMenuButton(GameObject menuObject)
    {
        menuObject.SetActive(false);
        _statesMenu.SetActive(false);
    }

    public void RestartLevel()
    {
        int respawnCost = 20;
        MoneyController moneyController = GameReferences.GameReferencesInstance.PlayerClass.GetComponent<MoneyController>();
        if (moneyController)
        {
            if (moneyController.GetPlayerMoney() >= respawnCost)
            {
                moneyController.SetPlayerMoney(moneyController.GetPlayerMoney() - respawnCost); 

                _deathMenu.SetActive(false);
                PlayerCheckpointController playerCheckpointController = 
                    GameReferences.GameReferencesInstance.PlayerClass.GetComponent<PlayerCheckpointController>();

                if (playerCheckpointController != null)
                {
                    playerCheckpointController.SetPlayerTransformToCheckpointTransform();
                }

                HealthComponent healthComponent = GameReferences.GameReferencesInstance.PlayerClass.GetComponent<HealthComponent>();
                if (healthComponent != null)
                {
                    healthComponent.ResetHealth();
                    GameReferences.GameReferencesInstance.PlayerClass.GetComponent<Animator>().SetTrigger("Respawn"); 
                }
            }
            else
            {
                //Reset to Level Menu when implemented!!!!!!!!!!!!!!!!!!!!!!!!
            }
        }
        
        //Here some save data for the last level, like money, weapons, ArrowCounts, Inventory will have to be loaded
    }

    public void SetActiveDeathMenu()
    {
        _deathMenu.SetActive(true);
        //_TimeOfDayController.SetPauseTime(true);
    }

    public void SetActivateConstructionUi()
    {
        _pauseGameMenu.SetActive(false);
        //_TimeOfDayController.SetPauseTime(true);

    }
    public void SetActivateGameUi()
    {
        _pauseGameMenu.SetActive(true);
        _TimeOfDayController.SetPauseTime(false);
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
        //_craftingMenu.SetActive(true);
        //_TimeOfDayController.SetPauseTime(true);
    }

    public void SetDeactivateCraftingMenu()
    {
        _inventoryMenu.SetActive(false);
        //_craftingMenu.SetActive(false);
        //_TimeOfDayController.SetPauseTime(false);
        _statesMenu.SetActive(false);
    }

    public void SetIsFrigeActivate(bool _isActive)
    {
        _inventoryMenu.SetActive(_isActive);
        _fridgeMenu.SetActive(_isActive);
        _TimeOfDayController.SetPauseTime(_isActive);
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
    ///
    // Pause Menu Button Actions
    ///

    public void OnHoverQuitButtons(bool IsHovered)
    {
        _saveGameWarning.SetActive(IsHovered);
    }

    public void Resume()
    {

    }

    public void QuitToMainMenu()
    {
        SceneManager.LoadScene("MainMenu", LoadSceneMode.Additive);
    }

    public void SaveGame()
    {

    }

    public void LoadGame()
    {

    }

    public void QuitGame()
    {
        Application.Quit();
    }

    public void OpenOptions()
    {
        _optionsMenu.SetActive(true);
        _TimeOfDayController.SetPauseTime(true);
    }

    public void CloseOptions()
    {
        _optionsMenu.SetActive(false);
        _TimeOfDayController.SetPauseTime(false);
    }

}
