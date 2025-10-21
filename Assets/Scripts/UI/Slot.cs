using System.Collections.Generic;
using Laois;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using static GlobalHelpers;


public class Slot : MonoBehaviour, IDropHandler, IPointerEnterHandler, IPointerExitHandler
{
    Item itemStored = null;
    public Image itemImage;

    [SerializeField] List<TextMeshProUGUI> stateArmourTexts = new List<TextMeshProUGUI>();
    [SerializeField] List<TextMeshProUGUI> effectsInfoPopupTexts = new List<TextMeshProUGUI>();
    [SerializeField] Image elementalResistanceImage;
    public GameObject effectsInfoPopup;
    [SerializeField] TextMeshProUGUI elementalResistanceString;

    public GlobalHelpers.SlotType slotType = GlobalHelpers.SlotType.None;
    bool hasItem = false;

    public enum SlotButtonType
    {
        None,
        Clickable,
        Dragable,
    }
    public SlotButtonType slotButtonType = SlotButtonType.None;

    public void SetItem(Item item)
    {
        this.itemStored = item;
    }

    public Item GetItemStored()
    {
        return itemStored;
    }

    public bool GetHasItem()
    {
        return hasItem;
    }

    public void ClearItem()
    {
        itemStored = null;
    }

    public GlobalHelpers.SlotType GetSlotType()
    {
        return slotType;
    }

    public void OnDrop(PointerEventData eventData)
    {
        if (eventData.pointerDrag != null)
        {
            Item item = eventData.pointerDrag.gameObject.GetComponent<DragDrop>().GetItem();

            if (item != null)
            {
                if (!hasItem)
                {
                    if (slotType == GlobalHelpers.SlotType.Helmet || slotType == GlobalHelpers.SlotType.Chest ||
                        slotType == GlobalHelpers.SlotType.Legs || slotType == GlobalHelpers.SlotType.Toolbar ||
                        slotType == GlobalHelpers.SlotType.Arrows)
                    {
                        if (CheckItemValid(eventData))
                        {
                            //Remove item from Inventory and add as a equipment item, manages image of item etc
                            itemStored = item;
                            itemImage.gameObject.SetActive(true);
                            itemImage.sprite = eventData.pointerDrag.gameObject.GetComponent<DragDrop>().GetCurrentItemImage().sprite;
                            eventData.pointerDrag.gameObject.GetComponent<DragDrop>().GetCurrentItemImage().gameObject.SetActive(false);

                            if (slotType == GlobalHelpers.SlotType.Toolbar)
                            {
                                GameObject playerWeaponObject = GameObject.FindGameObjectWithTag("Weapon").gameObject;
                                if (playerWeaponObject != null)
                                {
                                    CreateItemWeaponObject(playerWeaponObject, itemStored.GetGameObjectToInstantiateForItem());
                                }
                            }
                            TextMeshProUGUI arrowCountString = gameObject.transform.GetChild(1).gameObject.GetComponent<TextMeshProUGUI>();
                            if (arrowCountString != null)
                            {
                                arrowCountString.text = itemStored.GetITemAmount().ToString();
                            }

                            hasItem = true;

                            Player player = GameReferences.GameReferencesInstance.Player.GetComponent<Player>();
                            if (player)
                            {
                                if (!item.isStackable())
                                {
                                    player.GetInventoryCraftingMenu().RemoveItem(item);
                                }
                                else
                                {
                                    player.GetInventoryCraftingMenu().MoveItemFromInventoryToEquipped(item);
                                }

                                if (CheckItemIsArmour())
                                {
                                    player.GetComponent<HealthComponent>().IncreaseSetArmourStates(itemStored.GetArmourStates());
                                    player.GetComponent<HealthComponent>().IncreaseResistancesStates(itemStored.GetResistancesStateValues());
                                }
                                else if (CheckItemIsWeapon())
                                {

                                }
                            }
                        }
                        else
                        {
                            ResetToInventory(eventData);
                        }
                    }
                    else if (slotType == GlobalHelpers.SlotType.Inventory)
                    {
                        ResetToInventory(eventData);
                    }
                }

            }

        }
    }

    bool CheckItemIsArmour()
    {
        if (itemStored.itemType == GlobalHelpers.ItemType.legArmour || itemStored.itemType == GlobalHelpers.ItemType.HelmetItem
          || itemStored.itemType == GlobalHelpers.ItemType.ChestItem)
        {
            return true;
        }
        return false;
    }

