using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageImmunityController : MonoBehaviour
{
    [SerializeField] List<GlobalHelpers.DamageImmunityTypes> damageImmunityTypes;

    public GlobalHelpers.DamageImmunityTypes GetDamageImmunityTypesByType(GlobalHelpers.DamageImmunityTypes damageImmunityTypes)
    {
        foreach(GlobalHelpers.DamageImmunityTypes type in this.damageImmunityTypes)
        {
            if(type == damageImmunityTypes)
            {
                return type;
            }
            else
            {
                return GlobalHelpers.DamageImmunityTypes.None;
            }
        }
        return GlobalHelpers.DamageImmunityTypes.None;
    }

    public bool GetHasAnyDamageImmunities()
    {
        if(this.damageImmunityTypes.Count > 0)
        {
            return true;
        }
        return false;
    }
}
