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

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(explosionPrefab, transform.position, transform.rotation);
        gameObject.SetActive(false);

        //NOTE: If you need enemies to be destroyed, another solution must be found :( :( :( :(
        //Destroy(gameObject); //Destroys Enemy
        
        if (collision.gameObject.tag == "Laser")
        {
            Destroy(collision.gameObject);
        }
    }
}
