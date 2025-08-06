using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DamageTilemapTileLava : DamageTilemapTile
{
    // Start is called before the first frame update
    void Start()
    {
        gameModeGameobject = GameObject.FindGameObjectWithTag("GameController");
        elementalEffects = gameModeGameobject.GetComponent<Gamemode>().GetElementalEffects();
        elementalEffect = GlobalHelpers.ElementalEffects.Fire;
        attackData = new GlobalHelpers.AttackData(50, 8, 0, 1, true, false, true, true, true,false, 5, 15,0,0,0, GlobalHelpers.AttackTypes.DamamgeableTile,0,0);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            Player player = collision.gameObject.GetComponent<Player>();
            if (player != null)
            {
                player.knockBackCount = player.knockBackTime;
                player.SetPlayerCanMover(false);
                player.SetKnockBackVector(0, attackData._attackKnockback);
                if (collision.gameObject.transform.position.x <= transform.position.x)
                {
                    player.knockBackFromRight = true;
                }
                if (collision.gameObject.transform.position.x >= transform.position.x)
                {
                    player.knockBackFromRight = false;
                }
            }

            if (elementalEffects != null)
            {
                if (elementalEffect != GlobalHelpers.ElementalEffects.None)
                {
                    elementalEffects.ActiveEffectOnObject(collision.gameObject, true, elementalEffect);
                }
            }

            collision.gameObject.GetComponent<HealthComponent>().DoDamageToHealth
            (
                attackData.GetAttackRandomDamage()
            );

        }
    }
}
