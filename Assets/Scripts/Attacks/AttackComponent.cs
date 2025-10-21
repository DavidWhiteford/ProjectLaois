using Laois;
using TMPro;
using UnityEngine;
using static GlobalHelpers;
using Random = UnityEngine.Random;

public class AttackComponent : MonoBehaviour
{
    [SerializeField] SliderBar attackHealthBar;
    public float _attackTimeCountDown;

    public Animator _attackAnimation;

    public TMP_Text ammoText;

    [SerializeField] Transform _currentAttackLeftPos;
    [SerializeField] Transform _currentAttackRightPos;

    GlobalHelpers.AttackData _currentAttackData;
    GlobalHelpers.AttackData _defenceAttackData;

    public Transform _projectileSpawnPos;
    public float directionX;
    float directionY;
    public Camera _playerCamera;

    public float _attackTimeCooldown;
    public float _currentAttackTime;
    public float _attackCooldownRate;

    public int clampOffset = 7;

    bool attackStarted = false;
    bool isDefending = false;
    bool isMouseHeld = false;
    bool canUpdateComboCount = false;
    bool canDoAttackDamage = false;
    bool canAttack = true;

    ToolbarManager toolbarManager;
    [SerializeField] ElementalEffects elementalEffectScript;
    [SerializeField] Slot arrowSlot;
    [SerializeField] LayerMask enemyLayer;

    RecoilController recoilController;
    HeldItemSwing heldItemSwing;

    public int arrowCount = 0;
    int attackCombo = 0;

    private float lastFired = 0f;

    // Start is called before the first frame update
    void Start()
    {
        _attackTimeCountDown = 25.0f;
        _attackTimeCooldown = 3.0f;
        _currentAttackTime = _attackTimeCooldown;
        _attackCooldownRate = 0.01f;
        _attackAnimation.GetComponent<Animator>();
        toolbarManager = GetComponent<ToolbarManager>();
        _currentAttackData = null;
    }

    public void CantDoAttackDamage()
    {
        this.canDoAttackDamage = false;
    }

    public void CanDoAttackDamage()
    {
        this.canDoAttackDamage = true;
    }

    public void SetLastFiredTime(float lastFiredTimeIn)
    {
        lastFired = lastFiredTimeIn;
    }

    public void SetWeaponType()
    {
         Debug.Log("Inside the Event handler");
        
        _currentAttackData = toolbarManager.GetCurrentItemAttackData();
        GameObject Gun = toolbarManager.GetItemSelected().GetInstantiatedGameObject();
        if (Gun != null)
        {
            _projectileSpawnPos = Gun.transform.Find("ShootPos");
        }

        GameObject gunGameObject = GameObject.FindGameObjectWithTag("Gun");
        if (gunGameObject)
        {
            recoilController = gunGameObject.GetComponent<RecoilController>();
        }

        GameObject weaponGameObject = GameObject.FindGameObjectWithTag("Weapon");
        if (weaponGameObject)
        {
            heldItemSwing = weaponGameObject.transform.GetChild(0).GetComponent<HeldItemSwing>();
        }

        if (heldItemSwing != null)
        {
            heldItemSwing.SetAttackSpeed(_currentAttackData.attackSpeed);
        }
    }

    public GlobalHelpers.AttackData GetCurrentAttackData()
    {
        return _currentAttackData;
    }

    public bool GetAttackStarted()
    {
        return attackStarted;
    }

    public bool GetIsDefending()
    {
        return isDefending;
    }

    