    bool CheckItemIsWeapon()
    {
        if (itemStored.itemType == GlobalHelpers.ItemType.SwordItem || itemStored.itemType == GlobalHelpers.ItemType.BowItem)
        {
            return true;
        }
        return false;
    }


    void ResetToInventory(PointerEventData eventData)
    {
        //On hover overInventorySlot then reset to original slot transform
        Transform parentTransform = eventData.pointerDrag.gameObject.transform.parent;
        eventData.pointerDrag.gameObject.transform.position = parentTransform.position;
    }

    bool CheckItemValid(PointerEventData eventData)
    {
        switch (slotType)
        {
            case GlobalHelpers.SlotType.Helmet:
                if (eventData.pointerDrag.gameObject.GetComponent<DragDrop>().itemType == GlobalHelpers.ItemType.HelmetItem)
                {
                    return true;
                }
                return false;
            case GlobalHelpers.SlotType.Chest:
                if (eventData.pointerDrag.gameObject.GetComponent<DragDrop>().itemType == GlobalHelpers.ItemType.ChestItem)
                {
                    return true;
                }
                return false;
            case GlobalHelpers.SlotType.Legs:
                if (eventData.pointerDrag.gameObject.GetComponent<DragDrop>().itemType == GlobalHelpers.ItemType.legArmour)
                {
                    return true;
                }
                return false;
            case GlobalHelpers.SlotType.Toolbar:
                if (eventData.pointerDrag.gameObject.GetComponent<DragDrop>().GetItem().slotType == Item.SlotType.ToolBarSlot)
                {
                    return true;
                }
                return false;
            case GlobalHelpers.SlotType.Arrows:
                if (eventData.pointerDrag.gameObject.GetComponent<DragDrop>().itemType == GlobalHelpers.ItemType.FireArrowItem || eventData.pointerDrag.gameObject.GetComponent<DragDrop>().itemType == GlobalHelpers.ItemType.WaterArrowItem ||
                    eventData.pointerDrag.gameObject.GetComponent<DragDrop>().itemType == GlobalHelpers.ItemType.AirArrowItem || eventData.pointerDrag.gameObject.GetComponent<DragDrop>().itemType == GlobalHelpers.ItemType.StoneArrowItem ||
                    eventData.pointerDrag.gameObject.GetComponent<DragDrop>().itemType == GlobalHelpers.ItemType.PoisonArrowItem || eventData.pointerDrag.gameObject.GetComponent<DragDrop>().itemType == GlobalHelpers.ItemType.StandardArrow)
                {
                    return true;
                }
                return false;
        }
        return false;
    }

    void CreateItemWeaponObject(GameObject playerChildWeaponObject, GameObject gameObjectToInstantiateForItem)
    {
        GameObject playerWeaponObject = null;
        playerWeaponObject = Instantiate(gameObjectToInstantiateForItem, playerChildWeaponObject.transform);

        GetItemStored().SetInstantiatedGameObject(playerWeaponObject);
        playerWeaponObject.SetActive(false);
    }

    void PlaceGunToGrip(GameObject playerGunObject, GameObject playerWeaponObject)
    {
        Transform gripTransform = playerGunObject.transform.Find("Grip");
        if (gripTransform)
        {
            Vector3 positionOffset = playerGunObject.transform.position - gripTransform.position;
            Quaternion rotationOffset = Quaternion.Inverse(gripTransform.rotation) * gripTransform.rotation;

            // Apply offset
            playerGunObject.transform.position = playerWeaponObject.transform.position + positionOffset;
            playerGunObject.transform.rotation = playerWeaponObject.transform.rotation * rotationOffset;
        }
    }


