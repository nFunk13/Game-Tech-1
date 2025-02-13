using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Heart : MonoBehaviour
{
    public Sprite[] sprites;
    public int currentHealth = 4;//current health of the heart
    public int maxHealth = 4; // the max health of the heart
    public float crossFadeToAlpha = 0f; // CrossFadeAlpha value from 0 ... 1
    public float crossFadeToOpaque = 1f; // CrossFadeALpha value from 0 ... 1;
    public float crossFadeTime = 3f; // Crossfade time in seconds
    bool isIgnoreTime = false; // CrossFadeAlpha igrnore time? True or False
    Image image; // Point to the Image component on the heart

    public void Start()
    {
        image = GetComponent<Image>(); // Gets the image component of the object
        setSprite(); // Calls the setSprite function
    }

    [ContextMenu("Damage")] // Allow Damage() function to be visible in the inspector

    public void Damage()
    {
        if (currentHealth > 0)
        {
            currentHealth--; // If the current health is greater than zero, the health decreases
            setSprite(); // setSprite function is called
        }
        if (currentHealth == 0)
        {
            image.sprite = sprites[currentHealth]; // sets the sprite to what ever value the current health is
            image.CrossFadeAlpha(crossFadeToAlpha, crossFadeTime, isIgnoreTime); // Fades the destroyed heart away
        }
    }

    public void Damage(int damage) //Overload of Damage to take a damage int parameter
    {

        if (currentHealth > 0)
        {
            currentHealth -= damage; // Damage is taken away from health
            setSprite(); // SetSprite called
        }
        if (currentHealth == 0)
        {
            image.sprite = sprites[currentHealth]; // sets the sprite to what ever value the current health is
            image.CrossFadeAlpha(crossFadeToAlpha, crossFadeTime, isIgnoreTime); // Fades the destroyed heart away
        }
    }

    void setSprite()
    {
        image.sprite = sprites[currentHealth]; // sets the sprite to what ever value the current health is
    }

    [ContextMenu("Reset Health")]

    public void Reset()
    {
        currentHealth = maxHealth; // Sets the current health to max health when the game restarts
        setSprite(); // Calls setSprite function
        image.CrossFadeAlpha(crossFadeToOpaque, crossFadeTime, isIgnoreTime); // Fades the destroyed heart away
    }
}