using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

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
