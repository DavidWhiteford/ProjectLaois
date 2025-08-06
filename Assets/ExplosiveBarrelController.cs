using UnityEngine;

public class ExplosiveBarrelController : MonoBehaviour
{
    [SerializeField] float attackDamage = 30.0f;
    bool hasHitObject = false;
    bool canDamageObject = false;
    int doOnce = 0;
    int doParticlesOnce = 0;
    Rigidbody2D rb;

    GameObject explosion = null;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void Update()
    {
        if(canDamageObject && hasHitObject)
        {
            if (explosion.gameObject.transform.GetChild(0).GetComponent<ParticleSystem>().isPlaying)
            {
                Collider2D[] enemyHitColliders = Physics2D.OverlapCircleAll
                (
                    transform.position,
                    6.0f
                );

                foreach (Collider2D enemyHitCollider in enemyHitColliders)
                {
                    HealthComponent healthComponent = enemyHitCollider.gameObject.GetComponent<HealthComponent>();

                    if (healthComponent != null)
                    {
                        if (doOnce == 0)
                        {
                            if (healthComponent.GetComponent<ZombieBossController>())
                            {
                                healthComponent.OnlyTakeObjectAndStaggerDamage(attackDamage, transform);
                                doOnce++;
                            }
                            else
                            {
                                healthComponent.ExplosiveDamageToHealth(attackDamage);
                                doOnce++;
                            }
                            healthComponent.SetISTakingDamage(true);
                        }
                    }

                }
            }
            else if(explosion != null && !explosion.gameObject.transform.GetChild(0).GetComponent<ParticleSystem>().isPlaying)
            {
                Destroy(explosion.gameObject);
                Destroy(this.gameObject);
            }
            //canDamageObject = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag != "Obstacles")
        {
            canDamageObject = true;
            if (rb.velocity.y < -1.0f || (rb.velocity.x > 1.0f || rb.velocity.x < -1.0f))
            {
                CarryObject carryObjectScript = gameObject.GetComponent<CarryObject>();
                if (carryObjectScript != null)
                {
                    if (carryObjectScript.GetHoldingObject() != collision.gameObject)
                    {
                        hasHitObject = true;
                        if (doParticlesOnce == 0)
                        {
                            explosion = Instantiate(Assets.Instance.explosiveParticles, transform.position, Quaternion.identity);
                            doParticlesOnce++;
                            SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
                            if(spriteRenderer != null)
                            {
                                spriteRenderer.enabled = false;
                            }
                        }
                    }
                }
            }
        }
    }
}
