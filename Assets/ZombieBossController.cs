using System.Collections;
using System.Collections.Generic;
using Laois;
using Unity.VisualScripting;
using UnityEngine;
using static GlobalHelpers;

public class ZombieBossController : EnemyController
{
    public LayerMask PlayerlayerMask;

    public Vector3 offset = new Vector3(0, 0, 0);

    HealthComponent healthComponent;
    EnemySimpleAnimationController enemySimpleAnimationController;

    Transform player;

    EnemyAttackComponent enemyAttackComponent;
    AttackKnockback attackKnockback;

    Rigidbody2D rb;

    [Header("horizontal Rays variables")]
    public int horRayCount = 4;
    GlobalHelpers.RaycastOrigins raycastOrigins;

    [Header("Vertical Rays variables")]
    public int vertRayCount = 4;

    [Header("Line Of Sight")]
    int losRayCount = 50;
    float fov = 90;
    Vector3 origin = Vector3.zero;
    float angle = 0.0f;
    float angleIncrease = 0.0f;
    float viewDistance = 10.0f;

    GlobalHelpers.CollisionInfo collisions;

    float horRaySpacing;
    float vertRaySpacing;

    const float skinWidth = .015f;

    // Update is called once per frame
    private void Start()
    {
        angleIncrease = fov / losRayCount;
        isGrounded = false;

        jumpHeight = 4;
        timeToJumpApex = .4f;
        speed = 0.2f;
        chaseRange = 10.0f;

        player = GameObject.FindGameObjectWithTag("Player").transform;
        if (player != null)
        {
            Physics2D.IgnoreCollision(player.GetComponent<BoxCollider2D>(), GetComponent<BoxCollider2D>());
        }

        rb = GetComponent<Rigidbody2D>();
        enemyAttackComponent = GetComponent<EnemyAttackComponent>();
        healthComponent = GetComponent<HealthComponent>();
        attackKnockback = GetComponent<AttackKnockback>();
        enemySimpleAnimationController = GetComponent<EnemySimpleAnimationController>();

        CalculateRaySpacing();
    }

    private void Update()
    {
        //enemyAttackKnockback.CheckIfEnemyBeingKnockedBack();
        CheckZombieDead();

        //if (_camera != null)
        //{
        //    healthComponent.KillDeadPlayer(_camera);
        //}
    }

    public override bool IsHittingWall()
    {
        float directionX = enemySimpleAnimationController.GetIsLeft() ? -1 : 1;
        float rayLength = 0.1f;

        for (int i = 0; i < horRayCount; i++)
        {
            Vector2 rayOrigin = (directionX == -1) ? raycastOrigins.bottomLeft : raycastOrigins.bottomRight;
            rayOrigin += Vector2.up * (horRaySpacing * i);
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.right * directionX, rayLength, obstacleMask);

            Debug.DrawRay(rayOrigin, Vector2.right * directionX * rayLength, Color.red);

            if (hit)
            {
                return true;
            }
        }
        return false;
    }

    public bool CanSeePlayer()
    {
        //Collider2D[] rangeCheck = Physics2D.OverlapCircleAll(transform.position, 6.0f, PlayerlayerMask);
        //if(rangeCheck.Length > 0)
        //{
        //    Transform target = rangeCheck[0].transform;
        //    Vector2 directionToTarget = target.position - transform.position;

        //    if(Vector2.Angle(transform.right))
        //}
        return false;
    }

    public bool IsOnGround()
    {
        float directionY = Vector3.down.y;
        float rayLength = 0.3f;

        for (int i = 0; i < vertRayCount; i++)
        {
            Vector2 rayOrigin = raycastOrigins.bottomLeft;
            rayOrigin += Vector2.right * (vertRaySpacing * i);
            RaycastHit2D hit = Physics2D.Raycast(rayOrigin, Vector2.up * directionY, rayLength, obstacleMask);

            Debug.DrawRay(rayOrigin, Vector2.up * directionY * rayLength, Color.red);

            if (hit)
            {
                if (hit.collider.GetType() != typeof(CapsuleCollider2D))
                {
                    return true;
                }
            }
        }
        return false;
    }

    void CheckZombieDead()
    {
        if (healthComponent)
        {
            if (!healthComponent.GetIsAlive())
            {
                Animator animator = GetComponent<Animator>();
                if (animator)
                {
                    animator.SetBool("IsAlive", false);
                }
            }
        }
    }

    //public void LookAtPlayer()
    //{
    //    if (player != null)
    //    {
    //        Vector3 flipped = transform.localScale;
    //        flipped.z *= -1.0f;

    //        if (transform.position.x > player.position.x && isFlipped)
    //        {
    //            transform.localScale = flipped;
    //            transform.Rotate(0.0f, 180.0f, 0.0f);
    //            isFlipped = false;
    //            facingLeft = true;
    //        }
    //        else if (transform.position.x < player.position.x && !isFlipped)
    //        {
    //            transform.localScale = flipped;
    //            transform.Rotate(0.0f, 180.0f, 0.0f);
    //            isFlipped = true;
    //            facingLeft = false;
    //        }  
    //    }
    //}

    public void UpdateRaycastOrigins()
    {
        Bounds bounds = GetComponent<BoxCollider2D>().bounds;
        bounds.Expand(skinWidth * -2);

        raycastOrigins.bottomLeft = new Vector2(bounds.min.x, bounds.min.y);
        raycastOrigins.bottomRight = new Vector2(bounds.max.x, bounds.min.y);
        raycastOrigins.topLeft = new Vector2(bounds.min.x, bounds.max.y);
        raycastOrigins.topRight = new Vector2(bounds.max.x, bounds.max.y);
    }

    void CalculateRaySpacing()
    {
        Bounds bounds = GetComponent<BoxCollider2D>().bounds;
        bounds.Expand(skinWidth * -2);

        horRayCount = Mathf.Clamp(horRayCount, 2, int.MaxValue);

        horRaySpacing = bounds.size.y / (horRayCount - 1);
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "Obstacles")
        {
            Debug.Log("Zombie Collision");
            isGrounded = true;
        }
    }
}
