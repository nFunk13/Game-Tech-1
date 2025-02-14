using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLaser : MonoBehaviour
{
    [SerializeField] float speed = 500f; // Speed of the laser is initalize
    [SerializeField] float laserLife = 6f, lifecount = 0f; // Initalize the life of the laser and the life of the laser

    PlayerMovement playerMovement;

    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Rigidbody2D>().AddForce(transform.up * speed); // moves the laser up at the rate of speed
    }

    // Update is called once per frame
    void Update()
    {
        CheckLife(); // calls CheckLife function
    }

    void CheckLife()
    {
        lifecount += Time.deltaTime; // Increases lifecount by 1
        if (lifecount >= laserLife)
        {
            Destroy(gameObject); // Destroys the laser when lifecount is the same value as laserlife
        }
    }
}
