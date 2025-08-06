using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class WeaponSprite : WeaponComponent
{
    SpriteRenderer baseSpriteRenderer;
    SpriteRenderer weaponSpriteRenderer;

    private WeaponSpriteData data;

    int currentWeaponSpriteIndex;

    protected override void HandleEnter()
    {
        base.HandleEnter();
        currentWeaponSpriteIndex = 0;
    }

    private void HandleBaseSpriteChange(SpriteRenderer spriteRenderer)
    {
        if (!isAttackActive)
        {
            weaponSpriteRenderer.sprite = null;
            return;
        }

        var currentAttackSprite = data.AttackData[weapon.CurrentAttackCounter].Sprites;

        if(currentWeaponSpriteIndex >= currentAttackSprite.Length)
        {
            Debug.LogWarning("Weapon Sprite " + weapon.name + " weapon sprites length mismatch");
            return;
        }

        weaponSpriteRenderer.sprite = currentAttackSprite[currentWeaponSpriteIndex];
        currentWeaponSpriteIndex++;
    }

    protected override void Awake()
    {
        base.Awake();

        baseSpriteRenderer = transform.Find("Base").GetComponent<SpriteRenderer>();
        weaponSpriteRenderer = transform.Find("WeaponSprite").GetComponent<SpriteRenderer>();

        data = weapon.Data.GetData<WeaponSpriteData>();
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        baseSpriteRenderer.RegisterSpriteChangeCallback(HandleBaseSpriteChange);
        weapon.OnEnter += HandleEnter;  
    }

    protected override void OnDisable()
    {
        base.OnDisable();
        baseSpriteRenderer.UnregisterSpriteChangeCallback(HandleBaseSpriteChange);
        weapon.OnEnter -= HandleEnter;
    }
}

