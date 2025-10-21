using System;
using System.Collections.Generic;
using Laois;
using UnityEngine;
using static GlobalHelpers;

public class ToolbarManager : MonoBehaviour
{
    public ToolbarManager Instance { get; private set; }

    public event Action OnSelectedSlotChanged;

    public CraftingManager _craftingManager;
    AttackComponent attackComponent;
    public List<Slot> _toolBarSlots;
    [SerializeField] Slot _equippedProjectileSlot;
    Slot _selectedSlot = null;
    public int _slotPressed = 0;

    public GameObject _originalImage;
    public int _slotVal = 100;
    public GameObject _toolBar;

    GameObject playerWeaponObject;
    GameObject playerGunObject;

    PlayerCameraController playerCameraController;

    Item _heldItem;
    /// <summary>
    /// Debugging
    /// </summary>
    public Item item;
    public Item swordItem;
    // Start is called before the first frame update
    private void Awake()
    {
        // Simple Singleton setup
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    void Start()
    {
        playerCameraController = GameObject.FindGameObjectWithTag("PlayerCam").GetComponent<PlayerCameraController>();
        playerWeaponObject = GameObject.FindGameObjectWithTag("Weapon").gameObject;
        _heldItem = null;
        attackComponent = GetComponent<AttackComponent>();
        //PlaceItemInToolBar(0, item);
        //PlaceItemInToolBar(1, swordItem);
    }

    private void OnEnable()
    {
        OnSelectedSlotChanged += UseItemInToolBar;
    }

    private void OnDisable()
    {
        OnSelectedSlotChanged -= UseItemInToolBar;
    }

    public Slot GetProjectileForProjectileSlot()
    {
        return _equippedProjectileSlot;
    }

    public GlobalHelpers.WeaponCategories GetWeaponCategory()
    {
        if (_heldItem != null)
        {
            return _heldItem.GetWeaponCategories();
        }
        return WeaponCategories.None;
    }

    public GlobalHelpers.AttackData GetCurrentItemAttackData()
    {
        if (_heldItem != null)
        {
            return _heldItem.GetAttackData();
        }
        return null;
    }

    public void DeleteGunGameObject()
    {
        Destroy(playerGunObject);
        playerGunObject = null;
    }

    public Item GetItemSelected()
    {
        return _heldItem;
    }

    // Update is called once per frame
    void Update()
    {
        CheckIfHotKeyPressed();

        //if (_heldItem != null && _heldItem.ammoType != AmmoType.None && _heldItem.GetIsItemGun())
        //{
        //    CheckPressedR(_heldItem.ammoType);
        //}
    }

    public Item GetItemAtSelectedSlot()
    {
        if (_toolBarSlots[_slotPressed].GetItemStored() != null)
        {
            Debug.Log("toolBarSlots GetItemStored()" + _toolBarSlots[_slotPressed].GetItemStored().ToString());
        }
        return _toolBarSlots[_slotPressed].GetItemStored();
    }

    public void UseItemInToolBar()
    {
        if (_slotVal == 100)
        {
            return;
        }

        _selectedSlot = _toolBarSlots[_slotVal];

        if (_selectedSlot.GetHasItem())
        {
            _heldItem = _selectedSlot.GetItemStored();
            if (_heldItem._isEdible)
            {
                GameReferences.GameReferencesInstance.PlayerClass.healthComponent.IncreaseHealth(_selectedSlot.GetItemStored()._itemFoodVal);
                //_playerController.GetInventoryCraftingMenu().RemoveItem(_selectedSlot.GetItemStored());
                _selectedSlot.itemImage = null;
                _selectedSlot.itemImage.gameObject.SetActive(false);
                _slotVal = 100;
                _selectedSlot.ClearItem();
                _heldItem = null;
            }
            else if (_heldItem.canBeUsedInToolBar)
            {
                for (int i = 0; i < _toolBarSlots.Count; i++)
                {
                    if (i != _slotVal)
                    {
                        if (_toolBarSlots[i].GetItemStored() != null && _toolBarSlots[i].GetItemStored().GetInstantiatedGameObject() != null)
                        {
                            _toolBarSlots[i].GetItemStored().GetInstantiatedGameObject().SetActive(false);
                        }
                    }
                    else
                    {
                        if (_toolBarSlots[i].GetItemStored() != null && _toolBarSlots[i].GetItemStored().GetInstantiatedGameObject() != null)
                        {
                            _toolBarSlots[i].GetItemStored().GetInstantiatedGameObject().SetActive(true);
                        }
                    }
                    if (_heldItem != null && attackComponent && IsWeapon(_heldItem.itemType))
                    {
                        attackComponent.SetWeaponType();
                        attackComponent.SetLastFiredTime(0.0f);
                        playerCameraController.SetCurrentEquippedWeapon(_heldItem.GetWeaponCategories());
                    }
                }
                _slotVal = 100;
            }
        }
    }


    void CheckIfHotKeyPressed()
    {
        if(!_craftingManager.GetInventoryMenuActive() && !_craftingManager.GetCraftingMenuActive())
        {
            if (Input.anyKeyDown)
            {
                switch (Input.inputString)
                {
                    case "1": 
                        _slotVal = 0;
                        _slotPressed = 0;
                        OnSelectedSlotChanged?.Invoke();
                        break;
                    case "2":
                        _slotVal = 1;
                        _slotPressed = 2;
                        OnSelectedSlotChanged?.Invoke();
                        break;
                    case "3":
                        _slotVal = 2;
                        _slotPressed = 6;
                        OnSelectedSlotChanged?.Invoke();
                        break;
                    case "4":
                        _slotVal = 3;
                        _slotPressed = 3;
                        OnSelectedSlotChanged?.Invoke();
                        break;
                    case "5":
                        _slotVal = 4;
                        _slotPressed = 4;
                        OnSelectedSlotChanged?.Invoke();
                        break;
                    case "6":
                        _slotVal = 5;
                        _slotPressed = 5;
                        OnSelectedSlotChanged?.Invoke();
                        break;
                    case "7":
                        _slotVal = 6;
                        _slotPressed = 6;
                        OnSelectedSlotChanged?.Invoke();
                        break;
                    case "8":
                        _slotVal = 7;
                        _slotPressed = 7;
                        OnSelectedSlotChanged?.Invoke();
                        break;
                }
            }
        }

    }

    
}
