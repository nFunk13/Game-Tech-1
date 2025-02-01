using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitch : MonoBehaviour
{
    //Initializing the variables
    public string sceneName;

    // Update is called once per frame
    void Update()
    {
        // runs the CheckStart function 
        CheckStart();
        if(Input.GetKeyDown(KeyCode.Escape))
        {
            Application.Quit();
        }
    }

    void CheckStart()
    {
        //If the person clicks down on the mouse
        if (Input.GetMouseButtonDown(0))
        {
            //If the active scene is the start scene, totalScore equals zero, resetting when the player resets
            if (SceneManager.GetActiveScene().name == "Start_Scene")
            {
                CurrentScore.totalScore = 0;
            }
            //Switches scenes to whatever sceneName is equal too
            SceneManager.LoadScene(sceneName);
        }
    }

}
