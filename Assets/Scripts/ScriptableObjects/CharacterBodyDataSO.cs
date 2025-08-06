using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newCharacterBodyData", menuName = "Data/Armour Data/Basic Character Data", order = 0)]
public class CharacterBodyDataSO : ScriptableObject
{
    // ~~ 1. Holds details about the full character body

    public BodyPart[] characterBodyParts;
}

[System.Serializable]
public class BodyPart
{
    public string bodyPartName;
    public BodyDataSO bodyPart;
}

