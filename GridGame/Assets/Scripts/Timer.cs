using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;


/* Make a TIMER & COUNTDOWN in 5 Mins | Unity Tutorial for Beginners. Directed by Rehope Games, 2023. YouTube, https://www.youtube.com/watch?v=POq1i8FyRyQ.
 * I used this video to remined myself how to make a timer in Unity
 */
public class Timer : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI timerText;
    [SerializeField] float remainingTime;

    // Update is called once per frame
    void Update()
    {
        remainingTime -= Time.deltaTime;
        int seconds = (int)remainingTime;
        timerText.text = string.Format("{0000}", seconds);
    }
}
