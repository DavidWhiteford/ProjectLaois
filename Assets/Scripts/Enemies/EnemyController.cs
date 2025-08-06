using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyController : MonoBehaviour
{
    public LayerMask groundLayermask;

    public float jumpHeight = 4;
    public float timeToJumpApex = .4f;
    public float knockBackForce;
    public float knockBackCount;
    public float knockBackTime;
    public float speed = 0.2f;
    public float chaseRange = 10.0f;
    public float originalTargetVelocity;
    public float targetVelocityX;
    public float enragedTargetVelocity;

    public LayerMask obstacleMask;

    public bool knockBackFromRight;
    public bool isGrounded = false;
    public bool moveEnemy = false;
    public bool isFlipped = false;
    public bool facingLeft = true;
    public bool isBeingKnockedBack = false;

    public Vector3 velocity;

    public virtual void MoveTranslation(Vector3 velocity)
    {
        transform.Translate(velocity * Time.deltaTime);
    }

    public void SetTagetVelocity(float newTargetVel)
    {
        targetVelocityX = newTargetVel;
    }

    public void ResetTagetVelocity()
    {
        targetVelocityX = originalTargetVelocity;
    }

    public bool IsHittingWall()
    {
        float extraLength = 0.1f;
        BoxCollider2D boxCollider = GetComponent<BoxCollider2D>();
        if (boxCollider != null)
        {
            RaycastHit2D hitLeft = Physics2D.Raycast(boxCollider.bounds.center, Vector2.right, boxCollider.bounds.extents.x + extraLength, groundLayermask);
            RaycastHit2D hitRight = Physics2D.Raycast(boxCollider.bounds.center, Vector2.left, boxCollider.bounds.extents.x + extraLength, groundLayermask);

            if (hitLeft || hitRight)
            {
                return true;
            }

            Debug.DrawRay(boxCollider.bounds.center, Vector2.right * (boxCollider.bounds.extents.x + extraLength), Color.red);
            Debug.DrawRay(boxCollider.bounds.center, Vector2.left * (boxCollider.bounds.extents.x + extraLength), Color.red);
        }
        return false;
    }
}
