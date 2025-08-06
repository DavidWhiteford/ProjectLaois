using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newBodyData", menuName = "Data/Armour Data/Basic Body Data", order = 0)]
public class BodyDataSO : ScriptableObject
{
    [field: SerializeField] public AnimationClip[] BodyPartAnimations { get; private set; }
    [field: SerializeField] public string BodyPartName { get; private set; }
    [field: SerializeField] public int BodyPartID { get; private set; }
    [field: SerializeField] public ElementalEffects ElementalEffects { get; private set; }
    [field: SerializeField] public GlobalHelpers.ItemLevel CurrentLevel { get; private set; }
    [field: SerializeField] public GlobalHelpers.ItemType ItemType { get; private set; }
    [field: SerializeField] public GlobalHelpers.StateTypesResistance ItemResistance { get; private set; }
    [field: SerializeField] public GlobalHelpers.ElementalEffects ElementalEffect { get; private set; }
    [field: SerializeField] public GlobalHelpers.ArrowUses ArrowUses { get; private set; }
    [field: SerializeField] public int ItemAmount { get; private set; }
}

