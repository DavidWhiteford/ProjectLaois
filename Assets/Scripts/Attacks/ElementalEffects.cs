using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElementalEffects : MonoBehaviour
{
    [SerializeField] GlobalHelpers.ElementalEffects elementalEffect = GlobalHelpers.ElementalEffects.None;
    GameObject elementalEffectPrefab;
    GameObject spawnedObject;
    Vector3 offset = Vector3.zero;
    GlobalHelpers.ElementalEffectsData effectsData;

    [SerializeField] float currentHealthCoolDown = 0.0f;

    [SerializeField] float currentTime = 0.0f;
    [SerializeField] float startTime = 10.0f;

    [SerializeField] bool effectActive = false;

    GameObject objectBeingEffected;

    Vector3 objectBeingEffectedPos = Vector3.zero;

    int doOnce = 0;
    float originalSpeed = 0.0f;

    EnemyController enemyController = null;

    private void Start()
    {
        currentTime = startTime;
    }

    private void Update()
    {
        if (effectActive)
        {
            currentTime -= 0.01f;
            spawnedObject.transform.position = new Vector3(objectBeingEffected.transform.position.x, objectBeingEffected.transform.position.y - 1.2f + offset.y);
            DoElementalEffect();
            if (currentTime <= 0)
            {
                 ResetEffect();
            }
        }    
    }

    public void ActiveEffectOnObject(GameObject objectBeingEffected, bool isActive, GlobalHelpers.ElementalEffects elementalEffect)
    {
        SetEffectedObject(objectBeingEffected);
        SetEffectActive(isActive);
        SetElemntalEffect(elementalEffect);
        SetParticelsBasedOnElementalAttack();
        DoElementalEffectOnPlayer();
    }

    private void ResetEffect()
    {
        Destroy(spawnedObject);
        effectActive = false;
        offset = Vector3.zero;
        if (enemyController != null)
        {
            enemyController.ResetTagetVelocity();
            enemyController = null;
        }
        objectBeingEffected = null;
        elementalEffect = GlobalHelpers.ElementalEffects.None;
        currentTime = 0.0f;
        doOnce = 0;
        elementalEffectPrefab = null;
        ResetControllerValues();
    }

    private void ResetControllerValues()
    {
        if (elementalEffect == GlobalHelpers.ElementalEffects.None
            || elementalEffect == GlobalHelpers.ElementalEffects.Fire 
            | elementalEffect == GlobalHelpers.ElementalEffects.Air)
        {
            return;
        }

        if (objectBeingEffected.GetComponent<EnemySimpleController>() != null)
        {
            EnemySimpleController enemySimpleController = objectBeingEffected.GetComponent<EnemySimpleController>();
            enemySimpleController.speed = originalSpeed;
        }
        else if (objectBeingEffected.GetComponent<EnemyController>() != null)
        {
            EnemyController enemyController = objectBeingEffected.GetComponent<EnemyController>();
            enemyController.speed = originalSpeed;
        }
    }

    public void SetEffectedObject(GameObject objectBeingEffected)
    {
        this.objectBeingEffected = objectBeingEffected;
    }

    public void SetEffectActive(bool isActive)
    {
        effectActive = isActive;
    }

    public void SetElemntalEffect(GlobalHelpers.ElementalEffects elementalEffect)
    {
        this.elementalEffect = elementalEffect;
    }

    public void SetParticelsBasedOnElementalAttack()
    {
        switch (elementalEffect)
        {
            case GlobalHelpers.ElementalEffects.Fire:
                elementalEffectPrefab = Assets.Instance.fireElementalEffectPrefab;
                break;
            case GlobalHelpers.ElementalEffects.Water:
                elementalEffectPrefab = Assets.Instance.waterElementalEffectPrefab;
                break;
            case GlobalHelpers.ElementalEffects.Stone:
                elementalEffectPrefab = Assets.Instance.stoneElementalEffectPrefab;
                break;
            case GlobalHelpers.ElementalEffects.Air:
                elementalEffectPrefab = Assets.Instance.airElementalEffectPrefab;
                break;
            case GlobalHelpers.ElementalEffects.Poison:
                elementalEffectPrefab = Assets.Instance.poisonElementalEffectPrefab;
                break;
        }
    }

    public void DoElementalEffect()
    {
        switch (elementalEffect)
        {
            case GlobalHelpers.ElementalEffects.Fire:
                FireElementalEffect();
                break;
            case GlobalHelpers.ElementalEffects.Water:
                WaterElementalEffect();
                break;
            case GlobalHelpers.ElementalEffects.Stone:
                StoneElementalEffect();
                break;
            case GlobalHelpers.ElementalEffects.Air:
                AirElementalEffect();
                break;
            case GlobalHelpers.ElementalEffects.Poison:
                PoisonElementalEffect();
                break;
        }
    }

    public void DoElementalEffectOnPlayer()
    {
        switch (elementalEffect)
        {
            case GlobalHelpers.ElementalEffects.Fire:
                effectsData = new GlobalHelpers.ElementalEffectsData(5, 4, true, true, objectBeingEffected.transform.position, 6.0f, 0.05f, 5.0f);
                SetObjectParticles();
                break;
            case GlobalHelpers.ElementalEffects.Water:
                effectsData = new GlobalHelpers.ElementalEffectsData(0 , 2, false, false, objectBeingEffected.transform.position, 15.0f, 0.3f, 13.0f);
                SetObjectParticles();
                break;
            case GlobalHelpers.ElementalEffects.Stone:
                effectsData = new GlobalHelpers.ElementalEffectsData(0, 2, true, true, objectBeingEffected.transform.position, 12.0f, 0.1f, 10.0f);
                offset = new Vector3(0, 4, 0);
                SetObjectParticles();
                break;
            case GlobalHelpers.ElementalEffects.Air:
                effectsData = new GlobalHelpers.ElementalEffectsData(2, 3, true, true, objectBeingEffected.transform.position, 12.0f, 0.1f, 10.0f);
                SetObjectParticles();
                break;
            case GlobalHelpers.ElementalEffects.Poison:
                effectsData = new GlobalHelpers.ElementalEffectsData(2, 2, true, true, objectBeingEffected.transform.position, 12.0f, 0.1f, 10.0f);
                SetObjectParticles();
                break;
        }
    }

    void SetEnemyController()
    {
        if (objectBeingEffected.GetComponent<ZombieController>() != null)
        {
            enemyController = objectBeingEffected.GetComponent<ZombieController>();
        }
        else if (objectBeingEffected.GetComponent<SkeletonController>() != null)
        {
            enemyController = objectBeingEffected.GetComponent<SkeletonController>();
        }
        else if (objectBeingEffected.GetComponent<EnemySimpleController>() != null)
        {
            enemyController = objectBeingEffected.GetComponent<EnemySimpleController>();
        }
        else
        {
            enemyController = null;
        }
    }

    void FireElementalEffect()
    {
        if (objectBeingEffected != null)
        {
            DamageImmunityController damageImmunityController = objectBeingEffected.GetComponent<DamageImmunityController>();
            if (damageImmunityController != null)
            {
                if (damageImmunityController.GetHasAnyDamageImmunities())
                {
                    if(GlobalHelpers.DamageImmunityTypes.Fire == damageImmunityController.GetDamageImmunityTypesByType(GlobalHelpers.DamageImmunityTypes.Fire))
                    {
                    }
                    else if(GlobalHelpers.DamageImmunityTypes.FireHeal == damageImmunityController.GetDamageImmunityTypesByType(GlobalHelpers.DamageImmunityTypes.FireHeal))
                    {
                        if (objectBeingEffected.GetComponent<HealthComponent>() != null)
                        {
                            currentHealthCoolDown -= effectsData.CoolDownRate;
                            if (currentHealthCoolDown <= 0)
                            {
                                objectBeingEffected.GetComponent<HealthComponent>().FireHealingToHealth(effectsData.damage / 2);
                                currentHealthCoolDown = effectsData.coolDownTime;
                            }
                        }
                    }
                }
                else
                {
                    if (objectBeingEffected.GetComponent<HealthComponent>() != null)
                    {
                        currentHealthCoolDown -= effectsData.CoolDownRate;
                        if (currentHealthCoolDown <= 0)
                        {
                            objectBeingEffected.GetComponent<HealthComponent>().FireDamageToHealth(effectsData.damage);
                            currentHealthCoolDown = effectsData.coolDownTime;
                        }
                    }
                }
            }
        }
    }

    void WaterElementalEffect()
    {
        if(objectBeingEffected != null)
        {
            DamageImmunityController damageImmunityController = objectBeingEffected.GetComponent<DamageImmunityController>();
            if (damageImmunityController != null)
            {
                if (damageImmunityController.GetHasAnyDamageImmunities())
                {
                    if (GlobalHelpers.DamageImmunityTypes.Fire == damageImmunityController.GetDamageImmunityTypesByType(GlobalHelpers.DamageImmunityTypes.Water))
                    {
                    }
                    else if (GlobalHelpers.DamageImmunityTypes.FireHeal == damageImmunityController.GetDamageImmunityTypesByType(GlobalHelpers.DamageImmunityTypes.WaterHeal))
                    {
                        if (objectBeingEffected.GetComponent<HealthComponent>() != null)
                        {
                            currentHealthCoolDown -= effectsData.CoolDownRate;
                            if (currentHealthCoolDown <= 0)
                            {
                                objectBeingEffected.GetComponent<HealthComponent>().WaterHealingToHealth(effectsData.damage / 2);
                                currentHealthCoolDown = effectsData.coolDownTime;
                            }
                        }
                    }
                }
                else
                {
                    if (objectBeingEffected.GetComponent<HealthComponent>() != null)
                    {
                        currentHealthCoolDown -= effectsData.CoolDownRate;
                        if (currentHealthCoolDown <= 0)
                        {
                            objectBeingEffected.GetComponent<HealthComponent>().WaterDamageToHealth(effectsData.damage);
                            currentHealthCoolDown = effectsData.coolDownTime;
                        }
                    }
                }
            }

            SetEnemyController();
            if (enemyController != null)
            {
                enemyController.SetTagetVelocity(effectsData.speed);
            }
        }
    }

    void StoneElementalEffect()
    {
        SetEnemyController();
        if (enemyController != null)
        {
            enemyController.SetTagetVelocity(effectsData.speed);
        }
    }

    void AirElementalEffect()
    {
        SetEnemyController();
        if (enemyController != null)
        {
            enemyController.SetTagetVelocity(effectsData.speed);
        }
    }

    void PoisonElementalEffect()
    {
        SetEnemyController();
        if (enemyController != null)
        {
            enemyController.SetTagetVelocity(effectsData.speed);
        }
    }

    public void SetObjectParticles()
    {
        if (objectBeingEffected != null)
        {
            if (effectActive)
            {
                if (doOnce == 0)
                {
                    currentTime = effectsData.timeToLast;
                    spawnedObject = Instantiate(elementalEffectPrefab, objectBeingEffected.transform.position + offset, elementalEffectPrefab.gameObject.transform.rotation);
                    spawnedObject.transform.position = new Vector3(objectBeingEffected.transform.position.x, objectBeingEffected.transform.position.y - 1.2f + offset.y);
                    doOnce++;
                }
            }
        }
    }
}
