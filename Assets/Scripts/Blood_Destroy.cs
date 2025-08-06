using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Blood_Destroy : MonoBehaviour
{   
    void Update()
    {
        Destroy(gameObject, 3.0f);
    }
}
