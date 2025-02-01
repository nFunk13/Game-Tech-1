using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KeyboardMovement : MonoBehaviour
{
    //initializing variables
    [SerializeField] float xMove = 1f;
    [SerializeField] float yMove = 1f;
    Rigidbody2D rb;
    public float speed = 10f;

    // Start is called before the first frame update
    void Start()
    {
        //sets the rb variable equal to the Rigidbody2D component of the player
        rb = GetComponent<Rigidbody2D>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //calls the CheckInput and MovePlayer functions
        CheckInput();
        MovePlayer();
    }

    void CheckInput()
    {
        //sets xMove to control the horizontal movement
        //sets yMove to control the vertical movement
        xMove = Input.GetAxis("Horizontal");
        yMove = Input.GetAxis("Vertical");
    }

    void MovePlayer()
    {
        //determines how fast and which directions the player moves
        rb.AddForce(new Vector2(xMove, yMove) * speed);
    }
}
