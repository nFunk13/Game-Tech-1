using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


/* Make a TIMER & COUNTDOWN in 5 Mins | Unity Tutorial for Beginners. Directed by Rehope Games, 2023. YouTube, https://www.youtube.com/watch?v=POq1i8FyRyQ.
 * I used this video to remined myself how to make a timer in Unity
 * 
 * “How to Make a Timer That Counts up in Seconds, as an Int? - Questions & Answers.” Unity Discussions, 31 Aug. 2015, https://discussions.unity.com/t/how-to-make-a-timer-that-counts-up-in-seconds-as-an-int/147546.
 * I used this forum to figure out how to make the countdown timer only display the numbers in seconds
 */
public class Timer : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI timerText; // Serialized field that shows the timer
    public float remainingTime; // a float that shows the remaining time
    // The time limit depending based on the different rounds
    public int timeLimitOne = 60;
    public int timeLimitTwo = 45;
    public int timeLimitThree = 30;

    private void Start()
    {
        remainingTime = timeLimitOne; // When it starts, remainingTime equals the first time limit
    }

    // Update is called once per frame
    void Update()
    {
        remainingTime -= Time.deltaTime; // remainingTime decreases based on how much time has passed
        int seconds = (int)remainingTime; // This is where I used the forum to make the timer display seconds only
        timerText.text = seconds.ToString(); // turns the seconds float into a string that is displayed in the UI
    }
}
