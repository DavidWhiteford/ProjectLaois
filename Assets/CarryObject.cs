using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarryObject : MonoBehaviour
{
    bool ObjectHeld;
    GameObject objectHoldingObject;
    // Start is called before the first frame update
    void Start()
    {
        ObjectHeld = false;
    }

    public void SetHoldingObject(GameObject t_objectHoldingObject)
    {
        objectHoldingObject = t_objectHoldingObject;
    }

    public GameObject GetHoldingObject()
    {
        return objectHoldingObject;
    }

    public void SetObjectHeld(bool t_objectHeld)
    {
        ObjectHeld = t_objectHeld;
    }

    public bool GetIsObjectHeld()
    {
        return ObjectHeld;
    }
}
