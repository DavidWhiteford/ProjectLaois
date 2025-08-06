using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gamemode : MonoBehaviour
{
    [SerializeField] ElementalEffects elementalEffects;


    public ElementalEffects GetElementalEffects()
    {
        return elementalEffects;
    }
}
