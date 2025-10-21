using TMPro;
using UnityEngine;
using static GlobalHelpers;

namespace Laois
{
    [CreateAssetMenu(fileName = "newWorldObjectData", menuName = "Data/World Object Data/Basic World Object Data", order = 0)]
    public class WorldObjectDataSO : ScriptableObject
    {
        [field: SerializeField] public WeaponType weaponType { get; private set; }
        [field: SerializeField] public ItemType itemType { get; private set; }
        [field: SerializeField] public bool CanBeHarvested { get; private set; }
        [field: SerializeField] public ItemLevel itemLevel { get; private set; }
    }
}
