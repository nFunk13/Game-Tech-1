using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class RandomCollectible : MonoBehaviour
{
    public GameObject Wall;
    public GameObject DestroyableWall;
    public GameObject MovingObject;

    void OnTriggerEnter2D(Collider2D collider)
    {
        RepositionCollectible();
    }

    private void OnCollisionEnter(Collision collision)
    {
        
    }

    void RepositionCollectible()
    {
        float newX = Random.Range(-31, 43);
        float newY = Random.Range(-23, 39);
        Vector2 newPos = new Vector2(newX, newY);
        transform.position = newPos;
        GameObject.Find("Score_Canvas").GetComponent<ScoreScript>().AddScore();
    }
}
