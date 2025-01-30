using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CollisionScript : MonoBehaviour
{
    void OnCollisionEnter2D(Collision2D collision)
    {
        //Checks if player started colliding with the object
        Debug.Log("OnCollisionEnter2D");
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        //Checks if player stopped colliding with the object
        Debug.Log("OnCollisionExit2D");
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        //Checks if player continues to collide with the wall
        Debug.Log("OnCollisionStay2D");
    }
}
