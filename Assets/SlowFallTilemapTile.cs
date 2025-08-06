using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlowFallTilemapTile : MonoBehaviour
{
    Player player;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            player = collision.GetComponent<Player>();
            
            if (player != null)
            {
                player.AddToStatusEffect(new GlobalHelpers.SinkuingStatusEffectOnObject(0, 0.1f, false, GlobalHelpers.StatusEffects.Sinking),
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
