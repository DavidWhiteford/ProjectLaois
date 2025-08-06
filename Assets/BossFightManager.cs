using System.Collections;
using System.Collections.Generic;
using Laois;
using UnityEngine;

public class BossFightManager : MonoBehaviour
{
    [SerializeField] LeverController progressionObject;
    [SerializeField] GlobalHelpers.PlayerLootLevel currentBossLootLevel;
    [SerializeField] GlobalHelpers.LevelTyep levelType = GlobalHelpers.LevelTyep.Normal;

    HealthComponent healthComponent;
    [SerializeField] GameObject Boss;

    bool bossFightActive = false;
    public HealthBar healthBar = null;

    [SerializeField] List<GameObject> gameObjectsActiveOnStagger;
    [SerializeField] List<GameObject> damageGameObjects;
    [SerializeField] List<Vector3> DamageGameOjectPositions;

    [SerializeField] GameObject damageGameObject;
    int damageGameObjectListAllowedSize;

    // Start is called before the first frame update
    void Start()
    {
        Boss = GameObject.FindGameObjectWithTag("Boss");

        if (Boss != null)
        {
            healthComponent = Boss.GetComponent<HealthComponent>();
            healthBar = healthComponent.healthBar;
            damageGameObjectListAllowedSize = DamageGameOjectPositions.Count;
            
            //foreach(Vector3 pos in DamageGameOjectPositions)
            //{
            //    GameObject gameObject = Instantiate(damageGameObject, pos, Quaternion.identity);
            //    damageGameObjects.Add(gameObject);
            //}
        }
        else
        {
            gameObject.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (levelType == GlobalHelpers.LevelTyep.Boss && bossFightActive)
        {
            if (healthComponent != null)
            {
                if(healthComponent.isStaggered)
                {
                    for(int i = 0; i< gameObjectsActiveOnStagger.Count; i++)
                    {
                        gameObjectsActiveOnStagger[i].SetActive(true);
                    }

                    if(damageGameObjects.Count < damageGameObjectListAllowedSize)
                    {
                        foreach (Vector3 pos in DamageGameOjectPositions)
                        {
                            GameObject newDamageObject = Instantiate(damageGameObject, pos, Quaternion.identity);
                            damageGameObjects.Add(newDamageObject);
                        }
                    }
                }
                else
                {
                    for (int i = 0; i < gameObjectsActiveOnStagger.Count; i++)
                    {
                        PlatformController platformController = gameObjectsActiveOnStagger[i].GetComponent<PlatformController>();
                        if(platformController != null)
                        {
                            platformController.ResetPlatformBreak();
                        }
                        gameObjectsActiveOnStagger[i].SetActive(false);
                    }
                    if (damageGameObjects.Count !=  0)
                    {
                        foreach (GameObject damageGameObject in damageGameObjects)
                        {
                            Destroy(damageGameObject);
                        }
                        damageGameObjects.Clear();
                    }
                }


                if (!healthComponent.GetIsAlive())
                {
                    if (progressionObject)
                    {
                        progressionObject.gameObject.SetActive(true);
                    }
                   
                    Animator animator = Boss.GetComponent<Animator>();
                    if(animator)
                    {
                        animator.SetBool("IsDead", true);
                    }
                       
                    if (currentBossLootLevel != GlobalHelpers.PlayerLootLevel.None)
                    {
                        Loot_Controller loot_Controller = Boss.GetComponent<Loot_Controller>();
                        if(loot_Controller)
                        {
                            foreach(Item item in loot_Controller.GetInventoryCraftingMenu().GetItems())
                            {
                                if (item != null)
                                {
                                    loot_Controller.GetInventoryCraftingMenu().RemoveItem(item);
                                    ItemForInventoy.DropItem(Boss.transform.position, item);
                                }
                            }
                        }

                        if (GameReferences.Instance.PlayerClass)
                        {
                            GlobalHelpers.PlayerLootLevel playerlootLevel = GameReferences.Instance.PlayerClass.GetPlayerLootLevel();
                            if (playerlootLevel != currentBossLootLevel)
                            {
                            GameReferences.Instance.PlayerClass.SetPlayerLootLevel(currentBossLootLevel);
                            }
                        }
                    }
                    
                }
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            healthBar.gameObject.SetActive(true);
            bossFightActive = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Player")
        {
            healthBar.gameObject.SetActive(false);
            healthComponent._healthVal = 100.0f;
            healthComponent._staggerValue = 0.0f;
            bossFightActive = false;
        }
    }

}
