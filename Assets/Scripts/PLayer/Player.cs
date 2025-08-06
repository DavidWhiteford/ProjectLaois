 using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using static GlobalHelpers;

[RequireComponent(typeof(PlayerController))]
public class Player : MonoBehaviour
{
    GlobalHelpers.PlayerLootLevel playerLootLevel = GlobalHelpers.PlayerLootLevel.None;

    InventoryCraftingMenu inventoryCraftingMenu;
    [SerializeField] Inventory_UI inventory_UI;
    GlobalHelpers.ArmourStates allArmourStates;
    
    List<GlobalHelpers.StatusEffectObject> statusEffectObjects = new List<GlobalHelpers.StatusEffectObject>();

    public ParticleSystem dust;

    public Light2D playerEyesLight2DLeft;

    public float jumpHeight = 4;
    public float timeToJumpApex = .4f;
    public float knockBackCount;
    public float knockBackTime;

    float accAirborneTime = .2f;
    float accGroundedTime = .1f;
    public float finalMoveSpeed = 0;
    float jogMoveSpeed = 6;
    float sprintMoveSpeed = 10;

    public Transform swordAttackPos;

    float gravity;
    float jumpVel;

    public Vector3 velocity;
    Vector3 knockBackVelocity;

    float velXSmoothing;
    Animator animator;
    PlayerController playerController;

    public HealthComponent healthComponent;
    public MoneyController moneyComponent;
    AttackComponent attackComponenet;

    SpriteRenderer spi;

    bool canMove = true;
    bool knockbackStarted = false;

    public bool isInCave = false;
    public bool knockBackFromRight;
    bool isLeft = false;
    bool inCave = false;
    bool doubleJump = false;
    bool isGrounded = true;
    bool canSprint = true;
    bool isSinking = false;

    GameObject PlayerSprites;

    public bool GetIsGrounded()
    {
        return isGrounded;
    }

    public bool GetIsLeft()
    {
        return isLeft;
    }

    public void SetIsSinking(bool t_isSinking)
    {
        isSinking = t_isSinking;
    }

    private void ExitAttackHandler()
    {
  
    }

    public void SetKnockBackVector(float t_knockbackForceX, float t_knockbackForceY)
    {
        knockBackVelocity = new Vector3(t_knockbackForceX, t_knockbackForceY, 0);
    }

    public void SetKnockbackStarted(bool t_knockbackStarted)
    {
        knockbackStarted = t_knockbackStarted;
    }

    public void AddToStatusEffect(GlobalHelpers.StatusEffectObject t_statusEffectOnObjectToAdd, StatusEffects t_statusEffects)
    {
        if (statusEffectObjects.Count != 0)
        {
            foreach (GlobalHelpers.StatusEffectObject statusEffectObject in statusEffectObjects)
            {
                if (statusEffectObject.GetStatusEffectType() != t_statusEffects)
                {
                    statusEffectObjects.Add(t_statusEffectOnObjectToAdd);
                }
            }
        }
        else
        {
            statusEffectObjects.Add(t_statusEffectOnObjectToAdd);
        }
    }

    public void RemoveStatusEffect(StatusEffects t_statusEffects)
    {
        if (statusEffectObjects.Count != 0)
        {
            foreach (GlobalHelpers.StatusEffectObject statusEffectObject in statusEffectObjects)
            {
                if (statusEffectObject.GetStatusEffectType() == t_statusEffects)
                {
                    statusEffectObjects.Remove(statusEffectObject);
                }
            }
        }
    }

    public void ClearStatusEffectList()
    {
        statusEffectObjects.Clear();
    }

    public List<GlobalHelpers.StatusEffectObject> GetStatusEffect()
    {
        return statusEffectObjects;
    }

    public GlobalHelpers.StatusEffectObject GetStatusEffectFromEffectName(StatusEffects statusEffectToFind)
    {
        foreach (GlobalHelpers.StatusEffectObject statusEffect in statusEffectObjects)
        {
            if (statusEffect.GetStatusEffectType() == statusEffectToFind)
            {
                return statusEffect;
            }
        }
        return null;
    }

