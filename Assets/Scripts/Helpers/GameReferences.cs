using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Laois
{
    public class GameReferences : MonoBehaviour
    {
        public static GameReferences Instance { get; private set; }

        [SerializeField] private GameObject player;
        [SerializeField] private GameObject camera;
        [SerializeField] private GameObject enemyParentGameObject;

        public GameObject Player => player; 
        public GameObject Camera => camera;
        public GameObject EnemyParentGameObject => enemyParentGameObject;

        int enemiesCount = 0;

        public Player PlayerClass => player.GetComponent<Player>();
        public Camera CameraClass => camera.GetComponent<Camera>();

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject); 
                return;
            }

            Instance = this;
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
