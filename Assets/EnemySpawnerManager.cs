using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Laois
{
    public class EnemySpawnerManager : MonoBehaviour
    {
        [SerializeField] GameObject entityGameObjectToSpawn;

        Camera cam;
        LayerMask obstacleMask = 9;

        float distToSpawnOutsideCam = 2.5f;
        float radiusToCheck = 0.5f;
        float spawnIntervals = 2.0f;
        float spawnTimer = 0.0f;

        int maxEnemiesOnScreen = 8;
        int maxAttempts = 10;

        // Start is called before the first frame update
        void Start()
        {
            cam = GameReferences.Instance.CameraClass;
        }

        // Update is called once per frame
        void Update()
        {
            int currentEnemyCount = GetEnemiesSpawned();

            if (currentEnemyCount < maxEnemiesOnScreen)
            {
                spawnTimer += Time.deltaTime;
                if (spawnTimer >= spawnIntervals)
                {
                    spawnTimer = 0f;
                    SpawnEntityOutsideCamera();
                }
            }
        }

        int GetEnemiesSpawned()
        {
            return GameReferences.Instance.GetEnemiesCount(); 
        }

        void SpawnEntityOutsideCamera()
        {
            Vector2 entitySpawnPos = GetPosOutSideCamera();

            int attempts = 0;
           
            while(Physics2D.OverlapCircle(entitySpawnPos, radiusToCheck, obstacleMask) && attempts < maxAttempts)
            {
                Collider2D hit = Physics2D.OverlapCircle(entitySpawnPos, radiusToCheck, obstacleMask);
                if (hit != null)
                {
                    Vector2 moveDirAway = (entitySpawnPos - (Vector2)hit.transform.position).normalized;
                    entitySpawnPos += moveDirAway * radiusToCheck * 1.5f;
                }
                else
                {
                    entitySpawnPos = GetPosOutSideCamera();
                }
                attempts++;
            }

            entitySpawnPos = SnapToGround(entitySpawnPos);

            GameObject EntitySpawned = Instantiate(entityGameObjectToSpawn, entitySpawnPos, entityGameObjectToSpawn.transform.rotation, 
                GameReferences.Instance.EnemyParentGameObject.transform);
            GameReferences.Instance.RegisterEnemies();
        }

        Vector2 SnapToGround(Vector2 entitySpawnPos)
        {
            Collider2D hit = Physics2D.OverlapCircle(entitySpawnPos, radiusToCheck, obstacleMask);
            if (hit != null)
            {
                Collider2D enemyCollider = entityGameObjectToSpawn.GetComponent<Collider2D>();
                if(enemyCollider != null)
                {
                    float enemyHalfHeight = enemyCollider.bounds.extents.y;

                    entitySpawnPos.y =hit.bounds.max.y + enemyHalfHeight;
                }
            }

            return entitySpawnPos;
        }

        Vector3 GetPosOutSideCamera()
        {
            float camHeight = 2 * cam.orthographicSize;
            float camWidth = camHeight * cam.aspect;

            Vector3 camCentre = cam.transform.position;

            int side = Random.Range(0, 2);
            Vector2 pos = camCentre;

            switch(side)
            {
                case 0:
                    pos += Vector2.left * (camWidth / 2 + distToSpawnOutsideCam);
                    break;
                case 1:
                    pos += Vector2.right * (camWidth / 2 + distToSpawnOutsideCam);   
                    break;
            }

            pos += Vector2.up * Random.Range(camHeight / 2 ,+ camHeight / 2);

            return pos;
        }

        private void OnDrawGizmosSelected()
        {
            // Debug: show overlap check radius
            Gizmos.color = Color.red;
            if (cam != null)
            {
                Vector2 pos = GetPosOutSideCamera();
                Gizmos.DrawWireSphere(pos, radiusToCheck);
            }
        }
    }
}
