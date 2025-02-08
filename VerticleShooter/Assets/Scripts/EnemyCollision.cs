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

    public int enemyHealth = 2;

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
        }


        // How to make enemies not bounce upwards?
        if (collision.gameObject.tag == "Laser")
        {
            Instantiate(explosionPrefab, transform.position, transform.rotation);
            Destroy(collision.gameObject);
            enemyHealth -= GameManager.playerDamage;
            if (enemyHealth <= 0)
            {
                GameManager.singleton.UnlistEnemy(gameObject);
                Destroy(gameObject);
            }            
        }
    }
}
