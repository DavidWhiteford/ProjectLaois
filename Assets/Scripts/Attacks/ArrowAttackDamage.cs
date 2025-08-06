using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowAttackDamage : BaseAttackData
{
    public ArrowAttackDamage(float t_maxAttackDamage, float t_minAttackDamage)
    {
        _maxAttackDamage = t_maxAttackDamage;
        _minAttackDamage = t_minAttackDamage;
    }

}
