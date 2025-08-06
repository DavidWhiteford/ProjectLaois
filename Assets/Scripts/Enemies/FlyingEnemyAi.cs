using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
using UnityEditor.Rendering;

public class FlyingEnemyAi : MonoBehaviour
{
    AIPath aiPath;
    Transform playerTransform;

    [SerializeField] float distanceAbovePlayer;

    Transform abovePlayerTransform;

    [SerializeField] float Speed;
    EnemyAttackComponent enemyAttackComponent;
    AIDestinationSetter destinationSetter;

    float seekRange = 25.0f;

    Vector3 startPosition;
    bool isGrounded = false;

    bool canMove = true;

    // Start is called before the first frame update
    void Start()
    {
        GameObject aboveGameObject = new GameObject("AbovePlayer");
        abovePlayerTransform = aboveGameObject.transform;

        distanceAbovePlayer = 5.0f;

        playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        enemyAttackComponent = GetComponent<EnemyAttackComponent>();
        destinationSetter = GetComponent<AIDestinationSetter>();

        startPosition = transform.position;

        aiPath = GetComponent<AIPath>();
        if (aiPath != null)
        {
            aiPath.canMove = false;
        }

        //Physics2D.IgnoreCollision(player.GetComponent<BoxCollider2D>(), GetComponent<BoxCollider2D>());
    }

    public void SetCanMove(bool canMove)
    {
        this.canMove = canMove;
    }

    public bool GetIsGrounded()
    {
        return isGrounded;
    }

    public AIPath GetAIPath()
    {
        return aiPath;
    }

    public Vector3 GetStartPos()
    {
        return startPosition;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        if (canMove)
        {
            if (aiPath != null)
            {
                if (Vector2.Distance(playerTransform.position, transform.position) < seekRange)
                {
                    aiPath.canMove = true;
                    aiPath.maxSpeed = Speed;
                    //animator.ResetTrigger("Attack");
                    if (!enemyAttackComponent.GetCanDoAttack())
                    {
                        if (destinationSetter)
                        {
                            if (abovePlayerTransform != null)
                            {
                                // Set the position of the aboveTransform to be above the player
                                abovePlayerTransform.position =
                                        new Vector3(transform.position.x, transform.position.y + distanceAbovePlayer, transform.position.z);
                            }

                            destinationSetter.target = abovePlayerTransform;
                        }
                    }
                    else
                    {
                        if (destinationSetter)
                        {
                            if (playerTransform != null)
                            {
                                destinationSetter.target = playerTransform;
                            }
                        }
                    }
                }
            }
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(collision.transform.tag == "Obstacles")
        {
            isGrounded = true;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.transform.tag == "Obstacles")
        {
            isGrounded = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.transform.tag == "Obstacles")
        {
            isGrounded = true;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.transform.tag  == "Obstacles")
        {
            isGrounded = false;
        }
    }

}