    // Update is called once per frame
    void Update()
    {
        if (_projectileSpawnPos != null)
        {
            Debug.Log("Projectile Spawn Pos" + _projectileSpawnPos.position);
        }

        Debug.Log("Current Attack Gun" + _currentAttackData?._overHeatCurrentValue);

        if (Input.GetMouseButtonDown(0))
        {
            isMouseHeld = true;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            isMouseHeld = false;
        }

        if (GameReferences.GameReferencesInstance.PlayerClass.GetComponent<PlayerController>() != null)
        {
            if (toolbarManager != null && toolbarManager.GetItemSelected() != null)
            {
                switch (toolbarManager.GetItemSelected().GetWeaponCategories())
                {
                    case WeaponCategories.ArrowProjectileWithLowRateOfFire:
                        BowAttackController();
                        break;
                    case WeaponCategories.Melee:
                        SwordAttackController();
                        break;
                    case WeaponCategories.SingleProjectileWithLowRateOfFire:
                        if (isMouseHeld)
                        {
                            if (Time.time - lastFired >= _currentAttackData?.GetFireRate())
                            {
                                lastFired = Time.time;
                                FireProjectileWithFireRate();
                            }
                        }
                        break;
                    case WeaponCategories.SingleProjectileWithMediumRateOfFire:
                        if (isMouseHeld)
                        {
                            if (Time.time - lastFired >= _currentAttackData?.GetFireRate())
                            {
                                lastFired = Time.time;
                                FireProjectileWithFireRate();
                            }
                        }
                        break;
                    case WeaponCategories.SingleProjectileWithHighRateOfFire:
                        if (isMouseHeld)
                        {
                            if (Time.time - lastFired >= _currentAttackData?.GetFireRate())
                            {
                                lastFired = Time.time;
                                FireProjectileWithFireRate();
                            }
                        }
                        break;
                    case WeaponCategories.ScatterProjectile:
                        if (Input.GetMouseButtonDown(0))
                        {
                            if (Time.time - lastFired >= _currentAttackData?.GetFireRate())
                            {
                                lastFired = Time.time;
                                CloseRangeProjectileAttack();
                            }
                        }
                        break;
                    case WeaponCategories.SingleSniperProjectile:
                        if (Input.GetMouseButtonDown(0))
                        {
                            if (Time.time - lastFired >= _currentAttackData?.GetFireRate())
                            {
                                lastFired = Time.time;
                                FireProjectileWithFireRate();
                            }
                        }
                        break;
                    case WeaponCategories.SingleRocketProjectile:
                        if (Input.GetMouseButtonDown(0))
                        {
                            if (Time.time - lastFired >= _currentAttackData?.GetFireRate())
                            {
                                lastFired = Time.time;
                                FireProjectileWithFireRate();
                            }
                        }
                        break;
                    case WeaponCategories.SingleTrackerRocketProjectile:
                        if (Time.time - lastFired >= _currentAttackData?.GetFireRate())
                        {
                            lastFired = Time.time;
                            FireTrackerRocket();
                        }
                        break;

                }
            }
            DoAttack();
        }
    }

    public bool DoAttackCooldown(bool t_isCoolDownActive)
    {
        bool isCoolDownComplete = false;
        if (t_isCoolDownActive)
        {
            if (_currentAttackTime >= 0)
            {
                _currentAttackTime -= _attackCooldownRate;
                isCoolDownComplete = false;
            }
            else if (_currentAttackTime <= 0)
            {
                isCoolDownComplete = true;
                _currentAttackTime = _attackTimeCooldown;

            }
        }
        return isCoolDownComplete;
    }

    void BowAttackController()
    {
        if (Input.GetMouseButtonDown(1))
        {
            Item arrowItem = arrowSlot.GetItemStored();
            if (arrowItem != null && arrowItem.amount > 0)
            {
                GameReferences.GameReferencesInstance.PlayerClass.SetPlayerCanMover(false);
                attackStarted = true;
            }
        }
    }

    void SwordAttackController()
    {
        if (canAttack)
        {
            if (GameReferences.GameReferencesInstance.PlayerClass.GetIsGrounded())
            {
                if (Input.GetMouseButtonDown(0))
                {
                    if (heldItemSwing != null)
                    {
                        heldItemSwing.StartSwing();
                    }
                    GameReferences.GameReferencesInstance.PlayerClass.SetPlayerCanMover(false);
                    attackStarted = true;
                    if (attackCombo < 3)
                    {
                        attackCombo++;
                    }
                }
            }
        }

        if (_defenceAttackData != null)
        {
            if (Input.GetMouseButtonDown(1))
            {
                isDefending = true;
                canAttack = false;
                _attackAnimation.SetBool("IsDefending", true);
                GameReferences.GameReferencesInstance.PlayerClass.SetPlayerCanMover(false);
            }
            else if (Input.GetMouseButtonUp(1))
            {
                isDefending = false;
                canAttack = true;
                _attackAnimation.SetBool("IsDefending", false);
                GameReferences.GameReferencesInstance.PlayerClass.SetPlayerCanMover(true);
            }
        }

    }