    void Start()
    {
        PlayerCheckpointController playerCheckpointController = GetComponent<PlayerCheckpointController>();
        if(playerCheckpointController != null)
        {
            playerCheckpointController.SetCurrentCheckpointTransform(transform.position);
        }
        
        SetKnockBackVector(6, 6);

        inventoryCraftingMenu = new InventoryCraftingMenu();
        inventory_UI.SetInventory(inventoryCraftingMenu);

        if (Assets.Instance != null)
        {
            //if(Assets.Instance._GAMESTATUS == GlobalHelpers.GAMESTATUS.DEBUG)
            //{
            //    if (inventoryCraftingMenu != null)
            //    {
            //        if (inventoryCraftingMenu.currentInventorySlots < inventoryCraftingMenu.maxInventorySlots)
            //        {
            //            Item item = new Item(
            //                GlobalHelpers.itemTextType.Weapon,
            //                GlobalHelpers.ItemType.StandardArrow,
            //                10,
            //                20,
            //                Item.SlotType.ArrowSlot,
            //                GlobalHelpers.ItemLevel.Lvl1,
            //                WeaponType.None,
            //                false,
            //                GlobalHelpers.ElementalEffects.None,
            //                StateTypesResistance.None
            //            );

            //            Item swodItem = new Item(
            //                GlobalHelpers.itemTextType.Weapon, 
            //                GlobalHelpers.ItemType.SwordItem, 
            //                1, 
            //                0, 
            //                Item.SlotType.ToolBarSlot,
            //                GlobalHelpers.ItemLevel.Lvl1, 
            //                WeaponType.Sword, 
            //                true, 
            //                GlobalHelpers.ElementalEffects.None, 
            //                GlobalHelpers.StateTypesResistance.None
            //            );

            //            inventoryCraftingMenu.AddItem(item);
            //            inventoryCraftingMenu.AddItem(swodItem);
            //        }
            //    }
            //}
        }

        finalMoveSpeed = jogMoveSpeed;
        attackComponenet = GetComponent<AttackComponent>();
        playerController = GetComponent<PlayerController>();
        healthComponent = GetComponent<HealthComponent>();
        moneyComponent = GetComponent<MoneyController>();
        animator = GetComponent<Animator>();
        animator.SetBool("IsAlive", true);
        gravity = -(2 * jumpHeight) / Mathf.Pow(timeToJumpApex, 2);
        jumpVel = Mathf.Abs(gravity) * timeToJumpApex;
        spi = gameObject.GetComponent<SpriteRenderer>();
        SetNaturalDefence();
    }

    public void SetPlayerLootLevel(GlobalHelpers.PlayerLootLevel playerLootLevel)
    {
        this.playerLootLevel = playerLootLevel;
    }

    public GlobalHelpers.PlayerLootLevel GetPlayerLootLevel()
    {
        return playerLootLevel;
    }

    void SetNaturalDefence()
    {
        this.allArmourStates.Defence = 10;
        this.allArmourStates.SpeedDecrease = 1;
        this.allArmourStates.SpeedIncrease = 1;
        this.allArmourStates.PierceDefence = 5;
        this.allArmourStates.ElementalResistance = 8;
        healthComponent.SetArmourState(this.allArmourStates);
    }

    public InventoryCraftingMenu GetInventoryCraftingMenu()
    {
        return inventoryCraftingMenu;
    }

    void CreateDustParticle()
    {
        dust.Play();
    }

    void CheckStatusEffectsCountdownAndReset()
    {
        if (statusEffectObjects.Count != 0)
        {
            foreach (GlobalHelpers.StatusEffectObject statusEffects in statusEffectObjects)
            {
                if (statusEffects.GetIsEffectActive())
                {
                    if (statusEffects.GetAttackCountDown().DoAttackCooldown(true))
                    {
                        if (statusEffects.GetStatusEffectType() == StatusEffects.SlowDown)
                        {
                            canSprint = true;
                        }
                        else if (statusEffects.GetStatusEffectType() != StatusEffects.Sinking)
                        {
                            statusEffectObjects.Remove(statusEffects);
                        }
                    }
                }
            }
        }
    }

