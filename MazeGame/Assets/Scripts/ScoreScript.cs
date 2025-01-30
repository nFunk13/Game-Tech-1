using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

/*
 * [Quick Tutorial] How to Access Variables from Another Script - Unity. Directed by 1Min Unity Tutorials, 2020. YouTube, https://www.youtube.com/watch?v=JJUnufMLUp0. Accessed 28 Jan. 2025
 * I used this video to figure out how to transfer data between scenes
 * 
 * How to Transfer Data Between Scenes in Unity (Simple). Directed by Max O’Didily, 2023. YouTube, https://www.youtube.com/watch?v=QG5i6DL7-to. Accessed 28 Jan. 2025.
 * I also used this source to learn how to transfer data when the scenes switch.
 */

public class ScoreScript : MonoBehaviour
{
    // Initializing variables
    public TextMeshProUGUI scoreText;
    int score = 0;

    private void Start()
    {
        //sets the score equal to the players totalscore, and prints that in the UI
        score = CurrentScore.totalScore;
        scoreText.text = score.ToString();
    }

    private void FixedUpdate()
    {
        if (SceneManager.GetActiveScene().name == "Start_Scene")
        {
            CurrentScore.totalScore = 0;
        }
    }

    public void AddScore()
    {
        //Increaseing the score by 1, and then setting the total score to equal score.
        score = CurrentScore.totalScore;
        score++;
        scoreText.text = score.ToString();
        CurrentScore.totalScore = score;
    }
}
