using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MoneyController : MonoBehaviour
{
    public float _moneyVal;
    public Text _moneyTextVal;
    public bool _isPlayer;
    // Start is called before the first frame update
    void Start()
    {
        _moneyVal = 1000;
    }

    // Update is called once per frame
    void Update()
    {
        if (_isPlayer)
        {
            _moneyTextVal.text = _moneyVal.ToString();
        }
    }
    public float GetPlayerMoney()
    {
        return _moneyVal;
    }
    public void SetPlayerMoney(float t_moneyVal)
    {
        _moneyVal = t_moneyVal;
    }
    public void AddIncome(float t_incomeAdded)
    {
        _moneyVal += t_incomeAdded;
    }
    public void DeducteFromIncome(int t_amoundToSubtract,bool t_isDeductingMoney)
    {
        _moneyVal -= t_amoundToSubtract;
    }
}
