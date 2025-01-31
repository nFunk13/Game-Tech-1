using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{

    [SerializeField] float xMove = 10f, yMove = 10f;
    [SerializeField] float xSpeed = 10f, ySpeed = 10f;
    [SerializeField] float boundsLeft = -2.1f, boundsRight = -2.1f, boundsUp = -2f, boundsDown = -4.45f;


    Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void CheckUpdates()
    {
        xMove = Input.GetAxis("Horizontal") * xSpeed;
        yMove = Input.GetAxis("Vertical") * ySpeed;
    }

    // Update is called once per frame
    void Update()
    {
        CheckUpdates();
    }

    void move()
    {
        Vector2 newVelocity = new Vector2(xMove, yMove);
        rb.velocity = newVelocity;
    }

    void FixedUpdate()
    {
        CheckBounds();
        move();
    }

    void CheckBounds()
    {
        Vector2 maxPosX;
        Vector2 maxPosY;

        if (transform.position.x < boundsLeft)
        {
            maxPosX = new Vector2(transform.position.y, boundsLeft);
            transform.position = maxPosX;
        }
        else if (transform.position.x > boundsRight)
        {
            maxPosX = new Vector2(transform.position.y, boundsRight);
            transform.position = maxPosX;
        }

        //Vertical
        if (transform.position.y < boundsDown)
        {
            maxPosY = new Vector2(transform.position.x, boundsDown);
            transform.position = maxPosY;
        }
        else if (transform.position.y > boundsUp)
        {
            maxPosY = new Vector2(transform.position.x, boundsDown);
            transform.position = maxPosY;
        }
    }
}
