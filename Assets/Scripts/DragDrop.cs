using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;
using static GlobalHelpers;

public class DragDrop : MonoBehaviour , IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IEndDragHandler, IDragHandler, IInitializePotentialDragHandler
{   
    public static DragDrop Instance { get; private set; }   

    public Transform transform;
    [SerializeField] private Canvas canvas;
    private CanvasGroup canvasGroup;
    [SerializeField] private Item item;
    Image currentItemImage;
    Vector3 slotPos;
    bool canDrag = false;
    public GameObject effectsInfoPopup;

    public GlobalHelpers.ItemType itemType = GlobalHelpers.ItemType.None;

    private void Awake()
    {
        transform = GetComponent<Transform>();  
        canvasGroup = GetComponent<CanvasGroup>();
    }

    public Image GetCurrentItemImage()
    { 
        return currentItemImage;
    }

    public Item GetItem()
    {
        return item;
    }

    public void SetItem(Item item)
    {
        this.item = item;
    }

    public Image GetItemImage()
    {
        return currentItemImage;
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        Slot itemCurrentSlot = eventData.pointerDrag.gameObject.transform.parent.GetComponent<Slot>();
        if (itemCurrentSlot != null)
        {
            if (itemCurrentSlot.slotButtonType == Slot.SlotButtonType.Dragable)
            {
                currentItemImage = eventData.pointerDrag.gameObject.GetComponent<Image>();
                canDrag = true;
                slotPos = itemCurrentSlot.transform.position;
                SetItem(itemCurrentSlot.GetItemStored());
                itemType = itemCurrentSlot.GetItemStored().itemType;
            }
        }
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = true;
        canvasGroup.alpha = 1;
        canDrag = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if(canDrag)
        {
            transform.position = Input.mousePosition;
        }
    }

    public void OnInitializePotentialDrag(PointerEventData eventData)
    {
        eventData.useDragThreshold = false;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Slot itemCurrentSlot = eventData.pointerDrag.gameObject.transform.parent.GetComponent<Slot>();
        if (itemCurrentSlot != null)
        {
            if (itemCurrentSlot.slotType != GlobalHelpers.SlotType.Inventory)
            {
                transform.position = slotPos;
            }
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        canvasGroup.blocksRaycasts = false;
        canvasGroup.alpha = 0.6f;
    }
}
