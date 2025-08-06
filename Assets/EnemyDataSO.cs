using UnityEngine;

[CreateAssetMenu(fileName = "newEnemyData", menuName ="Data/Item Data/Basic Enemy Data",order =0)]
public class EnemyDataSO : ScriptableObject
{
    [field: SerializeField] public GlobalHelpers.EnemyType enemyType { get;  private set; }
    [field: SerializeField] public float _attackSpeed { get; private set; }
    [field: SerializeField] public float _minDamageVal { get; private set; }
    [field: SerializeField] public float _maxDamageVal { get; private set; }
    [field: SerializeField] public float _attackRange { get; private set; }
    [field: SerializeField] public float _meleeAttackRange { get; private set; }
    [field: SerializeField] public float _countDownLength { get; private set; }
    [field: SerializeField] public int _attackPriority { get; private set; }
    [field: SerializeField] public float _attackKnockback { get; private set; }
    [field: SerializeField] public int _projectileCount { get; private set; }
    [field: SerializeField] public int _movementSpeed { get; private set; }
    [field: SerializeField] public int _jumpSpeed { get; private set; }
    [field: SerializeField] public float _maxAttackDamage { get; private set; }
    [field: SerializeField] public float _minAttackDamage { get; private set; }
    [field: SerializeField] public bool _isProjectileAttack { get; private set; }
    [field: SerializeField] public bool _canDefend { get; private set; }
    [field: SerializeField] public bool _canAttack { get; private set; }
    [field: SerializeField] public bool _canDamage { get; private set; }
    [field: SerializeField] public bool _isAttacking { get; private set; }
    [field: SerializeField] public bool _isOverHeating { get; private set; }
    [field: SerializeField] public bool _isExplosive { get; private set; }
    [field: SerializeField] public int _projectileSpeed { get; private set; }
    [field: SerializeField] public float _range { get; private set; }
    [field: SerializeField] public float _fireRate { get; private set; }
    [field: SerializeField] public float _overHeatCurrentValue { get; private set; }
    [field: SerializeField] public float _overHeatMaxValue { get; private set; }
    [field: SerializeField] public float _countDownTime { get; private set; }
    [field: SerializeField] public int _shootSpeed { get; private set; }

}

