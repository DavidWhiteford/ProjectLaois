using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GlobalHelpers;

public class SlowFallTilemapTile : MonoBehaviour
{
    Player player;

    float slowFallRate = 1.5f;

    [SerializeField] TerrainType terrainType;

    private void Awake()
    {
        switch(terrainType)
        {
            case TerrainType.Lake:
                slowFallRate = 1.5f;
                break;
            case TerrainType.Ocean:
                slowFallRate = 1.5f;
                break;
            case TerrainType.Snow:
                slowFallRate = 0.1f;
                break;
        
        }
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            player = collision.GetComponent<Player>();
            
            if (player != null)
            {
                player.AddToStatusEffect(new GlobalHelpers.SinkuingStatusEffectOnObject(0, 1.0f, false, GlobalHelpers.StatusEffects.Sinking),
                    GlobalHelpers.StatusEffects.Sinking);
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            player = collision.GetComponent<Player>();

            if (player != null)
            {
                player.SetIsSinking(false);
                player.RemoveStatusEffect(GlobalHelpers.StatusEffects.Sinking);
            }
        }
    }

}
