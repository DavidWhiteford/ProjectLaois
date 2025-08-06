using System.Collections;
using System.Collections.Generic;
using Laois;
using UnityEngine;
using static GlobalHelpers;

public class EnemySimpleController : EnemyController
{
    public float currentTargetVelX;

    float _healthDamage = 5.0f;

    public Vector3 offset = new Vector3(0, 0, 0);

    float velXSmoothing;
    float accGroundedTime = .1f;

    float jumpVel;

    public HealthComponent healthComponent;
    Rigidbody2D rb;

    public float attackRange = 5.0f;

    SpriteRenderer spriteRenderer;

    public EnemyAttackComponent enemyAttackComponent;
    public AttackKnockback attackKnockback;

    public Camera _camera;

    public bool isMoveable = true;

    public float _timeCooldown = 5.0f;
    public float _currentTime = 5.0f;
    public float _cooldownRate = 0.04f;

    float jumpForce = 3.0f;
   
    public GlobalHelpers.EnemyType enemyType = GlobalHelpers.EnemyType.none;

    // Update is called once per frame
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        targetVelocityX = 4.0f;
        originalTargetVelocity = targetVelocityX;
        isGrounded = false;
        moveEnemy = false;
        isFlipped = false;
        facingLeft = true;
        jumpVel = 5.0f;
        jumpHeight = 4;
        timeToJumpApex = .4f;
        speed = 0.2f;
        chaseRange = 10.0f;
        healthComponent = GetComponent<HealthComponent>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        Physics2D.IgnoreCollision(GameReferences.Instance.Player.GetComponent<BoxCollider2D>(), GetComponent<BoxCollider2D>());
 
        enemyAttackComponent = GetComponent<EnemyAttackComponent>();
    }

    private void Update()
    {
        if(enemyType == EnemyType.none)
        {
            Debug.LogError("Simple Enemy: " + this.gameObject.name + " has a type of none");
        }
        
        if(enemyType == EnemyType.slim || enemyType == EnemyType.beetle || enemyType == EnemyType.iceGolem)
        {
            if (isMoveable)
            {
                Animator animator = GetComponent<Animator>();
                if (animator != null)
                {
                    if (GameReferences.Instance.PlayerClass != null)
                    {
                        ShouldChasePlayer(animator);
                    }
                }

                if (IsHittingWall())
                {
                    velocity = Vector3.zero;
                }
                if (isGrounded)
                {
                    velocity.y = 0;
                }
            }

            CheckIfGrounded();

        }
        else if(enemyType == EnemyType.spiker)
        {
            bool canDefend = false;

            EnemyAttackComponent attackComponent = gameObject.GetComponent<EnemyAttackComponent>();
            if (attackComponent != null)
            {
                if (!attackComponent.GetIsDefence())
                {
                    if (DoCooldown(true))
                    {
                        canDefend = true;
                    }
                }

                Rigidbody2D rigidbody2D = GetComponent<Rigidbody2D>();
                if (rigidbody2D != null)
                {
                    if (Vector2.Distance(GameReferences.Instance.Player.transform.position,
                        rigidbody2D.position) < attackRange)
                    {
                        SetDefenceMode(true);
                    }
                }

                if (!attackComponent.GetIsDefence())
                {
                    SetDefenceMode(false);
                }
            }

        }
        CheckIsDead();

        if (_camera != null)
        {
            healthComponent.KillDeadPlayer(_camera);
        }
    }

    void CheckIfGrounded()
    {
        float distance = 1.0f;

        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, distance, obstacleMask);

        Debug.DrawRay(transform.position, Vector2.down * distance, Color.red);

        if (hit)
        {
            isGrounded = true;
            Animator animator = GetComponent<Animator>();
            if (animator != null)
            {
                animator.SetBool("IsGrounded", isGrounded);
            }

        }
        else
        {
            isGrounded = false; 
            Animator animator = GetComponent<Animator>();
            if (animator != null)
            {
                animator.SetBool("IsGrounded", isGrounded);
            }
        }
    }

    void ShouldChasePlayer(Animator animator)
    {
        if (GameReferences.Instance.PlayerClass != null)
        {
            if(Vector2.Distance(GameReferences.Instance.Player.transform.position, transform.position)
                < chaseRange)
            {
                moveEnemy = true;
                animator.SetBool("ChasePlayer", true);
            }
            else
            {
                moveEnemy = false;
                animator.SetBool("ChasePlayer", false);
            }
        }
    }

    void CheckIsDead()
    {
        if (healthComponent)
        {
            if (!healthComponent.GetIsAlive())
            {
                Animator animator = GetComponent<Animator>();
                if (animator != null)
                {
                    velocity = new Vector3(0, 0, 0);
                    animator.SetBool("IsAlive", false);
                    GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePosition;
                }
            }
        }
    }

    public void LookAtPlayer()
    {
        EnemyAttackComponent attackComponent = GetComponent<EnemyAttackComponent>();
        if (attackComponent != null)
        {
            if (GameReferences.Instance.PlayerClass != null)
            {
                if (spriteRenderer != null)
                {
                    if (transform.position.x > GameReferences.Instance.Player.transform.position.x)
                    {
                        currentTargetVelX = -targetVelocityX;
                        spriteRenderer.flipX = false;
                        facingLeft = true;
                        offset = new Vector3(10, 0, 0);
                    }
                    else if (transform.position.x < GameReferences.Instance.Player.transform.position.x)
                    {
                        currentTargetVelX = targetVelocityX;
                        spriteRenderer.flipX = true;
                        facingLeft = false;
                        offset = new Vector3(-10, 0, 0);
                    }
                }
            }
        }
    }

    public void SetDefenceMode(bool t_isInDefenceMode)
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetBool("Defence", t_isInDefenceMode);
            EnemyAttackComponent attackComponent = gameObject.GetComponent<EnemyAttackComponent>();
            if(attackComponent != null)
            {
                attackComponent.SetIsDefence(t_isInDefenceMode);
            }
        }

        HealthComponent healthComponent = gameObject.GetComponent<HealthComponent>();
        if (healthComponent != null)
        {
            if (t_isInDefenceMode)
            {
                healthComponent._canTakeDamage = false;
            }
            else
            {
                healthComponent._canTakeDamage = true;
            }
        }
    }

    public void SetAsDead()
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            healthComponent.isInDeathAnim = true;
            animator.SetBool("IsDead", true);
        }
    }

    public bool DoCooldown(bool t_isCoolDownActive)
    {
        bool isCoolDownComplete = false;
        if (t_isCoolDownActive)
        {
            if (_currentTime >= 0)
            {
                _currentTime -= _cooldownRate;
                isCoolDownComplete = false;
            }
            else if (_currentTime <= 0)
            {
                isCoolDownComplete = true;
                _currentTime = _timeCooldown;
            }
        }
        return isCoolDownComplete;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "Obstacles")
        {
            isGrounded = true;
        }
        if(collision.transform.tag == "Animal")
        {
            Physics2D.IgnoreCollision(collision.gameObject.GetComponent<BoxCollider2D>(), GetComponent<BoxCollider2D>());
        }
    }
}
