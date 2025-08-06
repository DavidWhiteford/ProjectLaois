using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyCharacterController : MonoBehaviour
{
    HealthComponent healthComponent;

    [Header("Armour States")]
    [SerializeField] int Defence;
    [SerializeField] int SpeedDecrease;
    [SerializeField] int SpeedIncrease;
    [SerializeField] int PierceDefence;
    [SerializeField] int ElementalResistance;
    [SerializeField] int ExplosiveResistance;

    // Start is called before the first frame update
    void Start()
    {
        GlobalHelpers.ArmourStates armourStates = new GlobalHelpers.ArmourStates(Defence, SpeedDecrease, SpeedIncrease, 
            PierceDefence, ElementalResistance, ExplosiveResistance);

        healthComponent = GetComponent<HealthComponent>();
        if(healthComponent != null)
        {
            healthComponent.IncreaseSetArmourStates(armourStates);
        }
    }
}
