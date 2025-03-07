using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Square : MonoBehaviour
{

    public Vector2Int gridPosition;
    public Material mouseOverMaterial; // Drag MouseOverMaterial into Square prefab's Square script to assign

    //When the mouse hoverse over the GameObject, it turns to this color
    static Color mouseOverColor;

    //This stores the GameObject's original color
    Color originalColor;
    //create a Hidden Color to discover
    public Color hiddenColor;

    //Is the Square active?
    public bool isActive = false;

    //Get the GameObjects's spriteRenderer to access the GameObject's material and color
    SpriteRenderer spriteRenderer; // A spriteRenderer to get and swap colors

    private void Awake()
    {
        //Get the spriteRenderer component from the GameObject
        spriteRenderer = GetComponent<SpriteRenderer>();

        //Get the original color of the GameObject
        originalColor = spriteRenderer.material.color;
        mouseOverColor = mouseOverMaterial.color;
    }

    void OnMouseExit()
    {
        //GameManager.UpdateUI(); // Calls the UpdateUI() function
        //spriteRenderer.material.color = originalColor; // sets the squares color to the original color (white)
    }

    void OnMouseDown()
    {
        GameManager.OnDown(this); // Calls the OnDown function from GameManager
    }

    public void SetColor(Color color)
    {
        spriteRenderer.material.color = color; // Sets the sprites material color to the value of color
    }

    public void ResetColor()
    {
        spriteRenderer.material.color = originalColor; // Resets the sprites color to the original color
    }

    public void ShowColor()
    {
        spriteRenderer.material.color = hiddenColor; // Reveals the hidden color of the square
    }

    public Color GetColor()
    {
        return spriteRenderer.material.color; // returns the color of the sprites material
    }

    public void SetActive(bool isActive)
    {
        this.gameObject.SetActive(isActive); // Checks if the game object is active
    }
}