    private void ExitAttackHandler()
    {
        _currentAttackData._isAttacking = false;
        attackStarted = false;
        attackCombo = 0;
        _attackAnimation.ResetTrigger("Attack");
    }

    void FireTrackerRocket()
    {
        if(_projectileSpawnPos == null)
        {
            return;
        }
        if (_currentAttackData._overHeatCurrentValue > 0)
        {
            if (recoilController != null)
            {
                recoilController.ApplyRecoil();
            }

            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = 10f;
            Vector3 worldMousePosition = _playerCamera.ScreenToWorldPoint(mousePosition);
            Vector3 fireDirection = (worldMousePosition - transform.position).normalized;

            GameObject Gun = toolbarManager.GetItemSelected().GetInstantiatedGameObject();
            if (Gun != null)
            {
                _projectileSpawnPos = Gun.transform.Find("ShootPos");
            }


            GameObject projectile = toolbarManager.GetProjectileForProjectileSlot().GetItemStored().GetProjectile();
            // Instantiate the projectile and set its direction
            GameObject firedProjectile = Instantiate(projectile, _projectileSpawnPos.position, Quaternion.identity);
            if (firedProjectile != null)
            {
                _currentAttackData?.DecreaseHeatValue();

                if (attackHealthBar != null)
                {
                    attackHealthBar.SetSlider((int)_currentAttackData._overHeatCurrentValue);
                }

                firedProjectile.GetComponent<Rigidbody2D>().velocity = new Vector2(fireDirection.x * _currentAttackData._projectileSpeed, fireDirection.y * _currentAttackData._projectileSpeed);
                ExplosiveProjectile explosiveProjectileScript = firedProjectile.GetComponent<ExplosiveProjectile>();
                explosiveProjectileScript.SetCamera(_playerCamera);
                explosiveProjectileScript.SetFiringObject(this.gameObject);
                explosiveProjectileScript.SetAttackDamageData(_currentAttackData);

                firedProjectile = null;
            }
        }
    }

    void FireProjectileWithFireRate()
    {
        if (_projectileSpawnPos == null)
        {
            return;
        }
        if (_currentAttackData._overHeatCurrentValue > 0)
        {
            if (recoilController != null)
            {
                recoilController.ApplyRecoil();
            }

            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = 10f;
            Vector3 worldMousePosition = _playerCamera.ScreenToWorldPoint(mousePosition);
            Vector3 fireDirection = (worldMousePosition - transform.position).normalized;

            GameObject Gun = toolbarManager.GetItemSelected().GetInstantiatedGameObject();
            if (Gun != null)
            {
                _projectileSpawnPos = Gun.transform.Find("ShootPos");
            }

            GameObject projectile = toolbarManager.GetProjectileForProjectileSlot().GetItemStored().GetProjectile();

            // Instantiate the projectile and set its direction
            GameObject firedProjectile = Instantiate(projectile, _projectileSpawnPos.position, Quaternion.identity);
            if (firedProjectile != null)
            {
                _currentAttackData?.DecreaseHeatValue();

                if (attackHealthBar != null)
                {
                    attackHealthBar.SetSlider((int)_currentAttackData._overHeatCurrentValue);
                }

                firedProjectile.GetComponent<Rigidbody2D>().velocity = new Vector2(fireDirection.x * _currentAttackData._projectileSpeed, fireDirection.y * _currentAttackData._projectileSpeed);
                Projectile projectileScript = firedProjectile.GetComponent<Projectile>();

                projectileScript.SetCamera(_playerCamera);
                projectileScript.SetFiringObject(this.gameObject);
                projectileScript.SetAttackDamageData(_currentAttackData);
                projectileScript.SetIsExplosive(_currentAttackData._isExplosive);

                firedProjectile = null;
            }
        }

    }

