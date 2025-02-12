using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

/* Technologies, Unity. Unity - Scripting API: Random.Range. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Random.Range.html. Accessed 7 Feb. 2025.
 * I used the Unity Documentation to help create a random number
 */

public class GameManager : MonoBehaviour
{
    public static GameManager singleton; //Declares an instance of GameManager, allowing GameManager to always exist
    public GameObject[] EnemyArray; // creates an array of enemy prefabs
    public List<GameObject> activeEnemyList; // create a list (built later from the above array) to store enemies
    [SerializeField] GameObject enemyPrefab;

    public static int enemyDamage = 1; // The start damage for the enemies
    float xRange = 2.2f; // the range the enemies can spawn on the x axis
    float yMinEnemy = 7f; // The minimum y value the enemies can spawn
    float yRange = 2f; // how much the y value can change

    public EnemyCollision enemyCollision;

    public static int playerDamage = 1; // The damage the player does to the enemy

    public string nextScene;

    private void Awake()
    {
        singleton = this; //initialize the singleton with this object
    }

    // Start is called before the first frame update
    void Start()
    {
        EnemyArray = GameObject.FindGameObjectsWithTag("Enemy"); // loads EnemyArray with any objects tagged as "Enemy"
        enemyCollision.enemyHealth = 1;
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
            StartCoroutine(ResetAllEnemies());
        }
    }

    // Got help fro Jordan, a game design tutor, to respawn the enemies through instantiating
    public void RespawnEnemies(int arrayLocation)
    {
        float leftX = gameObject.transform.position.x - 1;
        Vector2 newPositiono = new Vector2(leftX, transform.position.y);

        float xPosition = Random.Range(0 - xRange, 0 + xRange); // Creates a random x value in range
        float yPosition = Random.Range(yMinEnemy - yRange, yMinEnemy + yRange); // Creates a random y value in range
        Vector2 newPosition = new Vector2(xPosition, yPosition); // places the enemy using the random x and y values
        GameObject enemy = Instantiate(enemyPrefab, newPosition, Quaternion.identity) as GameObject; // Instantiates the enemy using the prefab in the random location
        EnemyArray[arrayLocation] = enemy; // adds the enemy to the array
    }

    public IEnumerator ResetAllEnemies()
    {
        int number = RandomNumber();
        Debug.Log(number);
        
        if (number % 3 == 0)
        {
            Debug.Log("Enemy Health Increases by 1");
            // Caleb helped the below script to work. I forgot to assign it in Unity Editor
            enemyCollision.enemyHealth += 1;
        }
        else if (number % 3 == 1)
        {
            // Increasing the damage enemies do
            Debug.Log("Enemy Stats Changed");
            enemyDamage++;
        }   
        
        yield return new WaitForSeconds(2);
        for (int i = 0; i < EnemyArray.Length; i++)
        {
            RespawnEnemies(i);
        }
        if (number % 3 == 2)
        {
            //Increasing the number of enemies in the scene
            Debug.Log("Enemy Increases by 1");
            RespawnEnemies(1);
            activeEnemyList.Add(EnemyArray[1]);
            EnemyArray = GameObject.FindGameObjectsWithTag("Enemy");
        }

        InitEnemies();
    }

    /* Technologies, Unity. Unity - Scripting API: Random.Range. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Random.Range.html. Accessed 7 Feb. 2025.
     * Here is where I used the Unity Documentation to create a random number
     */
    int RandomNumber()
    {
        int randomNumber = Random.Range(1, 4); // Creates a random number between 1 and 3
        return randomNumber; // returns the random number
    }

}
