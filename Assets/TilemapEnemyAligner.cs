using static Laois.GameReferences;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Laois
{
    public class TilemapEnemyAligner : MonoBehaviour
    {
        Tilemap tilemap;

        [SerializeField] EnemySpawnerManager enemySpawnerManager;

        private void OnEnable()
        {
            enemySpawnerManager.OnSpawnedEventHandler += EnemySpawnerManager_OnSpawnedEventHandler;
            Debug.Log("");
        }

        private void OnDisable()
        {
            enemySpawnerManager.OnSpawnedEventHandler -= EnemySpawnerManager_OnSpawnedEventHandler;
        }
        // Start is called before the first frame update
        void Start()
        {
            tilemap = GetComponent<Tilemap>();
        }

        private void EnemySpawnerManager_OnSpawnedEventHandler(object sender, GlobalHelpers.EnemyEventArgs e)
        {
            AlignEnemyToTopTile(e.spawnedEnemy);
        }

        void AlignEnemyToTopTile(GameObject enemyGameObject)
        {
            if(tilemap == null || enemyGameObject == null)
            {
                return;
            }

            Vector3Int cell = tilemap.WorldToCell(enemyGameObject.transform.position);

            while (tilemap.HasTile(cell + Vector3Int.up))
            {
                cell += Vector3Int.up;
            }

            Vector3 worldPos = tilemap.CellToWorld(cell);

            float tileHeight = tilemap.layoutGrid.cellSize.y;
            float enemyHeight = enemyGameObject.GetComponent<Renderer>().bounds.size.y;

            // Position enemy on top of tile
            worldPos.y += tileHeight / 2f + enemyHeight / 2f;
            worldPos.x = enemyGameObject.transform.position.x;
            worldPos.z = enemyGameObject.transform.position.z;

            enemyGameObject.transform.position = worldPos;
        }
    }
    
}
