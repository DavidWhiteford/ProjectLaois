using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class DragWindo : MonoBehaviour, IDragHandler, IPointerDownHandler, IBeginDragHandler, IEndDragHandler
{
    RectTransform dragRecTransform;
    private Canvas canvas;
    private Image backgroundImage;
    Color backgroundColor;

    private void Awake()
    {
        if(dragRecTransform == null)
        {
            dragRecTransform = transform.parent.GetComponent<RectTransform>();
            backgroundImage = transform.parent.GetComponent<Image>();
            backgroundColor = backgroundImage.color;
        }
        if(canvas == null)
        {
            Transform testCanvasTransform = transform.parent;
            while(testCanvasTransform != null)
            {
                canvas = testCanvasTransform.GetComponent<Canvas>();
                if(canvas != null)
                {
                    break;
                }
                testCanvasTransform = testCanvasTransform.parent;
            }
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        backgroundColor.a = 0.5f;
        backgroundImage.color = backgroundColor;
    }

    public void OnDrag(PointerEventData eventData)
    {
        dragRecTransform.anchoredPosition += eventData.delta / canvas.scaleFactor;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        backgroundColor.a = 1.0f;
        backgroundImage.color = backgroundColor;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        dragRecTransform.SetAsLastSibling();
    }
}
