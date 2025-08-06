using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikeTrap : MonoBehaviour
{
    float _healthDamage = 25.0f;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
                player.knockBackCount = player.knockBackTime;
                if(collision.gameObject.transform.position.x <= transform.position.x)
                {
                    player.knockBackFromRight = true;
                }
                if(collision.gameObject.transform.position.x >= transform.position.x)
                {
                    player.knockBackFromRight = false;
                }

                player.GetComponent<HealthComponent>().DoPierceDamageToHealth(_healthDamage);
            }
        }
    }

}