    /// <summary>
    /// Can be used for close range projectile attacks and shotgun style attacks
    /// </summary>
    void CloseRangeProjectileAttack()
    {
        if (_projectileSpawnPos == null)
        {
            return;
        }
        if (_currentAttackData._overHeatCurrentValue > 0)
        {
            if (recoilController != null)
            {
                recoilController.ApplyRecoil();
            }

            Vector3 mousePosition = Input.mousePosition;
            mousePosition.z = 10f;
            Vector3 worldMousePosition = _playerCamera.ScreenToWorldPoint(mousePosition);
            Vector3 fireDirection = (worldMousePosition - transform.position).normalized;

            GameObject Gun = toolbarManager.GetItemSelected().GetInstantiatedGameObject();
            if (Gun != null)
            {
                _projectileSpawnPos = Gun.transform.Find("ShootPos");
            }

            float spreadAngle = 15f;

            // Rotate around Z-axis to create the spread effect for the shotgun
            float baseAngle = Mathf.Atan2(fireDirection.y, fireDirection.x) * Mathf.Rad2Deg;

            for (int i = 0; i < _currentAttackData._projectileCount; i++)
            {
                // Randomize spread within the defined spreadAngle
                float randomSpread = Random.Range(-spreadAngle / 2f, spreadAngle / 2f);
                float currentAngle = baseAngle + randomSpread;

                // Convert angle back to direction vector
                Vector3 pelletDirection = new Vector3(Mathf.Cos(currentAngle * Mathf.Deg2Rad), Mathf.Sin(currentAngle * Mathf.Deg2Rad), 0);

                // Fire a raycast in this direction
                RaycastHit2D hit = Physics2D.Raycast(_projectileSpawnPos.position, pelletDirection, _currentAttackData._range, enemyLayer);

                if (hit.collider != null)
                {
                    // Check if the hit object has a health component (or any relevant component)
                    Debug.Log("Hit " + hit.collider.name);

                    // Apply damage if the object has a health script (this is just an example)
                    HealthComponent targetHealth = hit.collider.GetComponent<HealthComponent>();
                    if (targetHealth != null)
                    {
                        targetHealth.DoDamageToHealth(_currentAttackData.GetAttackRandomDamage());
                    }
                }

                // Optional: Debug draw the raycast in the Scene view
                Debug.DrawRay(_projectileSpawnPos.position, pelletDirection * _currentAttackData._range, UnityEngine.Color.red, 1.0f);
            }
        }
    }

    void ShootArrow()
    {
        if (_projectileSpawnPos == null)
        {
            return;
        }

        Item arrowItem = arrowSlot.GetItemStored();
        if (arrowItem == null && arrowItem.amount <= 0)
        {
            return;
        }

        arrowItem.amount--;

        toolbarManager.GetProjectileForProjectileSlot().GetItemStored().SetArrowBasedOnElementalEffect();

        Vector3 mouseScreenPos = Input.mousePosition;
        mouseScreenPos.z = 10;
        Vector2 mousePos = _playerCamera.ScreenToWorldPoint(mouseScreenPos);
        float clampYMin = GameReferences.GameReferencesInstance.PlayerClass.transform.position.y - clampOffset;
        float clampYMax = GameReferences.GameReferencesInstance.PlayerClass.transform.position.y + clampOffset;
        float clampedMouseY = Mathf.Clamp(mousePos.y, clampYMin, clampYMax);
        Vector2 dir = new Vector2(mousePos.x, clampedMouseY) - new Vector2(_projectileSpawnPos.position.x, _projectileSpawnPos.position.y);

        GameObject projectile = toolbarManager.GetProjectileForProjectileSlot().GetItemStored().GetProjectile();
        
        GameObject arrowSpawned = Instantiate(projectile, _projectileSpawnPos.position, _projectileSpawnPos.rotation);

        //if (player.isFacingLeft)
        //{
        //    directionX = -10;
        //}
        //else
        //{
        //    directionX = 10;
        //}

        arrowSpawned.GetComponent<Rigidbody2D>().velocity = new Vector2(directionX * _currentAttackData._projectileSpeed, dir.y * _currentAttackData._projectileSpeed);
        Projectile arrowScript = arrowSpawned.GetComponent<Projectile>();
        arrowScript.SetAreClimable(arrowItem.GetAreClimable());
        arrowScript.SetCamera(_playerCamera);
        arrowScript.SetFiringObject(this.gameObject);
        arrowScript.SetAttackDamageData(_currentAttackData);

        //Set up Arrow ElementalEffect
        if (arrowItem.GetElementalEffect() != GlobalHelpers.ElementalEffects.None)
        {
            arrowScript.SetArrowElementalEffect(arrowItem.GetElementalEffect());
            arrowScript.SetElementalEffectActive();
        }

        _attackAnimation.SetTrigger("Attack");
        GameReferences.GameReferencesInstance.PlayerClass.SetPlayerCanMover(true);
    }

