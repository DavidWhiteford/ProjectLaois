using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Laois
{
    public class GameReferences : MonoBehaviour
    {
        public static GameReferences GameReferencesInstance { get; private set; }

        [SerializeField] private GameObject player;
        [SerializeField] private GameObject camera;
        [SerializeField] private GameObject enemyParentGameObject;
        [SerializeField] private GameObject decorParentGameObject;

        [SerializeField] private SliderBar harvestSliderBar;

        [SerializeField] private Tilemap tilemapBase;
        [SerializeField] private Tilemap baseTilemap;
        [SerializeField] private Tilemap waterTilemap;
        [SerializeField] private Tilemap snowTilemap;
        [SerializeField] private Tilemap bkgTilemap;

        [SerializeField] LayerMask obstacleLayer;

        public List<GameObject> spawnedTrees = new List<GameObject>();

        public List<GameObject> desertDecorObjects = new List<GameObject>();

        public List<Tiles> surfaceTiles = new List<Tiles>();

        public GameObject Player => player; 
        public GameObject Camera => camera;
        public GameObject EnemyParentGameObject => enemyParentGameObject;
        public GameObject DecorParentGameObject => decorParentGameObject;

        public SliderBar HarvestSliderBar => harvestSliderBar;  

        int enemiesCount = 0;

        public Player PlayerClass => player.GetComponent<Player>();
        public Camera CameraClass => camera.GetComponent<Camera>();
        public Tilemap TilemapBase => tilemapBase;
        public Tilemap BaseTilemap => baseTilemap;
        public Tilemap WaterTilemap => waterTilemap;
        public Tilemap SnowTilemap => snowTilemap;
        public Tilemap BkgTilemap => bkgTilemap;

        public LayerMask ObstacleLayer => obstacleLayer;

        private void Awake()
        {
            if (GameReferencesInstance != null && GameReferencesInstance != this)
            {
                Destroy(gameObject); 
                return;
            }

            GameReferencesInstance = this;
            DontDestroyOnLoad(gameObject); 
        }

        public int GetEnemiesCount()
        {
            return enemiesCount;
        }

        public void RegisterEnemies()
        {
            enemiesCount = EnemyParentGameObject.transform.childCount;
        }

        public void UnRegisterEnemies()
        {
            enemiesCount = EnemyParentGameObject.transform.childCount;
        }
    }
}
