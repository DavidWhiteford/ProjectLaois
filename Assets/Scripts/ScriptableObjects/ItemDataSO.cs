using TMPro;
using UnityEngine;
using static GlobalHelpers;

[CreateAssetMenu(fileName = "newItemData", menuName ="Data/Item Data/Basic Item Data",order =0)]
public class ItemDataSO : ScriptableObject
{
    [field: SerializeField] public GlobalHelpers.AttackTypes attackTypes { get; private set; }
    [field: SerializeField] public Item.SlotType slotType { get; set; }
    [field: SerializeField] public GlobalHelpers.AttackData attackData {  get; set; }
    [field: SerializeField] public GlobalHelpers.ItemLevel currentLevel { get; private set; }
    [field: SerializeField] public GlobalHelpers.StateTypesResistance stateTypesResistance { get; private set; }
    [field: SerializeField] public GlobalHelpers.ArmourStates armourStates { get; private set; }
    [field: SerializeField] public GlobalHelpers.WeaponStates weaponStates { get; private set; }
    [field: SerializeField] public GlobalHelpers.ItemType itemType { get; private set; }
    [field: SerializeField] public GlobalHelpers.AmmoType ammoType { get; private set; }
    [field: SerializeField] public GlobalHelpers.itemTextType itemTextType { get; private set; }
    [field: SerializeField] public GlobalHelpers.ResistancesStateValues resistancesStateValues { get; private set; }
    [field: SerializeField] public GlobalHelpers.ElementalEffects elementalEffect { get; private set; }
    [field: SerializeField] public ArrowUses arrowUses { get; private set; }
    [field: SerializeField] public WeaponType weaponType { get; private set; }
    [field: SerializeField] public WeaponCategories weaponCategories { get; private set; }
    [field: SerializeField] public int amount { get; private set; }
    [field: SerializeField] public int ammoAmount { get; private set; }
    [field: SerializeField] public int _shopCost { get; private set; }
    [field: SerializeField] public float _attackSpeed { get; private set; }
    [field: SerializeField] public float _minDamageVal { get; private set; }
    [field: SerializeField] public float _maxDamageVal { get; private set; }
    [field: SerializeField] public float _weaponAttackRange { get; private set; }
    [field: SerializeField] public float _weaponMeleeAttackRange { get; private set; }
    [field: SerializeField] public float _itemFoodVal { get; private set; }
    [field: SerializeField] public float _itemFireRateVal { get; private set; }
    [field: SerializeField] public float _countDownLength { get; private set; }
    [field: SerializeField] public int _attackPriority { get; private set; }
    [field: SerializeField] public float _attackKnockback { get; private set; }
    [field: SerializeField] public int _projectileCount { get; private set; }
    [field: SerializeField] public int _projectileSpeed { get; private set; }
    [field: SerializeField] public float _range { get; private set; }
    [field: SerializeField] public bool _isEdible { get; private set; }
    [field: SerializeField] public bool _canBeEaten { get; private set; }
    [field: SerializeField] public bool _readyToEat { get; private set; }
    [field: SerializeField] public bool _canbeCooked { get; private set; }
    [field: SerializeField] public bool _IsFrozen { get; private set; }
    [field: SerializeField] public bool _IsGoneOff { get; private set; }
    [field: SerializeField] public bool _canReload { get; private set; }
    [field: SerializeField] public bool canBeUsedInToolBar { get; private set; }
    [field: SerializeField] public bool _isProjectileAttack { get; private set; }   
    [field: SerializeField] public bool _canDefend { get; private set; }
    [field: SerializeField] public bool _canAttack { get; private set; }
    [field: SerializeField] public bool _canDamage { get; private set; }
    [field: SerializeField] public bool _isAttacking { get; private set; }
    [field: SerializeField] public bool _isOverHeating { get; private set; }
    [field: SerializeField] public bool _isExplosive { get; private set; }
    [field: SerializeField] public float itemDmageReduction { get; private set; }
    [field: SerializeField] public TextMeshProUGUI _textMeshProUGUI { get; private set; }
    [field: SerializeField] public GameObject GameObjectToInstantiate { get; private set; }
    [field: SerializeField] public int _shootSpeed { get; private set; }
}

