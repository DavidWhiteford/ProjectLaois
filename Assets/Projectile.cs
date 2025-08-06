using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GlobalHelpers;

public class Projectile : MonoBehaviour
{
    [SerializeField] GlobalHelpers.WhenDamageCanBeApplied whenDamageCanBeApplied = WhenDamageCanBeApplied.None;
    GlobalHelpers.AttackTypes attackType;

    public float _timeToLive;
    Rigidbody2D rb;

    Camera _camera;

    GameObject firingObject;
    GameObject ExplosionGameObject;

    GameObject spawnedObject;

    int doOnce = 0;
    int doExplosiveParticlesOnce = 0;

    //[SerializeField] Vector3 elemntalEffectPosLeft;
    [SerializeField] Vector3 elemntalEffectPosRight;

    [SerializeField] float currentTime = 0.0f;
    [SerializeField] float startTime = 5.0f;

    GameObject particleEffects;

    GlobalHelpers.AttackData _attackData;
    GlobalHelpers.ElementalEffects elementalEffect;

    [SerializeField] ElementalEffects elementalEffects;

    bool shouldBeDeleted = false;
    bool areClimableArrows = false;
    bool isExplosive = false;
    bool _arrowHitCollider;

    // Start is called before the first frame update
    void Start()
    {
        LayerMask layerMask = 9;
        float radius = 1.0f;

        Collider2D overlapCollider = Physics2D.OverlapCircle(transform.position, radius, layerMask);

        if (overlapCollider != null)
        {
            Destroy(this);
        }

        currentTime = startTime;
        rb = GetComponent<Rigidbody2D>();
        elemntalEffectPosRight = gameObject.transform.GetChild(0).gameObject.transform.position;
        //elemntalEffectPosLeft = gameObject.transform.GetChild(1).gameObject.transform.position;
        elementalEffects = GameObject.FindGameObjectWithTag("ElementalEffect").GetComponent<ElementalEffects>();
    }

    public void SetIsExplosive(bool isExplosiveIn)
    {
        isExplosive = isExplosiveIn;
    }

    public void SetAttackType(GlobalHelpers.AttackTypes attackType)
    {
        this.attackType = attackType;
    }

    public void SetAttackDamageData(GlobalHelpers.AttackData t_attackDamage)
    {
        _attackData = t_attackDamage;
    }

    public void SetAreClimable(bool areClimableArrows)
    {
        this.areClimableArrows = areClimableArrows;
    }

    public void SetArrowElementalEffect(GlobalHelpers.ElementalEffects t_elementalEffect)
    {
        elementalEffect = t_elementalEffect;
    }

    public void SetElementalEffectActive()
    {
        switch (elementalEffect)
        {
            case GlobalHelpers.ElementalEffects.None:
            case GlobalHelpers.ElementalEffects.Fire:
                particleEffects = Assets.Instance.arrowFireParticles;
                break;
            case GlobalHelpers.ElementalEffects.Stone:
                particleEffects = Assets.Instance.arrowStoneParticles;
                break;
            case GlobalHelpers.ElementalEffects.Air:
                particleEffects = Assets.Instance.arrowAirParticles;
                break;
            case GlobalHelpers.ElementalEffects.Water:
                particleEffects = Assets.Instance.arrowWaterParticles;
                break;
            case GlobalHelpers.ElementalEffects.Poison:
                particleEffects = Assets.Instance.arrowPoisonParticles;
                break;
        }
        SetObjectParticles();
    }

    public void SetObjectParticles()
    {
        if (doOnce == 0)
        {
            spawnedObject = Instantiate(particleEffects, elemntalEffectPosRight, gameObject.transform.rotation);
            spawnedObject.transform.position = elemntalEffectPosRight;

            doOnce++;
        }
    }

    public void SetFiringObject(GameObject t_firingObject)
    {
        firingObject = t_firingObject;
    }

