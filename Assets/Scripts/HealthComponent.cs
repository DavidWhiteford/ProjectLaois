using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Laois;
using System;

public class HealthComponent : MonoBehaviour
{
    Animator animator;

    public event EventHandler OnDeathEventHandler;

    public float _staggerValue;
    public float _healthVal;
    public float _maxHealth;
    public float _minHealth;
    [SerializeField] float _enragedHealth;
    public float _fallingDamageVal;
    [SerializeField] List<TextMeshProUGUI> stateTexts = new List<TextMeshProUGUI>();
    [SerializeField] GlobalHelpers.FullResistance fullResistance = GlobalHelpers.FullResistance.None;
    [SerializeField] List<GlobalHelpers.TakeDamageType> takeDamageType;
    [SerializeField] GlobalHelpers.TakeDamageDuringStance TakeDamageDuringStance = GlobalHelpers.TakeDamageDuringStance.Always;

    bool _isAlive;
    bool _isTakingDamage;

    public float _damageShockTimeCooldown;
    public float _currentdamageShockTime;
    public float _damageShockCooldownRate;

    public bool _canTakeDamage;
    public bool isAiController;
    public bool isStaggered;
    public bool isEnraged;

    public bool isInDeathAnim;
    public SliderBar healthBar = null;

    [SerializeField]GlobalHelpers.ArmourStates armourStates;
    GlobalHelpers.ResistancesStateValues resistancesStateValues;

    //flash variables
    [Header("flash variables")]
    private SpriteRenderer _spriteRenderer;
    private Material _originalMat;
    private Coroutine flashRoutine;
    
    [SerializeField] private Material _flashMat;

    [SerializeField] private float _flashDuration;

    public float _staggerTimeCooldown = 0.0f;
    public float _currentStaggerTime = 0.0f;
    public float _staggerCooldownRate = 0.0f;

    GameObject PlayerSprites;

    public void SetEnragedHealthValue(float t_enreagedHealthVal)
    {
        _enragedHealth = t_enreagedHealthVal;
    }

    private void Start()
    {
        OnDeathEventHandler += HealthComponent_OnDeathEventHandler;

        animator = GetComponent<Animator>();
        
        _staggerTimeCooldown = 50.0f;
        _currentStaggerTime = _staggerTimeCooldown;
        _staggerCooldownRate = 0.02f;

        _spriteRenderer = gameObject.GetComponent<SpriteRenderer>();
 
        if(_spriteRenderer == null)
        {
            _spriteRenderer = gameObject.transform.GetChild(0).gameObject.GetComponent<SpriteRenderer>();
        }
        _originalMat = _spriteRenderer.material;

        _damageShockTimeCooldown = 10.0f;
        _staggerValue = 0.0f;
        _currentdamageShockTime = _damageShockTimeCooldown;
        _damageShockCooldownRate = 0.05f;
        _healthVal = 100.0f;
        _maxHealth = 100.0f;
        _minHealth = 10.0f;
        _fallingDamageVal = 35.0f;
        _isAlive = true;
        _canTakeDamage = true;
        _isTakingDamage = false;
        isInDeathAnim = false;

        if (healthBar != null)
        {
            healthBar.SetMaxSlider((int)_maxHealth);
        }
        
    }

    private void HealthComponent_OnDeathEventHandler(object sender, EventArgs e)
    {
        animator.SetBool("IsDead", true);
    }

    public void ResetHealth()
    {
        _healthVal = 100.0f;
        SetIsAlive();
        animator.SetBool("IsAlive", true);
        healthBar.SetSlider((int)_maxHealth);
    }


    private void Update()
    {
        if(isStaggered)
        {
            animator.SetBool("IsStaggered", true);
        }
        if(isEnraged)
        {
            animator.SetBool("IsEnraged", true);
        }
        if(_isAlive)
        {
            SetIsAlive();
        }

        if(_healthVal > _maxHealth)
        {
            _healthVal = _maxHealth;
        }
    }

    public bool DoStaggerCooldown(bool t_isCoolDownActive)
    {
        bool isCoolDownComplete = false;
        if (t_isCoolDownActive)
        {
            if (_currentStaggerTime >= 0)
            {
                _currentStaggerTime -= _staggerCooldownRate;
                isCoolDownComplete = false;
            }
            else if (_currentStaggerTime <= 0)
            {
                isCoolDownComplete = true;
                _currentStaggerTime = _staggerTimeCooldown;
            }
        }
        return isCoolDownComplete;
    }

    public void DoDamageFlash()
    {
        if (flashRoutine != null)
        {
            StopCoroutine(flashRoutine);
        }

        flashRoutine = StartCoroutine(DamageFlashRoutine());
    }

