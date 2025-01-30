using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class RandomCollectible : MonoBehaviour
{

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // calls the RepositionCollectible function
        RepositionCollectible();
    }

    public void RepositionCollectible()
    {
        //Spawns the collectible to a random position within the board
        float newX = Random.Range(-31, 43);
        float newY = Random.Range(-23, 39);
        Vector2 newPos = new Vector2(newX, newY);
        transform.position = newPos;
        GameObject.Find("Score_Canvas").GetComponent<ScoreScript>().AddScore();
    }
}