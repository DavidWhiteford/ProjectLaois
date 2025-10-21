using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Tilemaps;
using static Laois.GameReferences;
using static UnityEditor.PlayerSettings;

namespace Laois
{
    public class EnemySpawnerManager : MonoBehaviour
    {
        [SerializeField] GameObject entityGameObjectToSpawn;

        public event EventHandler<GlobalHelpers.EnemyEventArgs> OnSpawnedEventHandler;

        Camera cam;

        float distToSpawnOutsideCam = 2.5f;
        float radiusToCheck = 0.5f;
        float spawnIntervals = 2.0f;
        float spawnTimer = 0.0f;

        int maxEnemiesOnScreen = 8;
        int maxAttempts = 10;

        // Start is called before the first frame update
        void Start()
        {
            cam = GameReferences.GameReferencesInstance.CameraClass;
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
            return GameReferences.GameReferencesInstance.GetEnemiesCount(); 
        }

        void SpawnEntityOutsideCamera()
        {
            Vector2 entitySpawnPos = GetPosOutSideCamera();

            int attempts = 0;
           
            while(Physics2D.OverlapCircle(entitySpawnPos, radiusToCheck, GameReferencesInstance.ObstacleLayer) && attempts < maxAttempts)
            {
                Collider2D hit = Physics2D.OverlapCircle(entitySpawnPos, radiusToCheck, GameReferencesInstance.ObstacleLayer);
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

            //entitySpawnPos = SnapToGround(entitySpawnPos);

            GameObject EntitySpawned = Instantiate(entityGameObjectToSpawn, entitySpawnPos, entityGameObjectToSpawn.transform.rotation, 
                GameReferences.GameReferencesInstance.EnemyParentGameObject.transform);
            GameReferences.GameReferencesInstance.RegisterEnemies();
            OnSpawnedEventHandler?.Invoke(this, new GlobalHelpers.EnemyEventArgs { spawnedEnemy = EntitySpawned });
        }

        Vector2 SnapToGround(Vector2 entitySpawnPos)
        {
            Collider2D hit = Physics2D.OverlapCircle(entitySpawnPos, radiusToCheck, GameReferencesInstance.ObstacleLayer);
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
            Collider2D playerCollider2D = GameReferencesInstance.Player.GetComponent<Collider2D>();
            if (playerCollider2D)
            {
                Bounds bounds = playerCollider2D.bounds;
                Vector2 bottomCentre = new Vector2(bounds.center.x, bounds.min.y);

                bottomCentre.y = bottomCentre.y += 0.1f;

                int side = UnityEngine.Random.Range(0, 2);

                float camHeight = 2 * cam.orthographicSize;
                float camWidth = camHeight * cam.aspect;

                Vector3 pos = bottomCentre;

                switch (side)
                {
                    case 0: // left
                        pos += Vector3.left * (camWidth / 2 + distToSpawnOutsideCam);
                        break;
                    case 1: // right
                        pos += Vector3.right * (camWidth / 2 + distToSpawnOutsideCam);
                        break;
                }


                Vector3Int tilePos = GameReferencesInstance.TilemapBase.WorldToCell(pos);
                Vector3 tileWorldPos = GameReferencesInstance.TilemapBase.GetCellCenterWorld(tilePos);

                // Offset by half the collider height
                float yOffset = 0f;
                Collider2D entityCollider2D = entityGameObjectToSpawn.GetComponent<Collider2D>();
                if (entityCollider2D != null)
                {
                    yOffset = entityCollider2D.bounds.extents.y;
                }

                tileWorldPos.y += yOffset;

                return tileWorldPos;
            }
            return Vector3.zero;
            //float camHeight = 2 * cam.orthographicSize;
            //float camWidth = camHeight * cam.aspect;

            //Vector3 camCentre = cam.transform.position;

            //int side = Random.Range(0, 2);
            //Vector3 pos = camCentre;

            //float leftBound = camCentre.x - camWidth / 2f;
            //float rightBound = camCentre.x + camWidth / 2f;
            //float topBound = camCentre.y + camHeight / 2f;
            //float bottomBound = camCentre.y - camHeight / 2f;


            //List<Vector3> outsideTiles = new List<Vector3>();

            //foreach (var tilePos in GameReferencesInstance.surfaceTiles)
            //{
            //    // tilePos is assumed to be world position of tile (if not, convert from cell to world)
            //    switch (side)
            //    {
            //        case 0: // Left
            //            if (tilePos.GetTileGridIndex().x < leftBound - distToSpawnOutsideCam)
            //                outsideTiles.Add(new Vector3(tilePos.GetTileGridIndex().x, tilePos.GetTileGridIndex().y));
            //            break;
            //        case 1: // Right
            //            if (tilePos.GetTileGridIndex().x > rightBound + distToSpawnOutsideCam)
            //                outsideTiles.Add(new Vector3(tilePos.GetTileGridIndex().x, tilePos.GetTileGridIndex().y));
            //            break;
            //        case 2: // Top
            //            if (tilePos.GetTileGridIndex().y > topBound + distToSpawnOutsideCam)
            //                outsideTiles.Add(new Vector3(tilePos.GetTileGridIndex().x, tilePos.GetTileGridIndex().y));
            //            break;
            //        case 3: // Bottom
            //            if (tilePos.GetTileGridIndex().y < bottomBound - distToSpawnOutsideCam)
            //                outsideTiles.Add(new Vector3(tilePos.GetTileGridIndex().x, tilePos.GetTileGridIndex().y));
            //            break;
            //    }
            //}

            //if (outsideTiles.Count == 0)
            //{
            //    // Fallback: pick a random surface tile if none are found outside camera
            //    outsideTiles.AddRange(GameReferencesInstance.surfaceTiles);
            //}

            //// Pick a random tile from the filtered list
            //Vector3 chosenTilePos = outsideTiles[Random.Range(0, outsideTiles.Count)];

            //// Get the collider height of the object to spawn
            //float yOffset = 0f;
            //Collider2D colider = entityGameObjectToSpawn.GetComponent<Collider2D>();
            //if (colider != null)
            //{
            //    yOffset = colider.bounds.size.y / 2f;
            //}

            //// Final spawn position (lifted above the surface tile)
            //Vector3 spawnPos = new Vector3(chosenTilePos.x, chosenTilePos.y + yOffset, chosenTilePos.z);

            //return spawnPos;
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
