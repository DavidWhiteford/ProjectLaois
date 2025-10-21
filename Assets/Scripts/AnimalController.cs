using System.Collections;
using System.Collections.Generic;
using Laois;
using UnityEngine;

public class AnimalController : MonoBehaviour
{
    public float speed;

    public TimeToLive timeToLive;

    Transform player;
    List<Transform> enemyLists = new List<Transform>();
    public float runRange = 15.0f;
    SpriteRenderer spriteRenderer;

    public LayerMask layerMask;

    float targetVelocityX = 4.0f;
    float currentTargetVelX;

    float accGroundedTime = .1f;

    public Vector3 velocity;

    float velXSmoothing;

    public bool isGrounded =false;

    public bool canFly;
    public bool runFromPlayer;

    /// <summary>
    /// DEBUGGING
    /// </summary>
    public float timeToLiveNum = 0.0f;
    public bool isAtZero = false;

    // Start is called before the first frame update
    void Start()
    {
        timeToLive = new TimeToLive(5.0f, 5.0f, false);

        player = GameReferences.GameReferencesInstance.Player.transform;
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public bool IsHittingWall()
    {
        float extraLength = 0.1f;
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            RaycastHit2D hitLeft = Physics2D.Raycast(boxCollider.bounds.center, Vector2.right, boxCollider.bounds.extents.x + extraLength, layerMask);
            RaycastHit2D hitRight = Physics2D.Raycast(boxCollider.bounds.center, Vector2.left, boxCollider.bounds.extents.x + extraLength, layerMask);

            if (hitLeft || hitRight)
            {
                return true;
            }

            Debug.DrawRay(boxCollider.bounds.center, Vector2.right * (boxCollider.bounds.extents.x + extraLength), Color.red);
            Debug.DrawRay(boxCollider.bounds.center, Vector2.left * (boxCollider.bounds.extents.x + extraLength), Color.red);
        }
        return false;
    }

    // Update is called once per frame
    void Update()
    {
        if (isGrounded)
        {
            velocity.y = 0;
        }
        if (runFromPlayer)
        { 
            if(Vector2.Distance(player.position, transform.position) < runRange)
            {
                if(!canFly)
                {
                    Animator animator = GetComponent<Animator>();
                    if (animator != null)
                    {
                        animator.SetBool("Moving", true);
                        if (timeToLive != null)
                        {
                            timeToLive.isPaused = false;
                        }
                    }
                    MoveAnimalOnGround();
                    if (IsHittingWall())
                    {
                        velocity = Vector3.zero;
                        animator.SetBool("Moving", false);
                    }
                }
            }
            else
            {
                if (timeToLive != null)
                {
                    timeToLive.isPaused = true;
                }
                velocity = new Vector3(0.0f, 0, 0);
                Animator animator = GetComponent<Animator>();
                if (animator != null)
                {
                    animator.SetBool("Moving", false);
                }
            }
        }
        LookAtPlayer();
        isAtZero = timeToLive.isTimerAtZero;
        if (!timeToLive.isTimerAtZero)
        {
            timeToLiveNum = timeToLive.currentTime;
            timeToLive.CountDownTimer();
        }
    }

    public void LookAtPlayer()
    {
        if (player != null)
        {
            if (spriteRenderer != null)
            {
                if (transform.position.x > player.position.x)
                {
                    currentTargetVelX = targetVelocityX;
                    spriteRenderer.flipX = false;
                }
                else if (transform.position.x < player.position.x)
                {
                    currentTargetVelX = -targetVelocityX;
                    spriteRenderer.flipX = true;
                }
            }  
        }
    }


    void MoveAnimalOnGround()
    {
        velocity.x = Mathf.SmoothDamp(velocity.x, currentTargetVelX, ref velXSmoothing, accGroundedTime);
        transform.Translate(velocity * Time.deltaTime); 
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.transform.tag == "Obstacles")
        {
            Debug.Log("Animal Collision");
            isGrounded = true;
        }
    }
}
