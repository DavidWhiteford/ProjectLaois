using System.Collections;
using System.Collections.Generic;
using Laois;
using UnityEngine;

public class SkeletonController : EnemyController
{
    public LayerMask layerMask;

    public float runRange = 4.0f;
    public float attackRange = 100.0f;

    float currentTargetVelX;

    public bool canJump = false;


    float velXSmoothing;
    float accGroundedTime = .1f;

    HealthComponent healthComponent;

    public Transform player;

    SpriteRenderer spriteRenderer;

    Vector2 newPos = Vector2.zero;

    public EnemyAttackComponent enemyAttackComponent;
   
    Animator animator;
    // Update is called once per frame
    private void Start()
    {
        animator = GetComponent<Animator>();
        healthComponent = GetComponent<HealthComponent>();

        healthComponent.OnDeathEventHandler += HealthComponent_OnDeathEventHandler;

        targetVelocityX = 6.0f;
        originalTargetVelocity = targetVelocityX;

        isGrounded = false;
        moveEnemy = false;
        isBeingKnockedBack = false;

        jumpHeight = 4;
        timeToJumpApex = .4f;
        speed = 0.2f;
        chaseRange = 10.0f;

        player = GameObject.FindGameObjectWithTag("Player").transform;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (player != null)
        {
            Physics2D.IgnoreCollision(player.GetComponent<BoxCollider2D>(), GetComponent<BoxCollider2D>());
        }

        enemyAttackComponent = GetComponent<EnemyAttackComponent>();
    }

    private void OnDestroy()
    {
        healthComponent.OnDeathEventHandler -= HealthComponent_OnDeathEventHandler;
    }

    private void OnDisable()
    {
        healthComponent.OnDeathEventHandler -= HealthComponent_OnDeathEventHandler;
    }

    private void HealthComponent_OnDeathEventHandler(object sender, System.EventArgs e)
    {
        velocity = new Vector3(0, 0, 0);
        animator.SetBool("IsAlive", false);
        GetComponent<Rigidbody2D>().constraints = RigidbodyConstraints2D.FreezePosition;
    }

    public bool IsHittingWallLeft()
    {
        float extraLength = 0.1f;
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            RaycastHit2D hitLeft = Physics2D.Raycast(boxCollider.bounds.center, Vector2.right, boxCollider.bounds.extents.x + extraLength, layerMask);
            if (hitLeft)
            {
                return true;
            }

            Debug.DrawRay(boxCollider.bounds.center, Vector2.left * (boxCollider.bounds.extents.x + extraLength), Color.red);
        }
        return false;
    }

    public bool IsHittingWallRight()
    {
        float extraLength = 0.1f;
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            RaycastHit2D hitRight = Physics2D.Raycast(boxCollider.bounds.center, Vector2.left, boxCollider.bounds.extents.x + extraLength, layerMask);
            if(hitRight)
            {
                return true;
            }

            Debug.DrawRay(boxCollider.bounds.center, Vector2.right * (boxCollider.bounds.extents.x + extraLength), Color.red);
        }
        return false;
    }

    private void Update()
    {
        if (animator != null)
        {
            if (player != null)
            {
                if (Vector2.Distance(player.position, transform.position) < runRange)
                {
                    moveEnemy = true;
                    animator.SetBool("AvoidPlayer", true);
                }
                else
                {
                    moveEnemy = false;
                    animator.SetBool("AvoidPlayer", false);
                }

                //if (Vector2.Distance(player.position, transform.position) < attackRange
                //    && !isBeingKnockedBack
                //    && enemyAttackComponent.GetCanAttack(GlobalHelpers.AttackTypes.Arrow))
                //{
                //    animator.SetBool("AttackPlayer", true);
                //    moveEnemy = false;
                //    velocity.x = 0;
                //}
            }
         
        }
        if (isGrounded)
        {
            velocity.y = 0;
        }
        if(IsHittingWallLeft())
        {
            bool isHittingWallLeft = true;
            ChangeTargetVelocity(isHittingWallLeft);
            moveEnemy = true;
            MoveEnemy();
            animator.SetBool("AvoidPlayer", false);
            animator.SetBool("AttackPlayer", false);
        }
        else if(IsHittingWallRight())
        {
            bool isHittingWallLeft = false;
            ChangeTargetVelocity(isHittingWallLeft);
            moveEnemy = true;
            MoveEnemy();
            animator.SetBool("AvoidPlayer", false);
            animator.SetBool("AttackPlayer", false);
        }

        MoveEnemy();
        JumpEnemy();
    }

    void JumpEnemy()
    {
        if(canJump)
        {
            
        }

    }

    void ChangeTargetVelocity(bool t_isHittingWallLeft)
    {
        if (t_isHittingWallLeft)
        {
            currentTargetVelX = targetVelocityX;
        }
        else
        {
            currentTargetVelX = -targetVelocityX;
        }
    }


    public void MoveEnemy()
    {
        if (moveEnemy)
        {
            velocity.x = Mathf.SmoothDamp(velocity.x, currentTargetVelX, ref velXSmoothing, accGroundedTime);
            transform.Translate(-velocity * Time.deltaTime);
        }
    }

    public void SetAttackAnimationOff()
    {
        if (player != null)
        {
            Animator animator = gameObject.GetComponent<Animator>();
            animator.SetBool("AttackPlayer", false);
        }
    }

    //public void LookAtPlayer()
    //{
    //    EnemyAttackComponent attackComponent = GetComponent<EnemyAttackComponent>();
    //    if (attackComponent != null)
    //    {
    //        if (player != null)
    //        {
    //            if (spriteRenderer != null)
    //            {
    //                if (transform.position.x > player.position.x)
    //                {
    //                    currentTargetVelX = -targetVelocityX;
    //                    spriteRenderer.flipX = false;
    //                    facingLeft = true;
    //                }
    //                else if(transform.position.x < player.position.x)
    //                {
    //                    currentTargetVelX = targetVelocityX;
    //                    spriteRenderer.flipX = true;
    //                    facingLeft = false;
    //                }
    //            }
    //        }
    //    }
    //}

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "Obstacles")
        {
            Debug.Log("Collision");
            isGrounded = true;
        }
    }
}
