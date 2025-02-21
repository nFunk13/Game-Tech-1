using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/* How to Make Enemy Be Killed by a Bullet in Unity 2D Game | OnCollisionEnter2D Unity 2D Tutorial. Directed by Alexander Zotov, 2017. YouTube, https://www.youtube.com/watch?v=LMOGPN5p4NU.
 * I used this video to learn that [collision.gameObject] refers to the object that collides with another. I used this to destroy the laser when it comes in contact with an enemy
 */

public class LaserTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Laser")
        {
            Destroy(collision.gameObject); // Destroying the laser clone when it reachese the area
        }
    }
}
