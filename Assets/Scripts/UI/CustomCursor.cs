using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CustomCursor : MonoBehaviour
{
    public Item _item;
    Vector3 _offset = new Vector3(50,-50,0);
    // Start is called before the first frame update
    void Awake()
    {
        transform.position = Input.mousePosition + _offset;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = Input.mousePosition + _offset;
    }
    
}
