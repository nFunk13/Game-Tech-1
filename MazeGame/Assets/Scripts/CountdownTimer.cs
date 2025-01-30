using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;


/*
 * Make a TIMER & COUNTDOWN in 5 Mins | Unity Tutorial for Beginners. Directed by Rehope Games, 2023. YouTube, https://www.youtube.com/watch?v=POq1i8FyRyQ. Accessed 27 Jan. 2025.
 * I used this video to help me make a count down timer in my MazeGame.
 */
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
