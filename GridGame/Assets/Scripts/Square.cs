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

    private void OnMouseOver()
    {
        Debug.Log(name);
        GameManager.UpdateUI(this);
        spriteRenderer.material.color = mouseOverColor;
    }

    void OnMouseExit()
    {
        GameManager.UpdateUI();
        spriteRenderer.material.color = originalColor;
    }

    private void OnMouseDown()
    {
        GameManager.OnDown(this); // This refers to the object that exists in memory memory
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
