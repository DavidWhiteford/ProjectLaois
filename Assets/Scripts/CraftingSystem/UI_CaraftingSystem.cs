using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UI_CaraftingSystem : MonoBehaviour
{
    public Transform[,] slotTransformArr;
    public Transform resultSlotTransform;

    public GameObject itemPrefab;
    public Transform itemContainer;

    // Start is called before the first frame update
    void Start()
    {
        Transform gridContainer = transform.Find("ItemContainer");

        slotTransformArr = new Transform[CraftingSystem.GRID_SIZE_X, CraftingSystem.GRID_SIZE_Y];

        for(int x = 0; x < CraftingSystem.GRID_SIZE_X; x++)
        {
            for(int y = 0; y < CraftingSystem.GRID_SIZE_Y; y++)
            {
                slotTransformArr[x, y] = gridContainer.Find("grid_" + x + "_" + y);
            }
        }

        resultSlotTransform = transform.Find("ResultSlot");
    }

    //private void CreateItem(int x, int y, Item item)
    //{
    //    Transform itemTransform = Instantiate(itemPrefab, itemContainer);
    //    RectTransform itemRectTransform = itemTransform.GetComponent<RectTransform>();
    //    itemRectTransform.anchoredPosition = slotTransformArr[x,y].GetComponent<RectTransform>().anchoredPosition;
    //    itemTransform.GetComponent<CraftingSystem>().SetItem(item);

    //}
}
