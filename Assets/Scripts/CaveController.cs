using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class CaveController : MonoBehaviour
{
    public Light2D playerLight2D;
    public bool isUnderground;
    // Start is called before the first frame update
    void Start()
    {
        isUnderground = false;
    }

}
