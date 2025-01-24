using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    /// <summary>
    /// The player's movement speed
    /// </summary>
    public float movementSpeed = 5;

    /// <summary>
    /// The radius of the contact points
    /// </summary>    
    private float groundRadius = .5f;
    
    /// <summary>
    /// Indicates if the player can move while he is in the air
    /// </summary>
    public bool airControl = true;

    /// <summary>
    /// A reference to the player's rigidbody
    /// </summary>
    private Rigidbody2D myRigidbody;

    /// <summary>
    /// Indicates if the player is grounded
    /// </summary>
    private bool grounded;

    /// <summary>
    /// Indicates if the player should jump
    /// </summary>
    private bool jump;

    /// <summary>
    /// An array of the groundpoints 
    /// that are used for checking if the player is on the ground
    /// </summary>
    public Transform groundCheck;

    public float jumpForce = 400;

    /// <summary>
    /// Defines what ground is
    /// </summary>
    public LayerMask whatIsGround;

    /// <summary>
    /// The player's start position
    /// </summary>
    private Vector2 startPos;

    private void Awake()
    {
        //Sets the references to the components
        //myAnimator = GetComponent<Animator>();
        myRigidbody = GetComponent<Rigidbody2D>();
        startPos = transform.position;
        
    }

    private void FixedUpdate()
    {
        //Gets the horizontal input
        float horizontal = Input.GetAxis("Horizontal");

        //Checks if the player is grounded
        grounded = IsGrounded();

        //Handles the player's movement
        HandleMovement(horizontal);

        //Resets all actions
        ResetActions();
    }

    // Update is called once per frame
    void Update()
    {
        //Handles the player's input
        HandleInput();
    }

    private void HandleMovement(float horizontal)
    {
        if (grounded || airControl)  //chesk if we should move the player
        {
            myRigidbody.velocity = new Vector2(horizontal * movementSpeed, myRigidbody.velocity.y); //Moves the player
        }

        if (grounded && jump) //if we should jump
        {
            // Add a vertical force to the player.
            grounded = false;
            myRigidbody.AddForce(new Vector2(0f, jumpForce));
        }

        if (transform.position.y <= -10) //If we fall down then respawn the player
        {
            transform.position = startPos;
            myRigidbody.velocity = Vector2.zero;
        }
    }

    /// <summary>
    /// Checks if the player is on the ground
    /// </summary>
    /// <returns>true if the player is on the ground</returns>
    private bool IsGrounded()
    {
        //Cheks if we are falling or if the y axis is steady
        if (myRigidbody.velocity.y <= 0)
        {
            //Makes an array of all colliders that are overlapping the ground points
            Collider2D[] colliders = Physics2D.OverlapCircleAll(groundCheck.position, groundRadius, whatIsGround);
            //Runs through the colliders to check if we are overlapping something that isn't the player
            for (int i = 0; i < colliders.Length; i++)
            {
                if (colliders[i].gameObject != gameObject) //If we are overlapping something else than our self
                {
                    return true;
                }
            }
        }
        return false; //We are not grounded
    }

    /// <summary>
    /// Handles the players input
    /// </summary>
    private void HandleInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            jump = true;
        }       
    }

    /// <summary>
    /// Resets all actions
    /// </summary>
    private void ResetActions()
    {
        jump = false;
    }
}
