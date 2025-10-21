using System.Collections;
using System.Collections.Generic;
using Laois;
using UnityEngine;

public class BladeController : MonoBehaviour
{
    float _healthDamage = 50.0f;

    public Vector3[] localWaypoints;
    Vector3[] globalWaypoints;

    public float speed, waitTime, rotationSpeed;
    public bool cyclic;
    [Range(0, 2)]
    public float easeAmount;

    int fromWaypointIndex;
    float percentBetweenWaypoints;
    float nextMoveTime;

    // Start is called before the first frame update
    void Start()
    {
        globalWaypoints = new Vector3[localWaypoints.Length];
        for (int i = 0; i < localWaypoints.Length; i++)
        {
            globalWaypoints[i] = localWaypoints[i] + transform.position;
        }
    }

    private void Update()
    {
        Vector3 velocity = CalculateBladeMovement();
        transform.Translate(velocity);
    }

    float Ease(float x)
    {
        float a = easeAmount + 1;
        return Mathf.Pow(x, a) / (Mathf.Pow(x, a) + Mathf.Pow(1 - x, a));
    }

    void OnDrawGizmos()
    {
        if (localWaypoints != null)
        {
            Gizmos.color = Color.red;
            float size = .3f;

            for (int i = 0; i < localWaypoints.Length; i++)
            {
                Vector3 globalWaypointPos = (Application.isPlaying) ? globalWaypoints[i] : localWaypoints[i] + transform.position;
                Gizmos.DrawLine(globalWaypointPos - Vector3.up * size, globalWaypointPos + Vector3.up * size);
                Gizmos.DrawLine(globalWaypointPos - Vector3.left * size, globalWaypointPos + Vector3.left * size);
            }
        }
    }

    Vector3 CalculateBladeMovement()
    {
        if (Time.time < nextMoveTime)
        {
            return Vector3.zero;
        }

        if(globalWaypoints.Length == 0)
        {
            return Vector3.zero;
        }

        fromWaypointIndex %= globalWaypoints.Length;
        int toWaypointIndex = (fromWaypointIndex + 1) % globalWaypoints.Length;
        float distanceBetweenWaypoints = Vector3.Distance(globalWaypoints[fromWaypointIndex], globalWaypoints[toWaypointIndex]);
        percentBetweenWaypoints += Time.deltaTime * speed / distanceBetweenWaypoints;
        percentBetweenWaypoints = Mathf.Clamp01(percentBetweenWaypoints);
        float easedPercentBetweenWaypoints = Ease(percentBetweenWaypoints);

        Vector3 newPos = Vector3.Lerp(globalWaypoints[fromWaypointIndex], globalWaypoints[toWaypointIndex], easedPercentBetweenWaypoints);

        if (percentBetweenWaypoints >= 1)
        {
            percentBetweenWaypoints = 0;
            fromWaypointIndex++;

            if (!cyclic)
            {
                if (fromWaypointIndex >= globalWaypoints.Length - 1)
                {
                    fromWaypointIndex = 0;
                    System.Array.Reverse(globalWaypoints);
                }
            }
            nextMoveTime = Time.time + waitTime;
        }

        return newPos - transform.position;
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            if (GameReferences.GameReferencesInstance.PlayerClass != null)
            {
                SpriteRenderer playerSprite = GameReferences.GameReferencesInstance.PlayerClass.GetComponent<SpriteRenderer>();
                GameReferences.GameReferencesInstance.PlayerClass.knockBackCount = GameReferences.GameReferencesInstance.PlayerClass.knockBackTime;
                if (collision.gameObject.transform.position.x <= transform.position.x)
                {
                    GameReferences.GameReferencesInstance.PlayerClass.knockBackFromRight = true;
                }
                if (collision.gameObject.transform.position.x >= transform.position.x)
                {
                    GameReferences.GameReferencesInstance.PlayerClass.knockBackFromRight = false;
                }

                GameReferences.GameReferencesInstance.PlayerClass.GetComponent<HealthComponent>().DoDamageToHealth(_healthDamage);
            }
        }
    }
}
