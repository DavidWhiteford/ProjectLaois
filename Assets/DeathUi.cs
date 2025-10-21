using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Laois;

public class DeathUi : MonoBehaviour
{
    int respawnCost = 20;

    [SerializeField] TMP_Text deathUiCurrencyText;
    [SerializeField] TMP_Text currentCurrency;
    [SerializeField] TMP_Text buttonText;

    // Start is called before the first frame update
    void Start()
    {
        buttonText.text = "Respawn";
        deathUiCurrencyText.text = "20G to ReSpawn";
        currentCurrency.text = "0";

        if (GameReferences.GameReferencesInstance.PlayerClass != null)
        {
            MoneyController moneyController = GameReferences.GameReferencesInstance.PlayerClass.GetComponent<MoneyController>();
            if (moneyController != null)
            {
                float playerMoney = moneyController.GetPlayerMoney();
                if(playerMoney < respawnCost)
                {
                    deathUiCurrencyText.text = "You dont have enough Gold to respawn, return to Level Select?";
                    buttonText.text = "Return To Level Select";
                }
                currentCurrency.text = playerMoney.ToString();
            }
        }
    }
}
