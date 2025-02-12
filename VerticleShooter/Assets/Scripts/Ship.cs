using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ship : MonoBehaviour
{
    public GameObject explosionPrefab;

    public float health, maxHealth, healAmount;

    [SerializeField] string nextScene;

    public int enemyDamage;

    [SerializeField] private HealthBarUI healthBar;

    [SerializeField] private GameManager gameManager;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        enemyDamage = GameManager.enemyDamage;
        Instantiate(explosionPrefab, transform.position, transform.rotation);
        if (collision.gameObject.tag == "Enemy")
        {
            SetHealth(-enemyDamage);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Heal_Capsule")
        {
            Debug.Log("Heal Capsule Collected");
            SetHealth(healAmount);

            healthBar.Health = health;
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
    }

    private void Start()
    {
        healthBar.SetMaxHealth(maxHealth); //Sets max health of the bar to equal the max health of the player
    }

    void Update()
    {
        CheckDeath(); //Calls CheckDeath function
    }

    public void SetHealth(float healthChange)
    {
        health += healthChange; //Health increases by the value of healthChange
        health = Mathf.Clamp(health, 0, maxHealth);
        healthBar.SetHealth(health);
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
            SceneManager.LoadScene(nextScene);
        }
        //If the player presses the escape key, player quits the game
        if (Input.GetKey("escape"))
        {
            Debug.Log("Quit");
            Application.Quit();
        }
    }
}
