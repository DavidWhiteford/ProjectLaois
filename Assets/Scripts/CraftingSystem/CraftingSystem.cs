using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CraftingSystem 
{
    public const int GRID_SIZE_X = 3;
    public const int GRID_SIZE_Y = 1;

    private Item[,] itemArray;

    public CraftingSystem()
    {
        itemArray = new Item[GRID_SIZE_X, GRID_SIZE_Y];
    }

    bool isEmpty(int x, int y)
    {
        return itemArray[x, y] == null;
    }

    Item GetItem(int x, int y)
    {
        return itemArray[x, y];
    }

    public void SetItem(Item item, int x, int y)
    {
        itemArray[x, y] = item; 
    }

    //void IncreaseItemAmount(int x, int y)
    //{
    //    GetItem(x, y).amount++;
    //}

    //void  DecreaseItemAmount(int x, int y)
    //{
    //    GetItem(x, y).amount--;
    //}

    void RemoveItem(int x, int y)
    {
        SetItem(null, x, y);
    }

    bool TryAddItem(Item item, int x,int y)
    {
        if(isEmpty(x,y))
        {
            SetItem(item, x, y);
            return true;
        }
        else
        {
            if(item.itemType == GetItem(x,y).itemType)
            {
                //IncreaseItemAmount(x,y);
                return true;
            }
            else
            {
                return false;
            }
        }
    }
}
