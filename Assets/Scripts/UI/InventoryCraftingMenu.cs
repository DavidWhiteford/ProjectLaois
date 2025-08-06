using System;
using System.Collections.Generic;

public class InventoryCraftingMenu 
{
    public event EventHandler OnItemChange;
    public int maxInventorySlots = 21;
    public int currentInventorySlots = 0;
    public List<Item> _itemList;
  
    public InventoryCraftingMenu()
    {
        _itemList = new List<Item>();
    }

    public void AddItem(Item item)
    {
        if (currentInventorySlots > maxInventorySlots)
        {
            return;
        }
        if (item != null)
        {
            if (item.isStackable())
            {
                bool itemInInventory = false;
                foreach(Item inventoryItems in _itemList)
                {
                    if(inventoryItems.itemType == item.itemType)
                    {
                        inventoryItems.amount += item.amount;
                        itemInInventory = true;
                    }
                }
                if (!itemInInventory)
                {
                    _itemList.Add(item);
                    currentInventorySlots++;
                }
            }
            else
            { 
                _itemList.Add(item);
               currentInventorySlots++;
            }
            OnItemChange?.Invoke(this, EventArgs.Empty);
        }
    }

    public void RemoveItem(Item item)
    {
        if (item.isStackable())
        {
            Item itemInInventory = null;
            foreach(Item inventoryItems in _itemList)
            {
                if (inventoryItems.itemType == item.itemType)
                {
                    inventoryItems.amount -= item.amount;
                    itemInInventory = inventoryItems;
                }
            }
            if (itemInInventory != null && itemInInventory.GetITemAmount() <= 0)
            {
                _itemList.Remove(itemInInventory);
                currentInventorySlots--;
            }
        }
        else
        {
            _itemList.Remove(item);
            currentInventorySlots--;
        }
        OnItemChange?.Invoke(this, EventArgs.Empty);
    }

    public void MoveItemFromInventoryToEquipped(Item item)
    {
        _itemList.Remove(item);
        currentInventorySlots--;
        OnItemChange?.Invoke(this, EventArgs.Empty);
    }


    public List<Item> GetItems()
    {
        return _itemList;
    }
} 
