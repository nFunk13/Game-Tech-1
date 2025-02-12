using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/*
 * How to Make Enemy Be Killed by a Bullet in Unity 2D Game | OnCollisionEnter2D Unity 2D Tutorial. Directed by Alexander Zotov, 2017. YouTube, https://www.youtube.com/watch?v=LMOGPN5p4NU.
 * I used this video to teach me a way to destroy the laser upon contacting the enemy
 */

public class EnemyCollision : MonoBehaviour
{
    public GameObject explosionPrefab;
    public GameObject healthCapsulePrefab;
    public GameObject maxHealthCapsulePrefab;
    public GameObject damageCapsulePrefab;
    public EnemiesDefeated defeatedEnemies;

    public int enemyHealth = 1;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        float xRange = 2.2f;
        float yMinEnemy = 7f;
        float yRange = 2f;



        // Got help from Jordan, a game design tutor for the repositioning
        if (collision.gameObject.tag == "Enemy")
        {
            Debug.Log("Collision Occured");
            float xPosition = Random.Range(0 - xRange, 0 + xRange);
            float yPosition = Random.Range(yMinEnemy - yRange, yMinEnemy + yRange);
            Vector2 newPosition = new Vector2(xPosition, yPosition);
            gameObject.transform.position = newPosition;
        }

        if (collision.gameObject.tag == "Ship")
        {
            Instantiate(explosionPrefab, transform.position, transform.rotation);
            GameManager.singleton.UnlistEnemy(gameObject);
            Destroy(gameObject);
            EnemiesDefeated.enemiesDefeated++;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        // Changing the laser to be a trigger so that it doesn't bounce when hitting an enemy with multiple heath
        if (collision.gameObject.tag == "Laser")
        {
            //Instantiating explosion prefab
            Instantiate(explosionPrefab, transform.position, transform.rotation);
            Destroy(collision.gameObject); // Destroying laser prefab clone
            enemyHealth -= GameManager.playerDamage; // Decreasing enemyHealth
            if (enemyHealth <= 0)
            {
                GameManager.singleton.UnlistEnemy(gameObject); // Remove from array
                Destroy(gameObject); //Destroy enemy
                EnemiesDefeated.enemiesDefeated++; //Increase how many enemies have been defeated by 1
                SpawnCapsule(); // Activates function to see if a capsule will spawn
            }
        }
    }

    void SpawnCapsule()
    {
        int number = RandomNumberCapsule();

        if (number % 9 > 4)
        {
            Debug.Log("Capsule Spawns");
            if (number % 3 == 0)
            {
                Instantiate(healthCapsulePrefab, transform.position, transform.rotation);
            }
            else if (number % 3 == 1)
            {
                Instantiate(maxHealthCapsulePrefab, transform.position, transform.rotation);
            }
            else if (number % 3 == 2)
            {
                Instantiate(damageCapsulePrefab, transform.position, transform.rotation);
            }
        }
    }

    int RandomNumberCapsule()
    {
        int randomNumber = Random.Range(1, 10); // Creates a random number between 1 and 3
        return randomNumber;
    }
}
