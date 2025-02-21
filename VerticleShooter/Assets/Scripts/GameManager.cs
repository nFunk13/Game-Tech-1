using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

/* Technologies, Unity. Unity - Scripting API: Random.Range. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Random.Range.html. Accessed 7 Feb. 2025.
 * I used the Unity Documentation to help create a random number
 * 
 * Tips & Tricks - Adding Game Object Text When Destroyed. Directed by Red Devils Esports, 2023. YouTube, https://www.youtube.com/watch?v=5JfUhEC-MxE. Accessed 11 Feb. 2025
 * I used this video to learn how to make text appear on screen something is destroyed and delete it after a short period of time
 * 
 * Technologies, Unity. Unity - Scripting API: Random.Range. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Random.Range.html. Accessed 7 Feb. 2025.
 * I used the Unity Manual to learn how to create a random number
 */

public class GameManager : MonoBehaviour
{
    public static GameManager singleton; //Declares an instance of GameManager, allowing GameManager to always exist
    public GameObject[] EnemyArray; // creates an array of enemy prefabs
    public List<GameObject> activeEnemyList; // create a list (built later from the above array) to store enemies
    [SerializeField] GameObject enemyPrefab; // creates an object for the enemy prefab

    public static int enemyDamage = 1; // The start damage for the enemies
    float xRange = 2.2f; // the range the enemies can spawn on the x axis
    float yMinEnemy = 7f; // The minimum y value the enemies can spawn
    float yRange = 2f; // how much the y value can change

    [SerializeField] GameObject enemyHPIncreaseTextPrefab; // Creates a prefab for the enemy health increase
    [SerializeField] GameObject enemyDamageIncreaseTextPrefab; // Creates a prefab for the enemy damage increase
    [SerializeField] GameObject enemyNumberIncreaseTextPrefab; // Creates a prefab for the increase in the number of enemies

    public EnemyCollision enemyCollision; // allows for the EnemyCollision script to be accessed

    public static int playerDamage = 1; // The damage the player does to the enemy

    private void Awake()
    {
        singleton = this; //initialize the singleton with this object
    }

    // Start is called before the first frame update
    void Start()
    {
        EnemyArray = GameObject.FindGameObjectsWithTag("Enemy"); // loads EnemyArray with any objects tagged as "Enemy"
        enemyCollision.enemyHealth = 1; // sets the enemy health to 1
        InitEnemies(); // Calls InitEnemies function
        if (SceneManager.GetActiveScene().name == "Verticle_Shooter_Level_Scene")
        {
            playerDamage = 1; // Resets player damage
        }
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            Application.Quit(); // Quits the game when the escape key is pressed
        }
    }

    void InitEnemies()
    {
        //Initalizes the enemies
        activeEnemyList = new List<GameObject>(); // The activeEnemyList needs to exist so that objects within the list can be removed
        for (int i = 0; i < EnemyArray.Length; i++)
        {
            activeEnemyList.Add(EnemyArray[i]); // Each enemy is added to the activeEnemyList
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
            StartCoroutine(ResetAllEnemies()); // Respawns enemies when the active enemy is set to 0, or less than zero
        }
    }

    // Got help from Brody, a game design tutor, to respawn the enemies through instantiating
    public void RespawnEnemies(int arrayLocation)
    {
        float xPosition = Random.Range(0 - xRange, 0 + xRange); // Creates a random x value in range
        float yPosition = Random.Range(yMinEnemy - yRange, yMinEnemy + yRange); // Creates a random y value in range
        Vector2 newPosition = new Vector2(xPosition, yPosition); // places the enemy using the random x and y values
        GameObject enemy = Instantiate(enemyPrefab, newPosition, Quaternion.identity) as GameObject; // Instantiates the enemy using the prefab in the random location
        EnemyArray[arrayLocation] = enemy; // adds the enemy to the array
    }

    public IEnumerator ResetAllEnemies()
    {
        float xPos = 0.60f; // Location for the text on the x axis
        float yPos = 1f; // Location for the text on the y axis
        Vector2 position = new Vector2(xPos, yPos); // Passes the x and y positions into a Vector2
        int number = RandomNumber(); // Calls RandomNumber and stores it in number

        /*
         * Tips & Tricks - Adding Game Object Text When Destroyed. Directed by Red Devils Esports, 2023. YouTube, https://www.youtube.com/watch?v=5JfUhEC-MxE. Accessed 11 Feb. 2025
         * I used this video to learn how to make text appear on screen something is destroyed and delete it after a short period of time
         */
        if (number % 3 == 0)
        {
            Debug.Log("Enemy Health Increases by 1");
            Instantiate(enemyHPIncreaseTextPrefab, position, Quaternion.identity); // Creates Enemy Health Increase text
            // Caleb helped the below script to work. I forgot to assign it in Unity Editor
            enemyCollision.enemyHealth += 1; // Enemy Health increases by 1
        }
        else if (number % 3 == 1)
        {
            // Increasing the damage enemies do
            Debug.Log("Enemy Stats Changed");
            Instantiate(enemyDamageIncreaseTextPrefab, position, Quaternion.identity); // Creates Enemy Damage Increase text
            enemyDamage++; // Enemy Damage increases
        }   
        
        yield return new WaitForSeconds(2);
        for (int i = 0; i < EnemyArray.Length; i++)
        {
            RespawnEnemies(i); // Calls RespawnEnemies function
        }
        if (number % 3 == 2)
        {
            //Increasing the number of enemies in the scene
            Debug.Log("Enemy Increases by 1");
            Instantiate(enemyNumberIncreaseTextPrefab, position, Quaternion.identity); // Creates Enemy number Increase text
            RespawnEnemies(1); // Spawns another enemy
            activeEnemyList.Add(EnemyArray[1]); // Adds the enemy to the active enemy array
            EnemyArray = GameObject.FindGameObjectsWithTag("Enemy"); // all gameobjects with the tag "Enemy" is added to the enemy array
        }
        InitEnemies(); // Calls the InitEnemies function
    }

    //Here is where I used the Unity Documentation to create a random number
    int RandomNumber()
    {
        int randomNumber = Random.Range(1, 4); // Creates a random number between 1 and 3
        return randomNumber; // returns the random number
    }
}
