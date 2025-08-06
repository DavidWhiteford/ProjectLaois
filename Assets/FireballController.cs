using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GlobalHelpers;

public class FireballController : MonoBehaviour
{
    [SerializeField] bool isLeverNeededToActivate = false;

    public GlobalHelpers.AttackData attackData = null;
    public GlobalHelpers.ElementalEffects elementalEffect;

    [SerializeField] ElementalEffects elementalEffects;

    [SerializeField] ParticleSystem particleSystem;
    [SerializeField] LeverController leverController;

    GameObject childGameobject;

    CountDown leverActiveCountDown = null;

    // Start is called before the first frame update
    void Start()
    {
        leverActiveCountDown = new CountDown(10.0f);
        childGameobject = gameObject.transform.GetChild(0).gameObject;
        if(childGameobject != null)
        {
            childGameobject.SetActive(false);
        }
        leverController = GameObject.FindGameObjectWithTag("BossLever").GetComponent<LeverController>();
        elementalEffect = GlobalHelpers.ElementalEffects.Fire;
        attackData = new GlobalHelpers.AttackData(50, 8, 0, 1, false, false, true, true, false,false, 15, 15,0,0,0, GlobalHelpers.AttackTypes.FirebalLTrap,0,0);
    }

    private void Update()
    {
        if (isLeverNeededToActivate)
        {
            if (leverController && leverController.isLeverActive && attackData._canAttack)
            {
                childGameobject.SetActive(true);
                if (particleSystem != null)
                {
                    particleSystem.Play();
                }
                attackData._canAttack = false;
                GetComponent<CapsuleCollider2D>().enabled = true;
            }
            if (leverController)
            {
                if (attackData != null)
                {
                    if (!attackData._canAttack)
                    {
                        if (leverActiveCountDown.DoAttackCooldown(true))
                        {
                            attackData.SetCanAttack(true);
                            leverController.isLeverActive = false;
                            leverController.SetLeverActiveAnimator(false);
                            childGameobject.SetActive(false);
                        }
                    }
                }
            }
        }
        else
        {
            if (childGameobject != null)
            {
                childGameobject.SetActive(true);
            }
            if (particleSystem != null)
            {
                particleSystem.Play();
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        //if (leverController && leverController.isLeverActive)
        //{
            if (collision.gameObject.tag == "Player")
            {
                Player player = collision.gameObject.GetComponent<Player>();
                if (player != null)
                {
                    player.knockBackCount = player.knockBackTime;
                    player.SetPlayerCanMover(false);
                    player.SetKnockBackVector(0, attackData._attackKnockback);
                    if (collision.gameObject.transform.position.x <= transform.position.x)
                    {
                        player.knockBackFromRight = true;
                    }
                    if (collision.gameObject.transform.position.x >= transform.position.x)
                    {
                        player.knockBackFromRight = false;
                    }
                }
            }

            if (collision.gameObject.tag == "Boss")
            {
                if (elementalEffects != null)
                {
                    if (elementalEffect != GlobalHelpers.ElementalEffects.None)
                    {
                        elementalEffects.ActiveEffectOnObject(collision.gameObject, true, elementalEffect);
                        if (particleSystem != null)
                        {
                            particleSystem.Stop();
                        }
                        GetComponent<CapsuleCollider2D>().enabled = false;
                    }
                }
            }
            else
            {
                if (elementalEffects != null)
                {
                    if (elementalEffect != GlobalHelpers.ElementalEffects.None)
                    {
                        elementalEffects.ActiveEffectOnObject(collision.gameObject, true, elementalEffect);
                        if (particleSystem != null)
                        {
                            particleSystem.Stop();
                        }
                        GetComponent<CapsuleCollider2D>().enabled = false;
                    }
                }
            }
        }
    //}
}