    void DoAttack()
    {
        if (heldItemSwing != null)
        {
            canDoAttackDamage = heldItemSwing.GetCanDamage();
            attackStarted = heldItemSwing.GetSwinging();
        }
        if (attackStarted && canDoAttackDamage)
        {
            canUpdateComboCount = false;
            Collider2D[] enemyHitColliders = Physics2D.OverlapCircleAll
            (
                /*player.isFacingLeft ? _currentAttackLeftPos.position :*/ _currentAttackRightPos.position,
                _currentAttackData._attackRange,
                LayerMask.GetMask("Enemy")
            );

            foreach (Collider2D enemyHitCollider in enemyHitColliders)
            {
                if (enemyHitCollider.gameObject.GetComponent<BossCharacterController>())
                {
                    BossMeleeAttack(enemyHitCollider);
                }
                else
                {
                    NormalMeleeAttack(enemyHitCollider);
                    
                }
            }
        }
    }

    void BossMeleeAttack(Collider2D enemyHitCollider)
    {
        HealthComponent healthComponent = enemyHitCollider.gameObject.GetComponent<HealthComponent>();
        if (healthComponent && healthComponent.GetIsAlive())
        {
            float staggerDamageToApply = 0.0f;
            GlobalHelpers.BossDamageOnBodyPartsValues bossDamageOnBodyPartsValues = new BossDamageOnBodyPartsValues(Random.Range(8.0f, 15.0f), Random.Range(4.0f, 8.0f), Random.Range(10.0f, 18.0f));

            if (enemyHitCollider.GetType() == typeof(CircleCollider2D))
            {
                staggerDamageToApply = bossDamageOnBodyPartsValues.head;
            }
            else if (enemyHitCollider.GetType() == typeof(CapsuleCollider2D))
            {
                staggerDamageToApply = bossDamageOnBodyPartsValues.legs;
            }
            else
            {
                staggerDamageToApply = bossDamageOnBodyPartsValues.chest;
            }

            healthComponent.DoStaggerDamage(staggerDamageToApply);

            if (toolbarManager.GetItemAtSelectedSlot().GetElementalEffect() != GlobalHelpers.ElementalEffects.None)
            {
                elementalEffectScript.ActiveEffectOnObject(enemyHitCollider.gameObject, true, toolbarManager.GetItemAtSelectedSlot().GetElementalEffect());
            }
        }
    }

    void NormalMeleeAttack(Collider2D enemyHitCollider)
    {
        HealthComponent healthComponent = enemyHitCollider.gameObject.GetComponent<HealthComponent>();
        if (healthComponent && healthComponent.GetIsAlive())
        {
            AttackKnockback attackKnockback = enemyHitCollider.gameObject.GetComponent<AttackKnockback>();
            Vector2 dir = (enemyHitCollider.transform.position - transform.position).normalized;
            float knockbackX = dir.x * 5.0f;
            float knockbackY = 3.0f;

            if (attackKnockback != null)
            {
                attackKnockback.Knockback(knockbackX, knockbackY);
            }

            float attackDamageToApply = _currentAttackData.GetAttackRandomDamage();

            healthComponent.DoDamageToHealth(attackDamageToApply);

            enemyHitCollider.gameObject.GetComponent<EnemyAttackComponent>().SetCanAttack(false, GlobalHelpers.AttackTypes.Sword);
            enemyHitCollider.gameObject.GetComponent<HealthComponent>().SetISTakingDamage(true);

            if (toolbarManager.GetItemAtSelectedSlot().GetElementalEffect() != GlobalHelpers.ElementalEffects.None)
            {
                elementalEffectScript.ActiveEffectOnObject(enemyHitCollider.gameObject, true, toolbarManager.GetItemAtSelectedSlot().GetElementalEffect());
            }
        }
    }
}
