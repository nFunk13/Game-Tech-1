using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RandomCollectible : MonoBehaviour
{

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.tag == "Wall")
        {
            Debug.Log("WallTouched");
            RepositionCollectible();
        }
    }
    
    private void OnCollisionStay2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Wall")
        {
            Debug.Log("Inside Wall");
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if(collision.gameObject.tag == "Wall")
        {
            Debug.Log("Inside Wall");
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("OnTriggerEnter2D");
    }

    void OnTriggerExit2D(Collider2D collider)
    {
        Debug.Log("OnTriggerExit2D");
    }

    void OnTriggerStay2D(Collider2D collider)
    {
        Debug.Log("OnTriggerStay2D");
    }


    void OnTriggerEnter2D(Collider2D collider)
    {
        RepositionCollectible();
    }

    public void RepositionCollectible()
    {
        float newX = Random.Range(-31, 43);
        float newY = Random.Range(-23, 39);
        Vector2 newPos = new Vector2(newX, newY);
        transform.position = newPos;
        GameObject.Find("Score_Canvas").GetComponent<ScoreScript>().AddScore();
    }
}