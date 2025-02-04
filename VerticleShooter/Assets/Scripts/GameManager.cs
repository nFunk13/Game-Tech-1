using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager singleton; //Declares an instance of GameManager, allowing GameManager to always exist
    public GameObject[] EnemyArray; // creates an array of enemy prefabs
    public List<GameObject> activeEnemyList; // create a list (built later from the above array) to store enemies

    public float Health, MaxHealth;

    [SerializeField] private HealthBarUI healthBar;

    [SerializeField] private GameObject playerCharacter;

    private void Awake()
    {
        singleton = this; //initialize the singleton with this object
    }

    // Start is called before the first frame update
    void Start()
    {
        EnemyArray = GameObject.FindGameObjectsWithTag("Enemy"); // loads EnemyArray with any objects tagged as "Enemy"
        InitEnemies();
        healthBar.SetMaxHealth(MaxHealth);
    }

    void Update()
    {
        if (Input.GetKeyDown("g"))
        {
            SetHealth(-1f);
        }
        if (Input.GetKeyDown("h"))
        {
            SetHealth(1f);
        }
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

    public void SetHealth(float healthChange)
    {
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);
        healthBar.SetHealth(Health);
    }

    void onCollisionEnter2D(Collision2D collision)
    {
        if (collision.playerCharacter.tag == "Ship")
        {
            SetHealth(-1f);
        }
    }
}