    public void ClearParentSlotToInventory()
    {
        if (hasItem)
        {
            if (slotType == GlobalHelpers.SlotType.Helmet || slotType == GlobalHelpers.SlotType.Chest ||
                slotType == GlobalHelpers.SlotType.Legs || slotType == GlobalHelpers.SlotType.Toolbar
                || slotType == GlobalHelpers.SlotType.Arrows)
            {
                itemImage.sprite = null;
                itemImage.gameObject.SetActive(false);
                Player player = GameReferences.GameReferencesInstance.Player.GetComponent<Player>();
                if (player)
                {
                    player.GetInventoryCraftingMenu().AddItem(GetItemStored());
                    player.GetComponent<HealthComponent>().DecreaseArmourStates(itemStored.GetArmourStates());
                    player.GetComponent<HealthComponent>().DecreaseResistancesStates(itemStored.GetResistancesStateValues());
                }
                ClearItem();
                hasItem = false;
                itemImage.transform.position = gameObject.transform.position;
                if (slotType == GlobalHelpers.SlotType.Toolbar)
                {
                    ToolbarManager toolbarManager = GetComponent<ToolbarManager>();
                    if (toolbarManager != null)
                    {
                        if (GetItemStored().GetIsItemGun())
                        {
                            GetItemStored().SetInstantiatedGameObject(null);
                            toolbarManager.DeleteGunGameObject();
                        }
                    }
                }
            }
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (itemStored != null)
        {
            effectsInfoPopup.SetActive(true);
            if (itemStored.itemTextType == GlobalHelpers.itemTextType.Armour)
            {
                stateArmourTexts[0].text = itemStored.GetArmourStates().Defence.ToString();
                stateArmourTexts[1].text = itemStored.GetArmourStates().SpeedDecrease.ToString();
                stateArmourTexts[2].text = itemStored.GetArmourStates().SpeedIncrease.ToString();
                stateArmourTexts[3].text = itemStored.GetArmourStates().PierceDefence.ToString();
                stateArmourTexts[4].text = itemStored.GetArmourStates().ElementalResistance.ToString();

                effectsInfoPopupTexts[0].text = Assets.Instance.Defence;
                effectsInfoPopupTexts[1].text = Assets.Instance.SpeedDecrease;
                effectsInfoPopupTexts[2].text = Assets.Instance.SpeedIncrease;
                effectsInfoPopupTexts[3].text = Assets.Instance.PierceDefence;
                effectsInfoPopupTexts[4].text = Assets.Instance.ElementalResistance;
            }
            else if (itemStored.itemTextType == GlobalHelpers.itemTextType.Weapon)
            {
                stateArmourTexts[0].text = itemStored.GetWeaponStates().Damage.ToString();
                stateArmourTexts[1].text = itemStored.GetWeaponStates().PierceDamage.ToString();
                stateArmourTexts[2].text = itemStored.GetWeaponStates().ElementalDamage.ToString();
                stateArmourTexts[3].text = Assets.Instance.EmptyString;
                stateArmourTexts[4].text = Assets.Instance.EmptyString;

                effectsInfoPopupTexts[0].text = Assets.Instance.Damage;
                effectsInfoPopupTexts[1].text = Assets.Instance.PierceDamage;
                effectsInfoPopupTexts[2].text = Assets.Instance.ElementalDamage;
                effectsInfoPopupTexts[3].text = Assets.Instance.EmptyString;
                effectsInfoPopupTexts[4].text = Assets.Instance.EmptyString;
            }

            switch (itemStored.GetElementalEffect())
            {
                case GlobalHelpers.ElementalEffects.Air:
                    elementalResistanceImage.sprite = Assets.Instance.AirResistanceImage;
                    elementalResistanceString.text = "Air Resistance";
                    break;
                case GlobalHelpers.ElementalEffects.Fire:
                    elementalResistanceImage.sprite = Assets.Instance.FireResistanceImage;
                    elementalResistanceString.text = "Fire Resistance";
                    break;
                case GlobalHelpers.ElementalEffects.Stone:
                    elementalResistanceImage.sprite = Assets.Instance.StoneResistanceImage;
                    elementalResistanceString.text = "Stone Resistance";
                    break;
                case GlobalHelpers.ElementalEffects.Water:
                    elementalResistanceImage.sprite = Assets.Instance.WaterResistanceImage;
                    elementalResistanceString.text = "Water Resistance";
                    break;
            }
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (itemStored != null)
        {
            //elementalResistanceImage.sprite = Assets.Instance.NoResistaceImage;
            //elementalResistanceString.text = Assets.Instance.ElementalResistance;

            //stateArmourTexts[0].text = "0";
            //stateArmourTexts[1].text = "0";
            //stateArmourTexts[2].text = "0";
            //stateArmourTexts[3].text = "0";
            //stateArmourTexts[4].text = "0";
        }
    }

}
