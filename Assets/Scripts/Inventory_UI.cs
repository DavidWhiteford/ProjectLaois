using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Inventory_UI : MonoBehaviour 
{
    public InventoryCraftingMenu inventoryCraftingMenu;
    public Transform itemSlotContainer;
    public Transform itemSlotTemplate;

    private void Start()
    {
        //itemSlotContainer = transform.Find("InventorySlots");
        //itemSlotTemplate = transform.Find("SlotTemplate");
    }

    public void SetInventory(InventoryCraftingMenu t_inventoryCraftingMenu)
    {
        inventoryCraftingMenu = t_inventoryCraftingMenu;
        inventoryCraftingMenu.OnItemChange += inventoryCraftingMenu_OnItemChange;
        RefreshInventory();
    }

    private void inventoryCraftingMenu_OnItemChange(object sender, System.EventArgs e)
    {
        RefreshInventory();
    }

    public void RefreshInventory()
    {
        foreach(Transform child in itemSlotContainer)
        {
            if(child == itemSlotTemplate)
            {
                continue;
            }
            else
            {
                Destroy(child.gameObject);
            }
        }

        int index = 0;
        
        int x = 0;
        int y = 0;
        float cellSize = 100.0f;

        foreach(Item item in inventoryCraftingMenu.GetItems())
        {
            if (index <= 21)
            {
                RectTransform slotRectTrans = Instantiate(itemSlotTemplate, itemSlotContainer).GetComponent<RectTransform>();
                slotRectTrans.gameObject.SetActive(true);
                slotRectTrans.gameObject.GetComponent<Slot>().SetItem(item);
                slotRectTrans.anchoredPosition = new Vector2(x * cellSize - 297, y * cellSize + 100);
                Image image = slotRectTrans.Find("Image").GetComponent<Image>();
                image.gameObject.SetActive(true);
                image.sprite = item.GetSprite();
                item.SetSlot(slotRectTrans.gameObject.GetComponent<Slot>());
                TextMeshProUGUI text = slotRectTrans.Find("Text").GetComponent<TextMeshProUGUI>();
                index++;

                if (item.GetITemAmount() > 1)
                {
                    text.SetText(item.GetITemAmount().ToString());
                }
                else
                {
                    text.SetText("");
                }

                x++;
                if (x > 6)
                {
                    x = 0;
                    if (y <= 3)
                    {
                        y--;
                    }
                }
            }
        }
    }

}
