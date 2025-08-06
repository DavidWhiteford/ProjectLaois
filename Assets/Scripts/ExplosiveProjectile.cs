using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GlobalHelpers;

namespace Laois
{
    public class ExplosiveProjectile : MonoBehaviour
    {
        [SerializeField] GlobalHelpers.WhenDamageCanBeApplied whenDamageCanBeApplied = WhenDamageCanBeApplied.None;
        GlobalHelpers.AttackTypes attackType;

        public float _timeToLive;
        Rigidbody2D rb;
        bool _arrowHitCollider;
        Camera _camera;
        GameObject firingObject;

        GameObject spawnedObject;
        int doOnce = 0;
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
        bool isTrackingProjectile = false;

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
            if(isTrackingProjectile)
            {

            }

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
                if(_attackData != null)
                {
                    if(_attackData.GetIsExplosive() == true)
                    {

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

                }
                else if (_arrowHitCollider && whenDamageCanBeApplied == WhenDamageCanBeApplied.OnEnteredCollider)
                {
 
                }
            }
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
}