    // Update is called once per frame
    void Update()
    {
        if (isExplosive)
        {
            Collider2D[] hitColliders = Physics2D.OverlapCircleAll
                (
                    transform.position,
                    6.0f
                );

            foreach (Collider2D hitCollider in hitColliders)
            {
                HealthComponent healthComponent = hitCollider.gameObject.GetComponent<HealthComponent>();

                if (healthComponent != null)
                {
                    if (doOnce == 0)
                    {
                        healthComponent.ExplosiveDamageToHealth(_attackData.GetAttackRandomDamage());
                        healthComponent.SetISTakingDamage(true);
                        doOnce++;
                    }
                }

            }
        }
        else
        {
            if (ExplosionGameObject.gameObject.transform.GetChild(0).GetComponent<ParticleSystem>().isPlaying)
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
                            healthComponent.ExplosiveDamageToHealth(_attackData.GetAttackRandomDamage());
                            doOnce++;
                            healthComponent.SetISTakingDamage(true);
                        }
                    }

                }
            }
            else if (ExplosionGameObject != null && !ExplosionGameObject.gameObject.transform.GetChild(0).GetComponent<ParticleSystem>().isPlaying)
            {
                Destroy(ExplosionGameObject.gameObject);
                Destroy(this.gameObject);
            }
        }
        CheckAreClimableArrows();
        if (!_arrowHitCollider)
        {
            if (rb.velocity.x != 0 && rb.velocity.y != 0)
            {
                float arrowAngle = Mathf.Atan2(rb.velocity.y, rb.velocity.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.AngleAxis(arrowAngle, Vector3.forward);
                if (spawnedObject != null)
                {
                    spawnedObject.transform.position = new Vector3(transform.position.x, transform.position.y);
                    //spawnedObject.transform.position = elemntalEffectPosRight;
                }
            }
            _timeToLive -= Time.deltaTime;
        }
        else
        {
            if (_camera != null)
            {
                if (!CheckArrowWithinCamera())
                {
                    Destroy(spawnedObject);
                    Destroy(this.gameObject);
                }
            }
            if (!CanLiveTimer())
            {
                Destroy(spawnedObject);
                Destroy(this.gameObject);
            }
        }
    }

    void CheckAreClimableArrows()
    {
        if (!areClimableArrows)
        {
            shouldBeDeleted = true;
        }
    }

    bool CanLiveTimer()
    {
        if (shouldBeDeleted)
        {
            if (_arrowHitCollider)
            {
                currentTime -= 0.01f;
                if (currentTime <= 0)
                {
                    return false;
                }
            }
        }
        return true;
    }

    bool CheckArrowWithinCamera()
    {
        //return false;
        Plane[] planes = GeometryUtility.CalculateFrustumPlanes(_camera);
        return GeometryUtility.TestPlanesAABB(planes, GetComponent<BoxCollider2D>().bounds);
    }

    public void SetCamera(Camera t_playerCamera)
    {
        _camera = t_playerCamera;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isExplosive)
        {
            if (doExplosiveParticlesOnce == 0)
            {
                ExplosionGameObject = Instantiate(Assets.Instance.explosiveParticles, transform.position, transform.rotation);
                doExplosiveParticlesOnce++;
                SpriteRenderer spriteRenderer = GetComponent<SpriteRenderer>();
                if (spriteRenderer != null)
                {
                    spriteRenderer.enabled = false;
                }
            }
        }
        else
        {
            if (collision.gameObject.tag == "Obstacles")
            {
                if (attackType == GlobalHelpers.AttackTypes.LaserEye)
                {
                    GameObject deSpawnedParticlesSpawned = Instantiate(Assets.Instance.laserDeSpawnEffect, transform.position, transform.rotation);
                    if (deSpawnedParticlesSpawned.GetComponent<ParticleSystem>())
                    {
                        deSpawnedParticlesSpawned.GetComponent<ParticleSystem>().Play();
                        Destroy(this.gameObject);
                    }
                }
                _arrowHitCollider = true;
                rb.velocity = Vector2.zero;
                rb.isKinematic = true;
                rb.constraints = RigidbodyConstraints2D.FreezeRotation;
                return;
            }

            if (collision.gameObject.tag != firingObject.tag)
            {
                if (!_arrowHitCollider && whenDamageCanBeApplied == WhenDamageCanBeApplied.WhenMoving)
                {
                    OnProjectileHitObject(collision);
                }
                else if (_arrowHitCollider && whenDamageCanBeApplied == WhenDamageCanBeApplied.OnEnteredCollider)
                {
                    OnProjectileHitObject(collision);
                }
            }
        }
    }

    void OnProjectileHitObject(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<BossCharacterController>() != null)
        {
            BossArrowDamage(collision);
        }
        else
        {
            AttackKnockback attackKnockback = collision.gameObject.GetComponent<AttackKnockback>();
            if (attackKnockback != null)
            {
            }
            else
            {
                Player player = collision.gameObject.GetComponent<Player>();
                if (player != null)
                {
                    player.SetKnockbackStarted(true);
                    player.SetKnockBackVector(_attackData._attackKnockback, _attackData._attackKnockback);
                    player.knockBackCount = player.knockBackTime;
                    if (player.gameObject.transform.position.x <= transform.position.x)
                    {
                        player.knockBackFromRight = true;
                    }
                    if (player.gameObject.transform.position.x >= transform.position.x)
                    {
                        player.knockBackFromRight = false;
                    }
                }
            }
            NormalArrowDamage(collision);
        }
    }

    void BossArrowDamage(Collider2D collision)
    {
        float staggerDamageToApply = 0.0f;
        GlobalHelpers.BossDamageOnBodyPartsValues bossDamageOnBodyPartsValues = new BossDamageOnBodyPartsValues(Random.Range(8.0f, 15.0f), Random.Range(4.0f, 8.0f), Random.Range(10.0f, 18.0f));

        if (collision.GetType() == typeof(CircleCollider2D))
        {
            staggerDamageToApply = bossDamageOnBodyPartsValues.head;
        }
        else if (collision.GetType() == typeof(CapsuleCollider2D))
        {
            staggerDamageToApply = bossDamageOnBodyPartsValues.legs;
        }
        else
        {
            staggerDamageToApply = bossDamageOnBodyPartsValues.chest;
        }

        collision.gameObject.GetComponent<HealthComponent>().DoStaggerDamage(staggerDamageToApply);

        if (elementalEffects != null)
        {
            if (elementalEffect != GlobalHelpers.ElementalEffects.None)
            {
                elementalEffects.ActiveEffectOnObject(collision.gameObject, true, elementalEffect);
            }
        }

        Destroy(spawnedObject);
        Destroy(gameObject);
    }

    void NormalArrowDamage(Collider2D collision)
    {
        if (elementalEffects != null)
        {
            if (elementalEffect != GlobalHelpers.ElementalEffects.None)
            {
                elementalEffects.ActiveEffectOnObject(collision.gameObject, true, elementalEffect);
            }
        }

        HealthComponent health = collision.gameObject.GetComponent<HealthComponent>();
        if (health != null)
        {
            health.DoPierceDamageToHealth(_attackData.GetAttackRandomDamage());
            Destroy(spawnedObject);
            Destroy(gameObject);
        }
    }
}