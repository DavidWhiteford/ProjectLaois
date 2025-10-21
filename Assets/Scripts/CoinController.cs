using System.Collections;
using System.Collections.Generic;
using Laois;
using UnityEngine;

public class CoinController : MonoBehaviour
{
    float moneyVal;

    float shrinkRate = -100.0f;

    public bool itemPickedUp;

    public GameObject pickUpEffect;
    public enum Rarity
    {
        none,
        low,
        medium,
        high,
        legendary
    }

    public Rarity rarity = Rarity.none;


    // Start is called before the first frame update
    void Start()
    {
        moneyVal = 0.0f;
        SetRarityColor();
    }

    private void Update()
    {
        ItemAnimation();
    }

    void ItemAnimation()
    {
        if(itemPickedUp)
        {
            if (transform.localScale.x <= 0.0f && transform.localScale.y < 0.0f)
            {
                transform.localScale = Vector3.zero;
                PlayPickUpParticles();
            }
            else
            {
                transform.localScale += new Vector3(0.1F, .1f, 0) * shrinkRate * Time.deltaTime;
            }
        }
    }

    void PlayPickUpParticles()
    {
        Instantiate(pickUpEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    void SetRarityColor()
    {
        SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            switch (rarity)
            {
                case Rarity.none:
                    break;
                case Rarity.low:
                    break;
                case Rarity.medium:
                    spriteRenderer.color = new Color(255, 151, 151, 255);
                    break;
                case Rarity.high:
                    spriteRenderer.color = new Color(127, 229, 66, 255);
                    break;
                case Rarity.legendary:
                    spriteRenderer.color = new Color(0, 114, 255, 255);
                    break;
            }
        } 
    }


    float CoinValueBasedOnRarity()
    {
        switch(rarity)
        {
            case Rarity.none:
                return moneyVal = 0.0f;
            case Rarity.low:
                return moneyVal = 10.0f;
            case Rarity.medium:
                return moneyVal = 20.0f;
            case Rarity.high:
                return moneyVal = 30.0f;
            case Rarity.legendary:
                return moneyVal = 60.0f;
        }
        return 0.0f;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (GameReferences.GameReferencesInstance.PlayerClass != null)
            {
                GameReferences.GameReferencesInstance.PlayerClass.GetComponent<MoneyController>().AddIncome(CoinValueBasedOnRarity());
                itemPickedUp = true;
            }
        }
    }



}
