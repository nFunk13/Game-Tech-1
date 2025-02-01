using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DestroyWall : MonoBehaviour
{
    public GameObject DestroiedObject;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        //Destroys the object that the player touches (Destructible walls in this case)
        if (collision.gameObject.tag == "Player")
        {
            Debug.Log("OnCollisionEnter2d");
            Destroy(DestroiedObject);
        }
    }
}