    private IEnumerator DamageFlashRoutine()
    {
        _spriteRenderer.material = _flashMat;
        yield return new WaitForSeconds(_flashDuration);
        _spriteRenderer.material = _originalMat;
        flashRoutine = null;
    }

    public bool GetIsAlive()
    {
        return _isAlive;
    }

    public bool GetISTakingDamage()
    {
        return _isTakingDamage;
    }

    public bool HealthDamageShockCooldown(bool t_isCoolDownActive)
    {
        bool isCoolDownComplete = false;
        if (t_isCoolDownActive)
        {
            if (_currentdamageShockTime >= 0)
            {
                _currentdamageShockTime -= _damageShockCooldownRate;
                isCoolDownComplete = false;
            }
            else if (_currentdamageShockTime <= 0)
            {
                isCoolDownComplete = true;
                _currentdamageShockTime = _damageShockTimeCooldown;

            }
        }
        return isCoolDownComplete;
    }
    public void SetISTakingDamage(bool _isTakingDamage)
    {
        this._isTakingDamage = _isTakingDamage;
    }

    public void DecreaseArmourStates(GlobalHelpers.ArmourStates armourStates)
    {
        this.armourStates.Defence -= armourStates.Defence;
        this.armourStates.SpeedDecrease -= armourStates.SpeedDecrease;
        this.armourStates.SpeedIncrease -= armourStates.SpeedIncrease;
        this.armourStates.PierceDefence -= armourStates.PierceDefence;
        this.armourStates.ElementalResistance -= armourStates.ElementalResistance;
        this.armourStates.ExplosiveResistance -= armourStates.ExplosiveResistance;
        if(gameObject.tag == "Player")
        {
            SetArmourStatesText();
        }
    }

    public void IncreaseSetArmourStates(GlobalHelpers.ArmourStates armourStates)
    {
        this.armourStates.Defence += armourStates.Defence;
        this.armourStates.SpeedDecrease += armourStates.SpeedDecrease;
        this.armourStates.SpeedIncrease += armourStates.SpeedIncrease;
        this.armourStates.PierceDefence += armourStates.PierceDefence;
        this.armourStates.ElementalResistance += armourStates.ElementalResistance;
        this.armourStates.ExplosiveResistance += armourStates.ExplosiveResistance;
        if (gameObject.tag == "Player")
        {
            SetArmourStatesText();
        }
    }

    public void DecreaseResistancesStates(GlobalHelpers.ResistancesStateValues resistanceStateVals)
    {
        this.resistancesStateValues.fireResisitance -= resistanceStateVals.fireResisitance;
        this.resistancesStateValues.waterResisitance -= resistanceStateVals.waterResisitance;
        this.resistancesStateValues.stoneResisitance -= resistanceStateVals.stoneResisitance;
        this.resistancesStateValues.meleeResistance -= resistanceStateVals.meleeResistance;
        this.resistancesStateValues.fallDamageResistance -= resistanceStateVals.fallDamageResistance;
        this.resistancesStateValues.physicalResistance -= resistanceStateVals.physicalResistance;
    }

    public void IncreaseResistancesStates(GlobalHelpers.ResistancesStateValues resistanceStateVals)
    {
        this.resistancesStateValues.fireResisitance += resistanceStateVals.fireResisitance;
        this.resistancesStateValues.waterResisitance += resistanceStateVals.waterResisitance;
        this.resistancesStateValues.stoneResisitance += resistanceStateVals.stoneResisitance;
        this.resistancesStateValues.meleeResistance += resistanceStateVals.meleeResistance;
        this.resistancesStateValues.fallDamageResistance += resistanceStateVals.fallDamageResistance;
        this.resistancesStateValues.physicalResistance += resistanceStateVals.physicalResistance;
    }

    public void SetArmourStatesText()
    {
        stateTexts[0].text = armourStates.Defence.ToString();
        stateTexts[1].text = armourStates.SpeedDecrease.ToString();
        stateTexts[2].text = armourStates.SpeedIncrease.ToString();
        stateTexts[3].text = armourStates.PierceDefence.ToString();
        stateTexts[4].text = armourStates.ElementalResistance.ToString();
        stateTexts[5].text = armourStates.ExplosiveResistance.ToString();
    }

    public void SetArmourState(GlobalHelpers.ArmourStates armourStates)
    {
        this.armourStates = armourStates;
    }

    public void SetResistanceStateVals(GlobalHelpers.ResistancesStateValues resistancesStateValues)
    {
        this.resistancesStateValues = resistancesStateValues;
    }

    public float GetHealthVal()
    {
        return _healthVal;
    }

    public void IncreaseHealth(float t_increaseVal)
    {
        if (_healthVal < _maxHealth)
        {
            _healthVal += t_increaseVal;
        }
        else if(_healthVal >= _maxHealth)
        {
            _healthVal = _maxHealth;
        }
        if (healthBar != null)
        {
            healthBar.SetSlider((int)_healthVal);
        }
    }

