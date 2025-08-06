using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System;

public class LeverController : MonoBehaviour
{
    public TextMeshProUGUI _textMeshPro;
    public bool isLeverActive = false;
    public bool inTrigger = false;

    public void SetLeverActive()
    {
        isLeverActive = true;
    }

    public void SetLeverActiveAnimator(bool isActive)
    {
        Animator animator = GetComponent<Animator>();
        if (animator != null)
        {
            animator.SetBool("IsActive", isActive);
        }
    }

    public void Update()
    {
        if (inTrigger)
        {
            if (Input.GetKeyDown(KeyCode.E))
            {
                SetLeverActiveAnimator(true);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            if (!isLeverActive)
            {
                _textMeshPro.gameObject.SetActive(true);
                _textMeshPro.SetText(GlobalHelpers._prompString);

                inTrigger = true;
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            _textMeshPro.gameObject.SetActive(false);
            _textMeshPro.SetText(GlobalHelpers._debugString);
            inTrigger = false; 
        }
    }

}
