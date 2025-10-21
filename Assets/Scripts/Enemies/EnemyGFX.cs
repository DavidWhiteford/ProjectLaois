using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;
using Laois;

public class EnemyGFX : MonoBehaviour
{
    [SerializeField] float scale = 5.0f;
    Animator animator;

    public AIPath aiPath;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if(animator)
        {
            if(animator.GetBool("IsLunging"))
            {
                //look Up--Player is Above and to the left
                if (GameReferences.GameReferencesInstance.Player.transform.position.y >= transform.position.y &&
                    GameReferences.GameReferencesInstance.Player.transform.position.x <= transform.position.x)
                {
                     transform.eulerAngles = new Vector3(transform.eulerAngles.x, transform.eulerAngles.y, -90);
                }
                //look Up--Player is Above and to the right
                if (GameReferences.GameReferencesInstance.Player.transform.position.y >= transform.position.y && 
                    GameReferences.GameReferencesInstance.Player.transform.position.x >= transform.position.x)
                {
                    transform.eulerAngles = new Vector3(transform.eulerAngles.x, 180, -90);
                }
            }
            else
            {
                //transform.eulerAngles = new Vector3(0, 0, 0);

                //look Right--Player is right
                if (aiPath.desiredVelocity.x >= 0.01f || 
                    GameReferences.GameReferencesInstance.Player.transform.position.x >= transform.position.x)
                {
                    transform.localScale = new Vector3(-scale, scale, 1.0f);
                }
                //look Left--Player is left
                if (aiPath.desiredVelocity.x <= -0.01f || 
                    GameReferences.GameReferencesInstance.Player.transform.position.x <= transform.position.x)
                {
                    transform.localScale = new Vector3(scale, scale, 1.0f);
                }
                ////look Up--Player is Above
                //if (playerTrans.position.y >= transform.position.y)
                //{
                //}
                ////look Down--Player is Below
                //if (playerTrans.position.y <= transform.position.y)
                //{   
                //}
            }
        }
    }
}
