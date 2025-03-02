using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class SwitchScenes : MonoBehaviour
{
    [SerializeField] string nextScene;

    GameManager gameManager;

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

    //lines 109 through 123 were created with the help of the vide from Firnox and his sliding puzzle game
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
}
