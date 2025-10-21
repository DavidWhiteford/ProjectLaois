using System.Collections;
using System.Collections.Generic;
using Laois;
using UnityEngine;

public class FallingSpikeController : MonoBehaviour
{
    [SerializeField]
    public float currentCoolDownTime;
    float timeToCooldown;
    public float coolDownRate;

    public float _healthDamage = 30.0f;
    public float fallRange;

    public bool playerDetected = false;
    // Start is called before the first frame update
    void Start()
    {
        currentCoolDownTime = 0.0f;
        timeToCooldown = currentCoolDownTime;
        coolDownRate = 0.05f;

        fallRange = 4.0f;
        Physics2D.IgnoreCollision(GameReferences.GameReferencesInstance.Player.GetComponent<BoxCollider2D>(), GetComponent<BoxCollider2D>());
    }

    // Update is called once per frame
    void Update()
    {
        if (Vector2.Distance(GameReferences.GameReferencesInstance.transform.position, transform.position) < fallRange)
        {
            playerDetected = true;
        }

        if(playerDetected)
        {
            if (DoCooldown(true))
            {
                Rigidbody2D rigidbody = GetComponent<Rigidbody2D>();
                if (rigidbody != null)
                {
                    rigidbody.gravityScale = 1.0f;
                }
            }
        }
    }

    public void DestroyRock()
    {
        Destroy(gameObject);
    }

    public bool DoCooldown(bool t_isCoolDownActive)
    {
        bool isCoolDownComplete = false;
        if (t_isCoolDownActive)
        {
            if (currentCoolDownTime >= 0)
            {
                currentCoolDownTime -= coolDownRate;
                isCoolDownComplete = false;
            }
            else if (currentCoolDownTime <= 0)
            {
                isCoolDownComplete = true;
                currentCoolDownTime = timeToCooldown;

            }
        }
        return isCoolDownComplete;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    { 
        if (collision.gameObject.tag == "Player")
        {
            Player player = collision.GetComponent<Player>();
            if (player != null)
            {
                SpriteRenderer playerSprite = player.GetComponent<SpriteRenderer>();
                player.knockBackCount = player.knockBackTime;
                if (collision.gameObject.transform.position.x <= transform.position.x)
                {
                    player.knockBackFromRight = true;
                }
                if (collision.gameObject.transform.position.x >= transform.position.x)
                {
                    player.knockBackFromRight = false;
                }

                player.GetComponent<HealthComponent>().DoPierceDamageToHealth(_healthDamage);
            }
        }
        else if (collision.gameObject.tag == "Obstacles")
        {
            Animator animator = GetComponent<Animator>();
            if(animator != null)
            {
                if(playerDetected)
                {
                    animator.SetBool("DestroyRock", true);
                }
            }
        } 
    } 

}
