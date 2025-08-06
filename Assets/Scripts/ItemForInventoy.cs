using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static GlobalHelpers;

public class ItemForInventoy : MonoBehaviour
{
    Item item;
    SpriteRenderer spriteRenderer;

    [SerializeField] ItemDataSO ItemDataSO;

    Light2D light2D = null;

    public void CreateAttackForCurrentEquippedWeapon()
    {
        ItemDataSO.attackData = new GlobalHelpers.AttackData(
           ItemDataSO._maxDamageVal, ItemDataSO._minDamageVal,
           ItemDataSO._weaponAttackRange, ItemDataSO._weaponMeleeAttackRange,
           ItemDataSO._isProjectileAttack, ItemDataSO._canDefend, ItemDataSO._canAttack,
           ItemDataSO._canDamage, ItemDataSO._isAttacking, ItemDataSO._isExplosive,
           ItemDataSO._countDownLength, ItemDataSO._attackKnockback, ItemDataSO._projectileCount,
           ItemDataSO._range, ItemDataSO._itemFireRateVal,
           ItemDataSO.attackTypes, ItemDataSO._shootSpeed, ItemDataSO._attackSpeed);
    }

    public static ItemForInventoy SpawnItemForInventory(Vector3 pos, Item item)
    {
        Transform transform = Instantiate(Assets.Instance.itemWorldPrefab.transform, pos, Quaternion.identity);
        transform.GetComponent<Rigidbody2D>().gravityScale = 1;
        ItemForInventoy itemForInventoy = transform.GetComponent<ItemForInventoy>();
        if (itemForInventoy)
        {
            itemForInventoy.SetItemToSpawn(item);
        }
        return itemForInventoy;
    }


    public static void DropItem(Vector3 dropPos, Item item)
    {
        Vector3 randomDir = new Vector3(Random.Range(-1, 1), 1);
        ItemForInventoy itemForInventoy = SpawnItemForInventory(dropPos, item);
        itemForInventoy.GetComponent<Rigidbody2D>().AddForce(randomDir * 5.0f, ForceMode2D.Impulse);
    }

    private void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        CreateAttackForCurrentEquippedWeapon();
        SetItemType();
        light2D = gameObject.transform.GetChild(1).transform.GetComponent<Light2D>();
    }

    void SetItemType()
    {
        item = new Item(
            ItemDataSO.itemTextType, ItemDataSO.itemType,
            ItemDataSO.amount, ItemDataSO.ammoAmount,
            ItemDataSO.slotType, ItemDataSO.currentLevel,
            ItemDataSO.weaponType, ItemDataSO.canBeUsedInToolBar,
            ItemDataSO.elementalEffect, ItemDataSO.stateTypesResistance,
            ItemDataSO.attackData,
            ItemDataSO.weaponCategories,
            ItemDataSO.GameObjectToInstantiate
        );

        SetItem(item);
    }

    public void SetItemToSpawn(Item item)
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer.sprite = item.GetSprite();
        if (light2D != null)
        {
            light2D.color = spriteRenderer.color;
        }
    }


    public void SetItem(Item t_item)
    {
        this.item = t_item;
        item.SetArrowUses(ArrowUses.None);
        item.SetItemResistance(ItemDataSO.stateTypesResistance);
        spriteRenderer.sprite = item.GetSprite();
        item.SetitemDataBasedOnLevel(item.itemType);
        item.SetItemElementalEffect(ItemDataSO.elementalEffect);
        item.SetAttackData(ItemDataSO.attackData);
        if (light2D != null)
        {
            light2D.color = spriteRenderer.color;
        }
    }
    public Item GetItem()
    {
        return item;
    }
    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}