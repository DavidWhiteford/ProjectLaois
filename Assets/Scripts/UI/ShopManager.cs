using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShopManager : MonoBehaviour
{
    //public InventoryCraftingMenu _inventoryManager;
    //public Player _player;

    //public GameObject _originalImage;
    //public GameObject _hightlightedImage;
    //public GameObject _shopGameObject;

    //public int _totalGroceriesVal;
    //public Text _costText;

    //public Item[] _items;
    //public Slot[] _shopSlots;
    //public List<Slot> _selectedProductSlots;

    //public bool _buyProducts;
    //Start is called before the first frame update



    /// <summary>
    /// debug testing
    /// </summary>
    //public bool HERE = false;
    //public int INDEX = 0;
    //void Start()
    //{
    //    _buyProducts = false;
    //    _totalGroceriesVal = 0;
    //    _selectedProductSlots = new List<Slot>();
    //    SetUpStore();
    //}
    //void SetUpStore()
    //{
    //    int index = 0;
    //    foreach (Slot slot in _shopSlots)
    //    {
    //        Item item = null;
    //        if (slot.GetItem() == null)
    //        {
    //            if (index < _items.Length)
    //            {
    //                item = _items[index];
    //            }
    //            if (item != null)
    //            {
    //                slot.SetItem(item);
    //                slot.GetComponent<Image>().sprite = item.GetComponent<Image>().sprite;
    //            }
    //        }
    //        index++;
    //    }
    //}
    //Update is called once per frame
    //void FixedUpdate()
    //{
    //    OnBuy();
    //}
    //public void OnClickSlot(Slot t_slot)
    //{
    //    if (t_slot.GetItem() != null && !t_slot._isSelectedInShop)
    //    {
    //        _totalGroceriesVal += t_slot.GetItem()._shopCost;
    //        _costText.text = _totalGroceriesVal.ToString();
    //        _selectedProductSlots.Add(t_slot);
    //        GameObject obj = t_slot.transform.parent.gameObject;
    //        obj.GetComponent<Image>().sprite = _hightlightedImage.GetComponent<Image>().sprite;
    //        t_slot._isSelectedInShop = true;
    //    }
    //    else if (t_slot._isSelectedInShop)
    //    {
    //        t_slot._isSelectedInShop = false;
    //        _totalGroceriesVal -= t_slot.GetItem()._shopCost;
    //        _costText.text = _totalGroceriesVal.ToString();
    //        _selectedProductSlots.Remove(t_slot);
    //        GameObject obj = t_slot.transform.parent.gameObject;
    //        obj.GetComponent<Image>().sprite = _originalImage.GetComponent<Image>().sprite;
    //    }
    //}
    //public void SetBuyGoods(bool t_setBuyGoods)
    //{
    //    _buyProducts = t_setBuyGoods;
    //}
    //public void CloseMenu()
    //{
    //    _shopGameObject.SetActive(false);
    //}
    //public void OnBuy()
    //{
    //    if (_buyProducts)
    //    {
    //        foreach (Slot slot in _selectedProductSlots)
    //        {
    //            _inventoryManager.SetCurrentItem(slot.GetItem());
    //            _inventoryManager.MoveItemBackToInventory();
    //            GameObject obj = slot.transform.parent.gameObject;
    //            obj.GetComponent<Image>().sprite = _originalImage.GetComponent<Image>().sprite;
    //            slot._isSelectedInShop = false;
    //        }
    //        float playerMoney = _player.moneyComponent._moneyVal;
    //        if (playerMoney > _totalGroceriesVal)
    //        {
    //            playerMoney = playerMoney - _totalGroceriesVal;
    //        }
    //        _player.moneyComponent._moneyVal = playerMoney;
    //        _selectedProductSlots.Clear();
    //        _buyProducts = false;
    //        _totalGroceriesVal = 0;
    //        _costText.text = _totalGroceriesVal.ToString();
    //        SetUpStore();
    //    }
    //}

}
