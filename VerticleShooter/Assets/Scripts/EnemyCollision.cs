using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;
using static UnityEngine.UIElements.UxmlAttributeDescription;
using UnityEngine.UIElements;


/*
 * How to Make Enemy Be Killed by a Bullet in Unity 2D Game | OnCollisionEnter2D Unity 2D Tutorial. Directed by Alexander Zotov, 2017. YouTube, https://www.youtube.com/watch?v=LMOGPN5p4NU. Accessed 2 Feb. 2025 
 * I used this video to teach me a way to destroy the laser upon contacting the enemy
 * 
 * “Using a Custom Rotation in ‘Instantiate’ - Questions & Answers.” Unity Discussions, 15 Feb. 2013, https://discussions.unity.com/t/using-a-custom-rotation-in-instantiate/63336. Accessed 12 Feb. 2025
 * I used this forum to figure out how to rotate an object when it is instantiated
 * 
 * Technologies, Unity. Unity - Scripting API: Random.Range. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Random.Range.html. Accessed 7 Feb. 2025.
 * I used the Unity Manual to learn how to create a random number
 */

public class EnemyCollision : MonoBehaviour
{
    [SerializeField] GameObject explosionPrefab; // Creates a game object for the explosion prefab to be stored in
    [SerializeField] GameObject healthCapsulePrefab; // Creates a game object for the heath capsule prefab to be stored in
    [SerializeField] GameObject maxHealthCapsulePrefab; // Creates a game object for the max heath capsule prefab to be stored in
    [SerializeField] GameObject damageCapsulePrefab; // Creates a game object for the damage capsule prefab to be stored in
    [SerializeField] GameObject laserLifeCapsulePrefab; // Creates a game object for the laser life capsule prefab to be stored in

    // Initalizing the health of the enemy
    public int enemyHealth = 1;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Initalzing enemy respawn range
        float xRange = 2.2f;
        float yMinEnemy = 7f;
        float yRange = 2f;

        // Got help from Jordan, a game design tutor for the repositioning
        // Repositions enemy if they collide with each other
        if (collision.gameObject.tag == "Enemy")
        {
            Debug.Log("Collision Occured");
            float xPosition = Random.Range(0 - xRange, 0 + xRange); //Gives a random x coordinate
            float yPosition = Random.Range(yMinEnemy - yRange, yMinEnemy + yRange); // Gives a random y coordinate
            Vector2 newPosition = new Vector2(xPosition, yPosition); // Creates a new position in the game using the random x and y coordinates
            gameObject.transform.position = newPosition; // Reposiitons the enemy
        }

        // Destroys the enemy when collided with the ship (player)
        if (collision.gameObject.tag == "Ship")
        {
            Instantiate(explosionPrefab, transform.position, transform.rotation); // Creates an expolsion animation where the enemy is destroyed
            GameManager.singleton.UnlistEnemy(gameObject); // Removes the enemy from the active enemy array
            Destroy(gameObject); // Destroys the enemy that was rammed
            EnemiesDefeated.enemiesDefeated++; // Increases the enemiesDefeated counter by 1
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        
        // Changing the laser to be a trigger so that it doesn't bounce when hitting an enemy with multiple heath
        if (collision.gameObject.tag == "Laser")
        {
            Instantiate(explosionPrefab, transform.position, transform.rotation); //Instantiating explosion prefab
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

    void SpawnCapsule() // Function to spawn the capsule
    {
        int number = RandomNumberCapsule(); // Calls RandomNumberCapsule function

        if (number % 28 >= 20) // Checks if the remainder of number divided by 9 is greater than 4
        {
            /* “Using a Custom Rotation in ‘Instantiate’ -Questions & Answers.” Unity Discussions, 15 Feb. 2013, https://discussions.unity.com/t/using-a-custom-rotation-in-instantiate/63336. Accessed 12 Feb. 2025
             * Here is where I used the forum to figure out how to rotate an object when it is instantiated
             */
                       Debug.Log("Capsule Spawns");
            if (number % 4 == 0) // Checks if the remainder of number divided by 3 is equal to 0
            {
                Instantiate(healthCapsulePrefab, transform.position, Quaternion.Euler(new Vector3(0, 0, 90))); // Creates healthCapsule where enemy is defeated
            }
            else if (number % 4 == 1) // Checks if the remainder of number divided by 3 is equal to 1
            {
                Instantiate(maxHealthCapsulePrefab, transform.position, Quaternion.Euler(new Vector3(0, 0, 90))); // Creates maxHealthCapsule where the enemy is defeated
            }
            else if (number % 4 == 2) // Checks if the remainder of number divided by 3 is equal to 2
            {
                Instantiate(damageCapsulePrefab, transform.position, Quaternion.Euler(new Vector3(0, 0, 90))); // Creates damageCapsule where enemy is defeated
            }
            else if (number % 4 == 3) // Checks if the remainder of number divided by 3 is equal to 2
            {
                Instantiate(laserLifeCapsulePrefab, transform.position, Quaternion.Euler(new Vector3(0, 0, 90))); // Creates damageCapsule where enemy is defeated
            }
        }
    }

    // Here is where I used the Unity Manual to create a random number
    int RandomNumberCapsule() // Function to generate a random number
    {
        int randomNumber = Random.Range(1, 28); // Creates a random number between 1 and 3
        return randomNumber; // Returns the value of the random number
    }
}
