using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossCharacterController : MonoBehaviour
{
    //Different resistances this character has:
    /// <summary>
    /// (e.g fire, stone, melee, ranged), SET IN EDITOR
    /// these resistances when applied reduce damage caused by attacke like fire damage reduction 
    /// </summary>
    [SerializeField]GlobalHelpers.ResistancesStateValues resistancesStateValues;

    public void SetResistanceStateValues()
    {
        //switch ()
        //{
        //    case GlobalHelpers.EnemyType.zombieBoss:
        //        break;
        //    case GlobalHelpers.EnemyType.flyingBoss:
          
        //        break;
        //    case GlobalHelpers.EnemyType.dragonBoss:
           
        //        break;
        //    case GlobalHelpers.EnemyType.mushroomBoss:
  

        //        break;
        //    case GlobalHelpers.EnemyType.fireSkeletonBoss:
           

        //        break;
        //    case GlobalHelpers.EnemyType.skeletonBoss:
      

        //        break;
        //}
    }





    // Start is called before the first frame update
    void Start()
    {
        HealthComponent healthComponent = GetComponent<HealthComponent>();
        if(healthComponent != null)
        {
            healthComponent.SetEnragedHealthValue(50.0f);
            healthComponent.SetResistanceStateVals(resistancesStateValues);

        }
    }
}
