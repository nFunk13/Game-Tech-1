using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    Square target; // Initalzing a Square variable named target
    bool isMoving = false; // Sets a bool named isMoving to false
    public float speed = 5f; // Sets the speed to 5

    public void MovePlayer(Square square = null)
    {
        gameObject.transform.position = square.transform.position; //Moves the player object to the position of the square
    }

    public void LerpPlayer(Square square = null)
    {
        if (isMoving == false) // Checks if the square is moving
        {
            target = square; // sets target to the selected square
            isMoving = true; // sets isMoving to true
        }
        else if (isMoving == true)
        {
            // Moves the player's position to the selected square dependent on Time.deltaTime and speed
            transform.position = Vector2.MoveTowards(transform.position, target.transform.position, Time.deltaTime * speed);
            if (transform.position == target.transform.position) // Checks if the player's position is the same as the square's position
            {
                isMoving = false; // Sets isMoving to false
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (isMoving == true) // Checks if isMoving is true
        {
            LerpPlayer(); // Calls LerpPlayer function
        }
    }   
}
