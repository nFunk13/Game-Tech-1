using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/* Simple Health Bar Unity Tutorial. Directed by Gatsby, 2023. YouTube, https://www.youtube.com/watch?v=lYZayXViTN8. Accessed 5 Feb. 2025
 * I used this video to learn how to make a health bar
 */

public class HealthBarUI : MonoBehaviour
{
    // Initalizing variables for the HealthBarUI
    public float Health, MaxHealth, Width, Height;

    [SerializeField] private RectTransform healthBar; // Allowing for the red bar to be modified

    public void SetMaxHealth(float maxHealth)
    {
        MaxHealth = maxHealth; // Sets the maxHelath
    }

    public void SetHealth(float health)
    {
        Health = health; // Changes the health by what ever healthIncreases equals

        float newWidth = (Health / MaxHealth) * Width; // Creates the new width for the red health bar

        healthBar.sizeDelta = new Vector2(newWidth, Height); // Changes the red health bar to be the new width
    }
}