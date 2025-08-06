using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WorldBoundry : MonoBehaviour
{
    bool isInTriggerForDeath = false;
    HealthComponent _healthComponent = null;

    GlobalHelpers.ElementalEffectsData effectsData;

    [SerializeField] float currentHealthCoolDown = 0.0f;

    private void Start()
    {
        effectsData = new GlobalHelpers.ElementalEffectsData(10, 0, true, true, Vector3.zero, 1.0f, 0.05f, 5.0f);
        _healthComponent = GameObject.FindGameObjectWithTag("Player").GetComponent<HealthComponent>();
    }

    private void Update()
    {
        if(isInTriggerForDeath)
        {
            currentHealthCoolDown -= effectsData.CoolDownRate;
            if (currentHealthCoolDown <= 0)
            {
                _healthComponent.DoDamageToHealth(effectsData.damage);
                currentHealthCoolDown = effectsData.coolDownTime;
            }
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            isInTriggerForDeath = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            isInTriggerForDeath = false;
        }
    }
}