    public void SetIsAlive()
    {
        if (_healthVal < _minHealth)
        {
            OnDeathEventHandler?.Invoke(this, EventArgs.Empty);
        }
        else
        {
            _isAlive = true;
        }
    }

    public void SetIsEnraged()
    {
        if (_healthVal < _enragedHealth)
        {
            isEnraged = true;
        }
        else
        {
            isEnraged = false;
        }
    }


    public void SetIsStaggered()
    {
        if (_staggerValue >= 100.0f)
        {
            isStaggered = true;
        }
        else
        {
            isStaggered = false;
        }
    }


    public void DoPierceDamageToHealth(float t_damageAmount)
    {
        if (_canTakeDamage)
        {
            if (_healthVal > 0.0f)
            {
                _healthVal -= (t_damageAmount - (t_damageAmount * (armourStates.PierceDefence / 100)));
                Instantiate(Assets.Instance.bloodEffect, transform.position, Quaternion.identity);
                DoDamageFlash();
                if (healthBar != null)
                {
                    healthBar.SetSlider((int)_healthVal);
                }
            }
        }
        SetIsEnraged();
        SetIsAlive();
    }

    public void FireHealingToHealth(float t_healAmount)
    {
        if (_healthVal > 0.0f)
        {
            _healthVal += t_healAmount;
            Instantiate(Assets.Instance.healEffect, transform.position, Quaternion.identity);
            if (healthBar != null)
            {
                healthBar.SetSlider((int)_healthVal);
            }
        }
    }

    public void FireDamageToHealth(float t_damageAmount)
    {
        if (fullResistance != GlobalHelpers.FullResistance.Fire)
        { 
            if (_canTakeDamage)
            {
                if (_healthVal > 0.0f)
                {
                    float damageAmount = t_damageAmount;
                    if (resistancesStateValues.fireResisitance != 0)
                    {
                        float damageResistanceAmount = t_damageAmount * (resistancesStateValues.fireResisitance / 100);
                        damageAmount = t_damageAmount - damageResistanceAmount;
                    }

                    DoDamageFlash();
                    _healthVal -= damageAmount;
                    Instantiate(Assets.Instance.bloodEffect, transform.position, Quaternion.identity);
                    if (healthBar != null)
                    {
                        healthBar.SetSlider((int)_healthVal);
                    }
                }
            }
        }
        SetIsEnraged();
        SetIsAlive();
    }

    public void WaterHealingToHealth(float t_healAmount)
    {
        if (_healthVal > 0.0f)
        {
            _healthVal += t_healAmount;
            Instantiate(Assets.Instance.healEffect, transform.position, Quaternion.identity);
            if (healthBar != null)
            {
                healthBar.SetSlider((int)_healthVal);
            }
        }
    }



    public void WaterDamageToHealth(float t_damageAmount)
    {
      
        if (fullResistance != GlobalHelpers.FullResistance.Water)
        {
            if (_canTakeDamage)
            {
                if (_healthVal > 0.0f)
                {
                    float damageAmount = t_damageAmount;
                    if (resistancesStateValues.waterResisitance != 0)
                    {
                        float damageResistanceAmount = t_damageAmount * (resistancesStateValues.waterResisitance / 100);
                        damageAmount = t_damageAmount - damageResistanceAmount;
                    }

                    DoDamageFlash();
                    _healthVal -= damageAmount;
                    Instantiate(Assets.Instance.bloodEffect, transform.position, Quaternion.identity);
                    if (healthBar != null)
                    {
                        healthBar.SetSlider((int)_healthVal);
                    }
                }
            }
        }
        SetIsEnraged();
        SetIsAlive();
    }

    public void StoneDamageToHealth(float t_damageAmount)
    {
        if (fullResistance != GlobalHelpers.FullResistance.Stone)
        {
            if (_canTakeDamage)
            {
                if (_healthVal > 0.0f)
                {
                    float damageAmount = t_damageAmount;
                    if (resistancesStateValues.stoneResisitance != 0)
                    {
                        float damageResistanceAmount = t_damageAmount * (resistancesStateValues.stoneResisitance / 100);
                        damageAmount = t_damageAmount - damageResistanceAmount;
                    }

                    DoDamageFlash();
                    _healthVal -= damageAmount;
                    Instantiate(Assets.Instance.bloodEffect, transform.position, Quaternion.identity);
                    if (healthBar != null)
                    {
                        healthBar.SetSlider((int)_healthVal);
                    }
                }
            }
        }
        SetIsEnraged();
        SetIsAlive();
    }

