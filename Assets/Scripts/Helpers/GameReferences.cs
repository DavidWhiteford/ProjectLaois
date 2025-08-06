using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Laois
{
    public class GameReferences : MonoBehaviour
    {
        public static GameReferences Instance { get; private set; }

        [SerializeField] private GameObject player;
        public GameObject Player => player; 
        public Player PlayerClass => player.GetComponent<Player>();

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
    }
}