    void Update()
    {
        CheckStatusEffectsCountdownAndReset();

        CheckIfPlayerBeingKnockedBack();
     
        if (healthComponent.GetIsAlive())
        {
            animator.SetFloat("VelY", velocity.y);
            if (isGrounded && !Input.GetButton("Jump"))
            {
                doubleJump = false;
            }

            if (canMove)
            {
                if (playerController.collisions.above)
                {
                    healthComponent.FallingDamage(velocity.y);
                    velocity.y = 0;
                }
                if(playerController.collisions.below)
                {
                    healthComponent.FallingDamage(velocity.y);
                    velocity.y = 0;
                    isGrounded = true;
                    animator.SetBool("Grounded", isGrounded);
                }
                
                HandlePlayerMovement();
            }
            else
            {
                if(GetComponent<AttackComponent>() != null && !GetComponent<AttackComponent>().GetIsDefending() && knockbackStarted)
                {
                    if (knockBackFromRight)
                    {
                        
                        velocity = new Vector3(-knockBackVelocity.x, knockBackVelocity.y, 0);
                    }
                    else
                    {
                        velocity = new Vector3(knockBackVelocity.x, knockBackVelocity.y, 0);
                    }

                    knockBackCount -= Time.deltaTime;

                    playerController.Move(velocity * Time.deltaTime);
                }
            }
        }
        else
        {
            animator.SetBool("IsAlive", healthComponent.GetIsAlive());
        }

    }

    void CheckStatusEffects()
    {
        if (statusEffectObjects.Count != 0)
        {
            foreach (GlobalHelpers.StatusEffectObject statusEffects in statusEffectObjects)
            {
                if (statusEffects.GetStatusEffectType() == StatusEffects.SlowDown && !statusEffects.GetIsEffectActive())
                {
                    SlowDownStatusEffectOnObject slowDownStatusEffectOnObject = (SlowDownStatusEffectOnObject)statusEffects;
                    finalMoveSpeed = finalMoveSpeed - slowDownStatusEffectOnObject.GetSlowDownAmount();
                    canSprint = false;
                    statusEffects.SetIsEffectActive(true);
                }
                else if(statusEffects.GetStatusEffectType() == StatusEffects.Sinking && !statusEffects.GetIsEffectActive())
                {
                    SinkuingStatusEffectOnObject sinkuingStatusEffectOnObject = (SinkuingStatusEffectOnObject)statusEffects;
                    velocity.y = -sinkuingStatusEffectOnObject.GetSinkingAmount();
                    canSprint = false;
                    isSinking = true;
                    isGrounded = true;
                    animator.SetBool("Grounded", isGrounded);
                    statusEffects.SetIsEffectActive(true);
                }
            }
        }
    }

    private void UpdateAnimationAndMove(Vector2 input)
    {
        if (input != Vector2.zero)
        {
            animator.SetFloat("inputMag", input.x);
            animator.SetBool("Moving", true);
        }
        else
        {
            animator.SetBool("Moving", false);
        }
    }

    void HandlePlayerMovement()
    {
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        bool isMoving = false;
        if (input.x > 0 || input.x < 0)
        {
            isMoving = true;
        }
        else if (input.x == 0)
        {
            isMoving = false;
            velocity.x = 0;
        }

        UpdateAnimationAndMove(input);
        HandleSprintingAndJumping(isMoving);

        if (!isSinking)
        {
            velocity.y += gravity * Time.deltaTime;
        }
        else
        {
            Jump();
        }
        CheckStatusEffects();
        FlipPlayerSprite(velocity);
        float targetVelocityX = input.x * finalMoveSpeed;
        velocity.x = Mathf.SmoothDamp(velocity.x, targetVelocityX, ref velXSmoothing, (playerController.collisions.below) ? accGroundedTime : accAirborneTime);
    
        if (GetComponent<AttackComponent>() != null && !GetComponent<AttackComponent>().GetIsDefending())
        { 
            playerController.Move(velocity * Time.deltaTime);
        }
    }

