using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnteredBuilding : MonoBehaviour
{  
    public Collider2D[] _boxCollider2D;
    public Collider2D[] _buildingUsableObjectsColliders;
    public List <GameObject> _buildingUsableObjects = new List <GameObject>();
    public List<GameObject> _buildingDecor = new List<GameObject>();

    public enum BuildingType
    {
        Shop,
        Pub,
        Park,
        Restaurant,
        none
    };
    public BuildingType _buildingType;
    // Start is called before the first frame update
    void Start()
    {
        _boxCollider2D = Physics2D.OverlapBoxAll(gameObject.transform.position, 
            gameObject.GetComponent<BoxCollider2D>().bounds.size,0.0f, LayerMask.GetMask("BuildingHider"));

        _buildingUsableObjectsColliders = Physics2D.OverlapBoxAll(gameObject.transform.position,
            gameObject.GetComponent<BoxCollider2D>().bounds.size, 0.0f, LayerMask.GetMask("UsableObject"));

        SetAllUsableObjects();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "Player")
        {
            for (int i = 0; i < _boxCollider2D.Length; i++)
            {
                _boxCollider2D[i].gameObject.SetActive(false);
            }
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            for (int i = 0; i < _boxCollider2D.Length; i++)
            {
                _boxCollider2D[i].gameObject.SetActive(true);
            }
        }
    }
    void SetAllUsableObjects()
    {
        foreach (Collider2D collider2D in _buildingUsableObjectsColliders)
        {
            if (collider2D.gameObject.tag != "NPC" && collider2D.gameObject.tag != "Shop" && collider2D.gameObject.tag != "ShopPos")
            {
                _buildingUsableObjects.Add(collider2D.gameObject);
            }
        }
    }
    
    public List<GameObject> BuildingUsableObjects()
    {
        return _buildingUsableObjects;
    }
}
