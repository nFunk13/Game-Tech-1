using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class CountdownTimer : MonoBehaviour
{
    //Initializing variables
    public TextMeshProUGUI TimerText;
    public float RemainingTime;
    public string SceneName;
    private void Update()
    {
        //Checks if the remaining time is greater than zero
        if (RemainingTime > 0)
        {
            //Decreases the remaining time by how much time has passed, by the second.
            RemainingTime -= Time.deltaTime;
        }
        else
        {
            //when RemainingTime is less than or equal to zero, remainingTime will equal zero
            // and call the GameOver function
            RemainingTime = 0;
            GameOver();
        }
        
        //setting the format for minutes and seconds, and how it is displayed in the UI
        int minutes = Mathf.FloorToInt(RemainingTime / 60);
        int seconds = Mathf.FloorToInt(RemainingTime % 60);
        TimerText.text = string.Format("{0:00}:{1:00}", minutes, seconds);
    }

    void GameOver()
    {
        //switches the scene when the timer runs out
        SceneManager.LoadScene(SceneName);
    }
}
