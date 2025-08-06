using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlatformPlayerMovement : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("In collider");
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("In collider");
            collision.gameObject.transform.SetParent(transform.parent.transform);
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag != "Throwable")
        {
            collision.gameObject.transform.SetParent(null);
        }
    }
}
