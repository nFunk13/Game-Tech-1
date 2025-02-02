using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager singleton; //Declares an instance of GameManager, allowing GameManager to always exist
    public GameObject[] EnemyArray; // creates an array of enemy prefabs
    public List<GameObject> activeEnemyList; // create a list (built later from the above array) to store enemies
    GameObject[] totalHealthArray;
    int totalHealth = 0;
    int currentTotalHealthArrayIndex = 0;

    private void Awake()
    {
        singleton = this; //initialize the singleton with this object
    }

    // Start is called before the first frame update
    void Start()
    {
        EnemyArray = GameObject.FindGameObjectsWithTag("Enemy"); // loads EnemyArray with any objects tagged as "Enemy"
        InitEnemies(); ;
        totalHealth = Health.maxPlayerHealth = Health.currentPlayerHealth = InitHealth();
        Debug.Log(totalHealth);
    }

    void InitEnemies()
    {
        activeEnemyList = new List<GameObject>(); // The activeEnemyList needs to exist so that objects within the list can be removed
        for (int i = 0; i < EnemyArray.Length; i++)
        {
            activeEnemyList.Add(EnemyArray[i]);
        }
    }

    public void UnlistEnemy(GameObject enemy)
    {
        for (int i = 0; i < activeEnemyList.Count; i++)
        {
            if (activeEnemyList[i] == enemy)
            {
                activeEnemyList.RemoveAt(i); //remove the clicked enemy from the List
                break;
            }
        }

        if (activeEnemyList.Count == 0)
        {
            StartCoroutine(ResetAllEnemies());
        }
    }

    IEnumerator ResetAllEnemies()
    {
        yield return new WaitForSeconds(2);
        for (int i = 0; i < EnemyArray.Length; i++)
        {
            EnemyArray[i].GetComponent<Enemy>().Respawn();
            activeEnemyList.Add(EnemyArray[i]);
        }
    }

    public int InitHealth() //initialize health variables, array and return accumulator value
    {
        int accumulator = 0;
        totalHealthArray = GameObject.FindGameObjectsWithTag("Heart"); // load up totalHealthArray with any objects tagged "Heart"
        
        //iterate over all hearts and sum maxHealth
        for(int i = 0; i < totalHealthArray.Length; i++)
        {
            accumulator += totalHealthArray[i].GetComponent<Heart>().maxHealth; //accumulate the maxHealth value
            Debug.Log(totalHealthArray[i].GetComponent<Heart>().name);
        }
        return accumulator;
    }

    public void UpdateHealth(int damage = 0)
    {
        // Unity's Hierarchy will return the order of objects as set in the Hierarchy
        // so iterating over an array will result in the same sequence as shown top-to-bottom in the hierarchy.
        // reordering objects in the Hierarchy will also reorder them in the array totalHealthArray[].

        if (Health.currentPlayerHealth > 0)
        {
            if (currentTotalHealthArrayIndex < totalHealthArray.Length)
            {
                if (totalHealthArray[currentTotalHealthArrayIndex].GetComponent<Heart>().currentHealth > 0)
                {
                    totalHealthArray[currentTotalHealthArrayIndex].GetComponent<Heart>().Damage(damage);
                }
            }
            else if (currentTotalHealthArrayIndex < totalHealthArray.Length)
            {
                currentTotalHealthArrayIndex++;
                UpdateHealth();
            }
        }

        totalHealth -= damage;
        Health.currentPlayerHealth = totalHealth;
    }

}