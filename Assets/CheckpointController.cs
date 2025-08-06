using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckpointController : MonoBehaviour
{
    bool isActive;

    // Start is called before the first frame update
    void Start()
    {
        gameObject.transform.GetChild(0).gameObject.SetActive(false);
        isActive = false;
    }

    // Update is called once per frame
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            if (!isActive)
            {
                isActive = true;
                PlayerCheckpointController playerCheckpointController = collision.gameObject.GetComponent<PlayerCheckpointController>();
                gameObject.transform.GetChild(0).gameObject.SetActive(true);
                Animator animator = gameObject.GetComponent<Animator>();
                if(animator != null)
                {
                    animator.SetTrigger("Active");
                }
                if(playerCheckpointController != null)
                {
                    playerCheckpointController.SetCurrentCheckpointTransform(this.transform.position);
                }
            }
        }
    }
}
