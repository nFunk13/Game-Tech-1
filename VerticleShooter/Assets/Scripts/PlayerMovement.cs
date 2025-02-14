using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] float xMove = 10f, yMove = 10f; // sets the movement speed for the x and y axis
    [SerializeField] float xSpeed = 10f, ySpeed = 10f; // sets the speed for the x and y axis
    [SerializeField] float boundsLeft = -2.1f, boundsRight = -2.1f, boundsDown = -4.45f; // sets the bounds for the game
    public float boundsUp = -1f;

    Rigidbody2D rb; // stores the rigidbody in rb

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>(); // Find the rigidbody2D component and stores it in rb
    }

    void CheckUpdates()
    {
        xMove = Input.GetAxis("Horizontal") * xSpeed; // Player moves horizontally at xSpeed
        yMove = Input.GetAxis("Vertical") * ySpeed; // Player moves vertically at ySpeed
    }

    // Update is called once per frame
    void Update()
    {
        CheckUpdates(); //calls CheckUpdates
    }

    void move()
    {
        Vector2 newVelocity = new Vector2(xMove, yMove); // creates a velocity using xMove and yMove
        rb.velocity = newVelocity; // sets the gameObjects velocity to newVelocity
    }

    void FixedUpdate()
    {
        CheckBounds(); // Calls CheckBounds
        move(); // Calls move
    }

    void CheckBounds()
    {
        Vector2 maxPosX; // Initalize maxPosX
        Vector2 maxPosY; // Initalize maxPosY

        if (transform.position.x < boundsLeft)
        {
            maxPosX = new Vector2(boundsLeft, transform.position.y); //sets the max position for X to be the left bound and the current y value
            transform.position = maxPosX; // sets the gameObjects position to maxPosX
        }
        else if (transform.position.x > boundsRight)
        {
            maxPosX = new Vector2(boundsRight, transform.position.y); //sets the max position for X to be the right bound and the current y value
            transform.position = maxPosX; // sets the gameObjects position to maxPosX
        }

        //Vertical
        if (transform.position.y < boundsDown)
        {
            maxPosY = new Vector2(transform.position.x, boundsDown); //sets the max position for Y to be the down bound and the current x value
            transform.position = maxPosY; // sets the gameObjects position to maxPosY
        }
        else if (transform.position.y > boundsUp)
        {
            maxPosY = new Vector2(transform.position.x, boundsUp); //sets the max position for Y to be the up bound and the current x value
            transform.position = maxPosY; // sets the gameObjects position to maxPosY
        }
    }
}
