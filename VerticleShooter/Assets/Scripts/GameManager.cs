using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager singleton; //Declares an instance of GameManager, allowing GameManager to always exist
    public GameObject[] EnemyArray; // creates an array of enemy prefabs
    public List<GameObject> activeEnemyList; // create a list (built later from the above array) to store enemies

    public Enemy enemy;
    public int enemyDamage = 1;
    
    public string nextScene;

    private void Awake()
    {
        singleton = this; //initialize the singleton with this object
    }

    // Start is called before the first frame update
    void Start()
    {
        EnemyArray = GameObject.FindGameObjectsWithTag("Enemy"); // loads EnemyArray with any objects tagged as "Enemy"
        InitEnemies();
    }

    private void Update()
    {
        /*if (activeEnemyList.Count == 0)
        {
            SceneManager.LoadScene(nextScene);
        }*/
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

        if (activeEnemyList.Count == 1)
        {
            Debug.Log("Enemies Equals Zero");
            changeEnemyStats();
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

    void changeEnemyStats()
    {
        if (activeEnemyList.Count == 0)
        {
            Debug.Log("Enemy Stats Changed");
            enemyDamage++;
            Enemy.DamageDelt = enemyDamage;
        }
    }
}