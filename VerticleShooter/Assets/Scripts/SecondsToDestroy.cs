using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/* Tips & Tricks - Adding Game Object Text When Destroyed. Directed by Red Devils Esports, 2023. YouTube, https://www.youtube.com/watch?v=5JfUhEC-MxE. Accessed 11 Feb. 2025
 * I used this video to learn how to make text appear on screen something is destroyed and delete it after a short period of time
 */

public class SecondsToDestroy : MonoBehaviour
{

    [SerializeField] private float secondsToDestroy = 1000f; // Initalizing the float

    // Start is called before the first frame update
    void Start()
    {
        Destroy(gameObject, secondsToDestroy); // Destroy game the gameObject after a certain amount of time
    }
}
