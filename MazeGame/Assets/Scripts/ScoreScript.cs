using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using Unity.VisualScripting;

public class ScoreScript : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    int score = 0;

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "Start_Scene")
        {
            CurrentScore.totalScore = 0;
        }
        score = CurrentScore.totalScore;
        scoreText.text = score.ToString();
    }

    private void Update()
    {
        if (SceneManager.GetActiveScene().name == "Start_Scene")
        {
            CurrentScore.totalScore = 0;
        }
    }

    public void AddScore()
    {
        score = CurrentScore.totalScore;
        score++;
        scoreText.text = score.ToString();
        CurrentScore.totalScore = score;
    }
}
