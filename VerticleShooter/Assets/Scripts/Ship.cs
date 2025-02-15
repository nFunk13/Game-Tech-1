using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ship : MonoBehaviour
{
    public GameObject explosionPrefab; // Initalizing the explosion prefab

    public float health, maxHealth, healAmount; // Initalizing the player's health, max health, and how much their health will change

    [SerializeField] string nextScene; // Initalizing what the next scene will be

    public int enemyDamage; // Initalizing how much damage the enemies will do

    [SerializeField] private HealthBarUI healthBar; // Allowing variables in HealthBar script to be modified in this script

    [SerializeField] private GameManager gameManager; // Aloowing variables in GameManager script to be modified in this script

    [SerializeField] private MoveLaser moveLaser; // Allows access to the MoveLaser script

    private void OnCollisionEnter2D(Collision2D collision)
    {
        enemyDamage = GameManager.enemyDamage; // Setting the enemy damage
        Instantiate(explosionPrefab, transform.position, transform.rotation); // Creating the explosion using the prefab
        if (collision.gameObject.tag == "Enemy")
        {
            SetHealth(-enemyDamage); //Decreasing health when colliding with an enemy
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Heal_Capsule")
        {
            Debug.Log("Heal Capsule Collected");
            SetHealth(healAmount); //Increases health when heal capsule is collected
            healthBar.Health = health; // Changing the health bar
        }

        if (collision.gameObject.tag == "Max_Health_Capsule")
        {
            maxHealth += 1; //Increases max health
            healthBar.MaxHealth = maxHealth; //Increases the max health of the UI health bar
            SetHealth(healAmount); //Heals the player by 1
            healthBar.Health = health; // increases the health of the UI health bar by 1
        }

        if (collision.gameObject.tag == "Damage_Capsule")
        {
            GameManager.playerDamage += 1; //Increases the damage the player does
            Debug.Log(GameManager.playerDamage);
        }

        if (collision.gameObject.tag == "Laser_Life_Capsule")
        {
            Debug.Log("LaserLife Increase");
            MoveLaser.laserLife += 0.1f; // Increases the value of laserLife from MoveLaser by 0.05
        }
    }

    private void Start()
    {
        healthBar.SetMaxHealth(maxHealth); //Sets max health of the bar to equal the max health of the player
        if (SceneManager.GetActiveScene().name == "Verticle_Shooter_Level_Scene")
        {
            maxHealth = 6; // Resets players max health
            health = 6; // Resets players health
            enemyDamage = 1; // resets enemy damage
        }
    }

    void Update()
    {
        CheckDeath(); //Calls CheckDeath function
    }

    public void SetHealth(float healthChange)
    {
        health += healthChange; //Health increases by the value of healthChange
        health = Mathf.Clamp(health, 0, maxHealth); // Sets the range that health can be, 0 to maxHealth
        healthBar.SetHealth(health); // Increases health by how much healthChanges equals to
    }


    /* Technologies, Unity. Unity - Scripting API: Input.GetKeyDown. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Input.GetKeyDown.html. Accessed 12 Feb. 2025.
     * I used the Unity manula to remind myself the formatting for getting a keypress down
     * 
     * Technologies, Unity. Unity - Scripting API: Application.Quit. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Application.Quit.html. Accessed 12 Feb. 2025.
     * I used the Unity manual to remind myself the formatting for quitting a game
     */
void CheckDeath()
    {
        //Switches to end_Scene if the player reaches zero health
        if (health <= 0)
        {
            SceneManager.LoadScene(nextScene); // Loads the next scene when the player dies
        }
        //If the player presses the escape key, player quits the game
        if (Input.GetKey("escape"))
        {
            Debug.Log("Quit");
            Application.Quit(); // Quits the application when the player hits escape
        }
    }
}
