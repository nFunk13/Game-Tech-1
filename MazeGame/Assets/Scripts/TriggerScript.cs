using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerScript : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collision)
    {
        //checks if the object starts to be triggered
        Debug.Log("OnTriggerEnter2D");
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        //checks if the object stops being triggered
        Debug.Log("OnTriggerExit2D");
    }

    void OnTriggerStay2D(Collider2D collider)
    {
        //checks if the object continues to be triggered
        Debug.Log("OnTriggerStay2D");
    }
}
