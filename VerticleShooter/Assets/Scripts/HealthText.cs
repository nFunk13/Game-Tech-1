using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class HealthText : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI healthText; // Creates text for the health of the player
    [SerializeField] TextMeshProUGUI maxHealthText; // Creates text for the max health of the player

    public Ship ship; // Allows this script to access the Ship script

    // Update is called once per frame
    void Update()
    {
        healthText.text = ship.health.ToString(); // Takes the health of the player and sets it to a string and displays it
        maxHealthText.text = ship.maxHealth.ToString(); // Takes the max helath of the player and sets it to as string and displays it
    }
}
