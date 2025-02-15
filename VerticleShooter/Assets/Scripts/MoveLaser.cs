using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLaser : MonoBehaviour
{
    [SerializeField] float speed = 500f; // Speed of the laser is initalize
    public static float laserLife = 0.2f; // Initalize how long the laser can remain on screen
    [SerializeField] float lifecount = 0f; // Initalizing what value the laser starts counting at

    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Rigidbody2D>().AddForce(transform.up * speed); // moves the laser up at the rate of speed
        laserLife = 0.2f; // Makes sure that laserLife is set to the correct value before the game starts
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
