using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Unity.VisualScripting;
using UnityEngine.UIElements;

/*Tips & Tricks - Adding Game Object Text When Destroyed. Directed by Red Devils Esports, 2023. YouTube, https://www.youtube.com/watch?v=5JfUhEC-MxE. Accessed 11 Feb. 2025
 * I used this video to learn how to make text appear on screen something is destroyed and delete it after a short period of time
 * */

public class CapsuleBehavior : MonoBehaviour
{

    [SerializeField] private GameObject capsuleText; // Creating text for the 

    private void OnTriggerEnter2D(Collider2D collision)
    {
        float xPos = 2f; // Sets the xPos for the text
        float yPos = -2.5f; // Sets the yPos for the text
        Vector2 position = new Vector2(xPos, yPos); // The position that the text will spawn in using the two variables
        Vector2 position2 = new Vector2(xPos, yPos + 0.5f); // Second postion for laser life text positoin
        if (collision.gameObject.tag == "Ship")
        {
            // Here is where I implemented the scripting that Red Devils Esports showed off in his video
            if (gameObject.tag == "Damage_Capsule")
            {
                // Here is where I implement Red Devils Esports video to create the text
                Instantiate(capsuleText, position, Quaternion.identity);// Creates Damage text
            }
            if (gameObject.tag == "Laser_Life_Capsule")
            {
                // Here is where I implement Red Devils Esports video to create the text
                Instantiate(capsuleText, position2, Quaternion.identity); // Creates Laser increase text
            }
            Destroy(gameObject); //Destroys the capsule that is triggered
        }
    }
}

