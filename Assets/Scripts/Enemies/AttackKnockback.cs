using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AttackKnockback : MonoBehaviour
{
    Animator animator;

    Rigidbody2D rb;

    public bool isBeingKnockedBacked = false;

    public MonoBehaviour MoveScript;

    string KnockbackAnimationTriggerString = "IsBeingKnockedBack";
    // Start is called before the first frame update

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    public void Knockback(float ForceOnX, float ForceOnY, float duration = 0.3f)
    {
        if(rb != null)
        {
            isBeingKnockedBacked = true;

            rb.velocity = Vector3.zero;

            rb.AddForce(new Vector2(ForceOnX, ForceOnY), ForceMode2D.Impulse);

            if(animator != null && !string.IsNullOrEmpty(KnockbackAnimationTriggerString))
            {
                animator.SetBool(KnockbackAnimationTriggerString, true);
                animator.SetBool("CanMove", false);
            }

            StartCoroutine(ResetKnockback(duration));
        }
    }

    private IEnumerator ResetKnockback(float dration)
    {
        yield return new WaitForSeconds(dration);

        isBeingKnockedBacked = false;


        HealthComponent healthComponent = GetComponent<HealthComponent>();
        if(healthComponent)
        {
            healthComponent._canTakeDamage = true;
        }

        if (animator != null && !string.IsNullOrEmpty(KnockbackAnimationTriggerString))
        {
            animator.SetBool(KnockbackAnimationTriggerString, false);
            animator.SetBool("CanMove", true);
        }   
    }
}
