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

    [SerializeField] private GameObject capsuleText;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        float xPos = 2f;
        float yPos = -2.5f;
        Vector2 position = new Vector2(xPos, yPos);
        if (collision.gameObject.tag == "Ship")
        {
            // Here is where I implemented the scripting that Red Devils Esports showed off in his video
            if (gameObject.tag == "Heal_Capsule")
            {

                Instantiate(capsuleText, position, Quaternion.identity); // Creates heal text
            }
            if (gameObject.tag == "Max_Health_Capsule")
            {

                Instantiate(capsuleText, position, Quaternion.identity); // Creates max health increase text
            }
            if (gameObject.tag == "Damage_Capsule")
            {

                Instantiate(capsuleText, position, Quaternion.identity);// Creates Damage text
            }
            Destroy(gameObject);

        }
    }
}

