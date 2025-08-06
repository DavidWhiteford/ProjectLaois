using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class Grabber : MonoBehaviour
{
    GameObject objectHeld;
    public Transform _objectHeldPos;

    public TextMeshProUGUI _textMeshPro;
    public bool inTrigger = false;

    // Start is called before the first frame update
    void Start()
    {
        objectHeld = null;
    }

    public GameObject GetHeldObject()
    {
        return objectHeld;
    }

    public void SetHeldObject(GameObject t_objectHeld)
    {
        objectHeld = t_objectHeld;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Throwable") 
        {
            objectHeld = collision.gameObject;
            
            _textMeshPro.gameObject.SetActive(true);
            _textMeshPro.SetText(GlobalHelpers._prompString);

            inTrigger = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //if (collision)
        //{
        //    if (objectHeld != null)
        //    {
        //        objectHeld.transform.parent = null;
        //        objectHeld = null;
        //    }
        //    inTrigger = false;
        //}
    }

    public void Update()
    {
        if (inTrigger)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                _textMeshPro.gameObject.SetActive(false);
                _textMeshPro.SetText(GlobalHelpers._debugString);

                Animator animator = GetComponent<Animator>();
                if (animator != null)
                {
                    animator.SetTrigger("PickUp");
                }
            }
        }
        if (objectHeld != null)
        {
            if (objectHeld.GetComponent<CarryObject>() != null)
            {
                CarryObject carryObject = objectHeld.GetComponent<CarryObject>();
                if (carryObject != null)
                {
                    if (carryObject.GetIsObjectHeld())
                    {
                        if (Input.GetMouseButtonDown(0))
                        {
                            Animator animator = GetComponent<Animator>();
                            if (animator != null)
                            {
                                animator.SetTrigger("Throw");
                            }
                        }
                    }
                }
            }
        }
    }
}
