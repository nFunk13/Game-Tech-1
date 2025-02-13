using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatePlayer : MonoBehaviour
{

    float rot = 0f; // Initalize rot
    float rotSpeed = 1f; // Initalize the rotation speed
   
    // Update is called once per frame
    void Update()
    {
        CheckInput(); // Calls CheckInput
        Rotate(); // Calls Rotate
    }

    void CheckInput()
    {
        rot = Input.GetAxis("Horizontal") * rotSpeed; // Makes the player rotate in the direection they move at the speed of rotSpeed
    }

    void Rotate()
    {
        transform.Rotate(0, 0, rot); // Rotates the player
    }
}