    public void AirDamageToHealth(float t_damageAmount)
    {
        if (fullResistance != GlobalHelpers.FullResistance.Air)
        {
            if (_canTakeDamage)
            {
                if (_healthVal > 0.0f)
                {
                    float damageAmount = t_damageAmount;
                    if (resistancesStateValues.rangeResitance != 0)
                    {
                        float damageResistanceAmount = t_damageAmount * (resistancesStateValues.rangeResitance / 100);
                        damageAmount = t_damageAmount - damageResistanceAmount;
                    }

                    DoDamageFlash();
                    _healthVal -= damageAmount;
                    Instantiate(Assets.Instance.bloodEffect, transform.position, Quaternion.identity);
                    if (healthBar != null)
                    {
                        healthBar.SetSlider((int)_healthVal);
                    }
                }
            }
        }
        SetIsEnraged();
        SetIsAlive();
    }

    public void ExplosiveDamageToHealth(float t_damageAmount)
    {
        if (fullResistance != GlobalHelpers.FullResistance.Air)
        {
            if (_canTakeDamage)
            {
                if (_healthVal > 0.0f)
                {
                    float damageAmount = t_damageAmount;
                    if (resistancesStateValues.rangeResitance != 0)
                    {
                        float damageResistanceAmount = t_damageAmount * (resistancesStateValues.rangeResitance / 100);
                        damageAmount = t_damageAmount - damageResistanceAmount;
                        damageAmount = damageAmount - (damageAmount * armourStates.ExplosiveResistance);
                    }
                    if(damageAmount <= 0)
                    {
                        damageAmount = 10;
                    }

                    DoDamageFlash();
                    _healthVal -= damageAmount;
                    Instantiate(Assets.Instance.bloodEffect, transform.position, Quaternion.identity);
                    if (healthBar != null)
                    {
                        healthBar.SetSlider((int)_healthVal);
                    }
                }
            }
        }
        SetIsEnraged();
        SetIsAlive();
    }

    public void DoStaggerDamage(float t_staggerAmount)
    {
        if (_staggerValue < 100.0f)
        {
            _staggerValue += (t_staggerAmount - (t_staggerAmount * (armourStates.Defence / 100)));
            Debug.Log("Boss Damage" + _staggerValue);
            DoDamageFlash();
            Instantiate(Assets.Instance.bloodEffect, transform.position, Quaternion.identity);
        }
        SetIsStaggered();
    }

    public void DoDamageToHealth(float t_damageAmount)
    {
        if (_canTakeDamage)
        {
            if (_healthVal > 0.0f)
            {
                _healthVal -= t_damageAmount - (t_damageAmount * (armourStates.Defence / 100));
                DoDamageFlash();
                Instantiate(Assets.Instance.bloodEffect, transform.position, Quaternion.identity);
                if (healthBar != null)
                {
                    healthBar.SetSlider((int)_healthVal);
                }
                _canTakeDamage = false;
            }
        }
        SetIsEnraged();
        SetIsAlive();
    }

    public void OnlyTakeObjectAndStaggerDamage(float t_damageAmount, Transform damagingObjectTrans)
    {
        if (_canTakeDamage)
        {
            if (_healthVal > 0.0f)
            {
                if (isStaggered)
                {
                    _healthVal -= (t_damageAmount - (t_damageAmount * (armourStates.Defence / 100)));
                    DoDamageFlash();
                    Instantiate(Assets.Instance.bloodEffect, transform.position, Quaternion.identity);
                    if (healthBar != null)
                    {
                        healthBar.SetSlider((int)_healthVal);
                    }
                }
            }
        }
        SetIsEnraged();
        SetIsAlive();
    }


    public void KillDeadPlayer(Camera camera)
    {
        if(isAiController)
        {
            Plane[] planes = GeometryUtility.CalculateFrustumPlanes(camera);
            if(!GeometryUtility.TestPlanesAABB(planes, GetComponent<BoxCollider2D>().bounds) && isInDeathAnim)
            {
                GameReferences.GameReferencesInstance.UnRegisterEnemies();
                Destroy(this.gameObject);
            }
        }
       
    }

    public void FallingDamage(float velocityY)
    {
        if(_healthVal > 0.0f)
        {
            if(Mathf.Abs(velocityY) >= _fallingDamageVal)
            {
                Instantiate(Assets.Instance.bloodEffect, transform.position, Quaternion.identity);
                Debug.Log("Fall Damage");
                _healthVal -= _fallingDamageVal;
                if (healthBar != null)
                {
                    healthBar.SetSlider((int)_healthVal);
                }
            }
        }
        SetIsEnraged();
        SetIsAlive();
    }

    public void SetDeathMenuForPlayerActive()
    {
        GameObject menuManager = GameObject.FindGameObjectWithTag("MenuManager");
        if(menuManager != null)
        {
            menuManager.GetComponent<CraftingManager>().SetActiveDeathMenu();
        }
    }
}
