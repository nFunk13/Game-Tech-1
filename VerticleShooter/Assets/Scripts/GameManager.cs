using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager singleton; //Declares an instance of GameManager, allowing GameManager to always exist
    public GameObject[] EnemyArray; // creates an array of enemy prefabs
    public List<GameObject> activeEnemyList; // create a list (built later from the above array) to store enemies
    [SerializeField] GameObject enemyPrefab;
    public Enemy enemy;
    public int enemyDamage = 1;
    float xRange = 2.2f;
    float yMinEnemy = 7f;
    float yRange = 2f;
    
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

        if (activeEnemyList.Count <= 0)
        {
            Debug.Log("Enemies Equals Zero");
            changeEnemyStats();
            StartCoroutine(ResetAllEnemies());
        }
    }

    public void RespawnEnemies(int arrayLocation)
    {
        float xPosition = Random.Range(0 - xRange, 0 + xRange);
        float yPosition = Random.Range(yMinEnemy - yRange, yMinEnemy + yRange);
        Vector2 newPosition = new Vector2(xPosition, yPosition);
        GameObject enemy = Instantiate(enemyPrefab, newPosition, Quaternion.identity) as GameObject;
        EnemyArray[arrayLocation] = enemy;
    }

    public IEnumerator ResetAllEnemies()
    {
        yield return new WaitForSeconds(2);
        for (int i = 0; i < EnemyArray.Length; i++)
        {
            RespawnEnemies(i);
        }
        if (activeEnemyList.Count == 0)
        {
            RespawnEnemies(1);
            activeEnemyList.Add(EnemyArray[1]);
            EnemyArray = GameObject.FindGameObjectsWithTag("Enemy");
        }
        InitEnemies();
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