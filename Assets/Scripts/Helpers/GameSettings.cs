using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameSettings : MonoBehaviour
{
    public enum Difficulty
    {
        Easy, 
        Normal, 
        Hard,
        Difficult,
        Extreme
    }
    public Difficulty difficulty = Difficulty.Normal;

    // Start is called before the first frame update
    void Start()
    {
        
    }
}
