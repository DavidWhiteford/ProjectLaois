using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
public class CookingController :MonoBehaviour
{
    public Slot _cookingSlot;
     
    public float _currentTime;

    public TextMeshProUGUI _textMeshProUGUI;
    // Start is called before the first frame update
    private void Start()
    {
        _textMeshProUGUI = FindObjectOfType<TextMeshProUGUI>();
        _textMeshProUGUI.SetText("UnCooked");
        _currentTime = 0.0f;
    }
    private void Update()
    {
        //if (_cookingSlot.GetItem() != null)
        //{
        //    CookItem();
        //}
    }
    //public bool CookItem()
    //{   
    //    if (_cookingSlot.GetItem()._canbeCooked)
    //    {
    //        if (_currentTime < _cookingSlot.GetItem()._timetoCook)
    //        {
    //            _currentTime++;
    //        }
    //        if (_currentTime >= _cookingSlot.GetItem()._timetoCook)
    //        {
    //            _cookingSlot.GetItem()._readyToEat = true;
    //            _textMeshProUGUI.SetText("Cooked");
    //            return true;
    //        }
    //    }
    //    return false;
    //}
}
