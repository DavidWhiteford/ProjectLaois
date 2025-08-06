using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static GlobalHelpers;

public class ArrowTrap : MonoBehaviour
{
    public enum ShooterType
    {
        none,
        arrowTrap,
        fireBall
    }
    public ShooterType shooterType = ShooterType.none;

    GlobalHelpers.ElementalEffects elementalEffect = GlobalHelpers.ElementalEffects.None;

    SpriteRenderer spriteRenderer;

    GameObject _firedObject;

    BaseAttackData _currentAttackData;

    public Transform _currentAttackLeftPos;
    public Transform _currentAttackDir;

    public bool canAttack = true;

    public float LaunchingForce;

    // Start is called before the first frame update
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        _currentAttackData = null;
        SetAttackDataForEnemyType();
    }

    void SetAttackDataForEnemyType()
    {
        switch (shooterType)
        {
            case ShooterType.arrowTrap:
                _currentAttackData = AttackData.Instance.ArrowTrapBowAttactData;
                _firedObject = Assets.Instance.arrowBasic;
                spriteRenderer.sprite = Assets.Instance.arrowShooter;
                elementalEffect = GlobalHelpers.ElementalEffects.None;
                break;
            case ShooterType.fireBall:
                _currentAttackData = AttackData.Instance.FireBallTrapBowAttactData;
                _firedObject = Assets.Instance.fireBall;
                spriteRenderer.sprite = Assets.Instance.fireballShooter;
                elementalEffect = GlobalHelpers.ElementalEffects.Fire;
                break;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (!canAttack)
        {
            if (_currentAttackData.GetAttackCountDown().DoAttackCooldown(true))
            {
                canAttack = true;
            }
        }
        ShootArrowStraight();
    }

    public void ShootArrowStraight()
    {
        if (!canAttack)
        {
            return;
        }
        canAttack = false;

        Vector2 bowPos = _currentAttackLeftPos.position;
        Vector2 firePos = _currentAttackDir.position;
        Vector2 dir = firePos - bowPos;

        GameObject arrowSpawned = Instantiate(_firedObject, _currentAttackLeftPos.position, _currentAttackLeftPos.rotation);

        Projectile arrowScript = arrowSpawned.GetComponent<Projectile>();
        arrowScript.SetFiringObject(this.gameObject);
        arrowScript.SetArrowElementalEffect(elementalEffect);
        Physics2D.IgnoreCollision(arrowSpawned.GetComponent<Collider2D>(), GetComponent<Collider2D>());
        arrowSpawned.GetComponent<Rigidbody2D>().velocity = dir * LaunchingForce;
    }
}
