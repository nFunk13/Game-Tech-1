using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    float respawnX; // where the enemies will respawn on the x axis
    float respawnY = 6; // where the enemies will respawn on the y axis
    public static int DamageDealt = 1; // how much damage the enmies will deal

    // Start is called before the first frame update
    void Start()
    {
        respawnX = transform.position.x; // Finds where the enemies are located
    }

    public void Respawn()
    {
        gameObject.SetActive(true); // Sets the enemies to active
        Vector2 newPos = new Vector2(respawnX, respawnY); // Creates a new position for the enemies
        transform.position = newPos; // Sets the new position for the enemies
        GetComponent<Rigidbody2D>().velocity = Vector2.zero; // Sets the velocity to zero
    }
}