    void HandleSprintingAndJumping(bool isMoving)
    {
        if (canSprint)
        {
            if (Input.GetKeyDown(KeyCode.LeftShift) && playerController.collisions.below && isMoving)
            {
                CreateDustParticle();
                finalMoveSpeed = sprintMoveSpeed + (allArmourStates.SpeedIncrease - allArmourStates.SpeedDecrease);
                if (statusEffectObjects.Count != 0)
                {
                    foreach (GlobalHelpers.StatusEffectObject statusEffects in statusEffectObjects)
                    {
                        if (statusEffects.GetStatusEffectType() == StatusEffects.SlowDown && !statusEffects.GetIsEffectActive())
                        {
                            SlowDownStatusEffectOnObject slowDownStatusEffectOnObject = (SlowDownStatusEffectOnObject)statusEffects;
                            finalMoveSpeed = finalMoveSpeed - slowDownStatusEffectOnObject.GetSlowDownAmount();
                            statusEffects.SetIsEffectActive(true);
                        }
                    }
                }
            }
            else if (Input.GetKeyUp(KeyCode.LeftShift))
            {
                finalMoveSpeed = jogMoveSpeed + (allArmourStates.SpeedIncrease - allArmourStates.SpeedDecrease);
            }
        }

        Jump();
    }

    void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (playerController.collisions.below || doubleJump || isSinking)
            {
                if (doubleJump)
                {
                    if (velocity.y > 0)
                    {
                        velocity.y = 15;
                    }
                }
                else
                {
                    velocity.y = jumpVel;
                }

                doubleJump = !doubleJump;
                isGrounded = false;
                animator.SetBool("Grounded", isGrounded);
                animator.SetFloat("VelY", velocity.y);
                CreateDustParticle();
            }
        }
    }


    void CheckIfPlayerBeingKnockedBack()
    {
        if (knockBackCount <= 0)
        {
            knockbackStarted = false;
            canMove = true;
        }
        else
        {
            knockbackStarted = true;
            canMove = false;
        }
    }

    public void SetPlayerCanMover(bool t_canMove)
    {
        canMove = t_canMove;
    }

    void FlipPlayerSprite(Vector3 velocity)
    {
        float flipThreshold = 0.1f;

        if (inCave)
        {
            playerEyesLight2DLeft.gameObject.SetActive(true);
        }
        if (velocity.x > flipThreshold && isLeft)
        {
            Flip();
        }
        else if (velocity.x < -flipThreshold && !isLeft)
        {
            Flip();
        }

    }

    void Flip()
    {
        isLeft = !isLeft;

        Vector3 currentPlayerRotation = transform.eulerAngles;
        currentPlayerRotation.y += 180.0f;
        transform.eulerAngles = currentPlayerRotation;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Collision")
        {
            if(playerEyesLight2DLeft != null )
            {
                inCave = true;
            }
            Light2D light2D = GetComponent<Light2D>();
            if(light2D != null)
            {
                light2D.intensity = 0.0f;
            }
        }
        if(collision.gameObject.tag == "InventoryPickUpItem")
        {
            ItemForInventoy itemForInventory = collision.GetComponent<ItemForInventoy>();
            if (itemForInventory != null)
            {
                if(inventoryCraftingMenu != null)
                {
                    if (inventoryCraftingMenu.currentInventorySlots < inventoryCraftingMenu.maxInventorySlots)
                    {  
                        inventoryCraftingMenu.AddItem(itemForInventory.GetItem());
                        itemForInventory.DestroySelf();
                    }
                }
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Collision")
        {
            if (playerEyesLight2DLeft != null)
            {
                playerEyesLight2DLeft.gameObject.SetActive(false);
                // playerEyesLight2DRight.gameObject.SetActive(false);
                inCave = false;
            }
            Light2D light2D = GetComponent<Light2D>();
            if (light2D != null)
            {
                light2D.intensity = 1.0f;
            }
        }
    }
}
