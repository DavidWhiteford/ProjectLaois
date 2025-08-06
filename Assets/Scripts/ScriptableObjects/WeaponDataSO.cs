using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName = "newWeaponData", menuName ="Data/Weapon Data/Basic Weapon Data",order =0)]
public class WeaponDataSO : ScriptableObject
{
    [field: SerializeField] public RuntimeAnimatorController animatorController { get; private set; }

    [field: SerializeField] public int NumberOfAttacks {get; private set;}

    [field: SerializeReference] public List<ComponentData> componentDatas { get; private set; }

    public T GetData<T>()
    {
        return componentDatas.OfType<T>().FirstOrDefault();
    }

    [ContextMenu(itemName: "Add Sprite Data")]
    private void AddSpriteData() => componentDatas.Add(new WeaponSpriteData());
}

