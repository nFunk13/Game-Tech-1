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
    [SerializeField] string nextScene;
    GameManager gameManager;

    /* How to Use TOUCH with the NEW Input System in Unity.Directed by samyam, 2022. YouTube, https://www.youtube.com/watch?v=4MOOitENQVg. Accessed 2 March 2025.
     * I used this video to get an understanding of the new input system for unity.I implemented some of the touch menchanics they used in there demostration
    */
    private PlayerInput playerInput;
    private InputAction touchPositionAction;

    private InputAction touchPressAction;

    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        touchPressAction = playerInput.actions["TouchPress"];
        touchPositionAction = playerInput.actions["TouchPosition"];
    }

    private void OnEnable()
    {
        touchPressAction.performed += TouchPressed;
    }

    private void TouchPressed(InputAction.CallbackContext context)
    {
        float value = context.ReadValue<float>();
        Vector2 position = touchPositionAction.ReadValue<Vector2>();
        if (value > 0)
        {
            SceneManager.LoadScene(nextScene);
        }
    }

    private void OnDisable()
    {
        touchPressAction.performed -= TouchPressed;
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
