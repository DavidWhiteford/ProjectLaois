using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static AttackComponent;

public class PickUpItem : MonoBehaviour
{
    int doOnce = 0;

    public Item item;

    public bool itemPickedUp;

    public enum ItemType
    {
        None,
        HealthItem,
        
    }
    public ItemType itemType = ItemType.None;

    float shrinkRate = -25.0f;

    HealthComponent healthComponentToIncrease = null;

    public enum ItemRarity
    {
        common,
        Rare,
        Legendary,
        Mythic
    }

    public ItemRarity itemRarity;

    // Start is called before the first frame update
    void Start()
    {
        SetItemImage();
    }

    void SetItemImage()
    {
        switch (itemType)
        {
            case ItemType.HealthItem:
                GetComponent<SpriteRenderer>().sprite = Assets.Instance.heartSprite;
                break;
            default:
                GetComponent<SpriteRenderer>().sprite = Assets.Instance.errorSprite;
                break;

        }     
    }

    // Update is called once per frame
    void Update()
    {
        ItemAnimation();
    }

    void ItemAnimation()
    {
        if (!itemPickedUp)
        {
            Vector3 vec = new Vector3(Mathf.Sin(Time.time) + 3, Mathf.Sin(Time.time) + 3, Mathf.Sin(Time.time) + 3);
            transform.localScale = vec;
        }
        else
        {
            if (transform.localScale.x <= 0.0f && transform.localScale.y < 0.0f)
            {
                transform.localScale = Vector3.zero;

                if(itemType == ItemType.HealthItem)
                {
                    CollectHealth();
                }
            }
            else
            {
                transform.localScale += new Vector3(0.1F, .1f, 0) * shrinkRate * Time.deltaTime;
            }
        }
    }
    void PlayPickUpParticles()
    {
        Instantiate(Assets.Instance.pickUpParticles, transform.position, Quaternion.identity);
        DestroyItem();
    }
    public void DestroyItem()
    {
        Destroy(gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if(itemType == ItemType.HealthItem)
            {
                healthComponentToIncrease = collision.GetComponent<HealthComponent>();
            }
            itemPickedUp = true;
        }
        
    }

    private void CollectHealth()
    {
        if (healthComponentToIncrease != null)
        { 
            switch(itemRarity)
            {
                case ItemRarity.common:
                    healthComponentToIncrease.IncreaseHealth(10.0f);
                    break;
                case ItemRarity.Rare:
                    healthComponentToIncrease.IncreaseHealth(20.0f);
                    break;
                case ItemRarity.Legendary:
                    healthComponentToIncrease.IncreaseHealth(30.0f);
                    break;
                case ItemRarity.Mythic:
                    healthComponentToIncrease.IncreaseHealth(40.0f);
                    break;
            }
        }
        PlayPickUpParticles();
    }
}
