using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Tree;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using static UnityEngine.Rendering.DebugUI.Table;
using static UnityEngine.UIElements.UxmlAttributeDescription;
using UnityEngine.Windows;
public class SwitchScenes : MonoBehaviour
{
    [SerializeField] string nextScene; // Creating a serialized field for the next scene

    /* How to Use TOUCH with the NEW Input System in Unity.Directed by samyam, 2022. YouTube, https://www.youtube.com/watch?v=4MOOitENQVg. Accessed 2 March 2025.
     * I used this video to get an understanding of the new input system for unity.I implemented some of the touch menchanics they used in there demostration
    */

    //Creating PlayerInput and PlayerAction variables for the new input system
    private PlayerInput playerInput; 
    private InputAction touchPositionAction;

    private InputAction touchPressAction;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>(); // Sets the player to be the component of PlayerInput
        touchPressAction = playerInput.actions["TouchPress"]; // TouchPressAction is set to the TouchPress action
        touchPositionAction = playerInput.actions["TouchPosition"]; // touchPositionAction is set to the TouchPosition action
        Screen.SetResolution(1920, 1080, true); // Setting screen resolution
    }

    private void OnEnable()
    {
        touchPressAction.performed += TouchPressed; // When clicked or tapped, touchPressAction calls the TouchPressed function
    }

    private void TouchPressed(InputAction.CallbackContext context)
    {
        float value = context.ReadValue<float>(); // Creates a float that equals the value of touchPressAction
        Vector2 position = touchPositionAction.ReadValue<Vector2>(); // Creates a Vector2 based on the position of where the player clicks or taps
        if (value > 0) // Checks if the screen was clicked/pressed
        {
            SceneManager.LoadScene(nextScene); // loads the next scene
        }
    }

    private void OnDisable()
    {
        touchPressAction.performed -= TouchPressed; //Removes TouchPressed from touchPressAction
    }

    // Tried to get Input from key to work with the new input system, but I could not figure it out
    // Tried using the old system, but "Input." is getting an error
    /*private void Update()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            QuitGame();
        }
    }

    void QuitGame()
    {
        Application.Quit();
    }*/
}
