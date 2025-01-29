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
        if (SceneManager.loadedSceneCount % 5 == 0)
        {
            CurrentScore.totalScore = 0;
        }
        score = CurrentScore.totalScore;
        scoreText.text = score.ToString();
    }

    public void AddScore()
    {
        score = CurrentScore.totalScore;
        score++;
        scoreText.text = score.ToString();
        CurrentScore.totalScore = score;
    }
}
