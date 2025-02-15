using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

/* Technologies, Unity. Unity - Scripting API: Application.Quit. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Application.Quit.html. Accessed 12 Feb. 2025.
 * I used this source to remind myself how to quit the game using escape
 * 
 * Technologies, Unity. Unity - Scripting API: Input.GetKeyDown. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Input.GetKeyDown.html. Accessed 12 Feb. 2025.
 * I used this source to remind myself how to format getting the input for a keypress
 */

public class SceneSwitcher : MonoBehaviour
{
    [SerializeField] string nextScene; // Initalize string for the next scene

    //Got Owen Manchek's help with this section of code
    private void Awake()
    {
        MySetResolution();
    }
    void Update()
    {
        CheckSwitch(); // Calls CheckSwitch
        QuitGame(); // Calls QuitGame
    }

    void CheckSwitch()
    {
        if (Input.GetMouseButtonDown(0))
        {
            SceneManager.LoadScene(nextScene); // Switches to the next scene
        }
    }

    //Got Owen Manchek's help with this section of code
    void MySetResolution()
    {
        Screen.SetResolution(450, 800, false);
    }

    void QuitGame()
    {
        if (Input.GetKey(KeyCode.Escape))
        {
            Application.Quit(); // Quits the game when escape is clicked
        }
    }
}
