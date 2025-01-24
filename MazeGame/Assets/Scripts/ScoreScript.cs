using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ScoreScript : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    int score = 0;

    public void AddScore()
    {
        score++;
        scoreText.text = score.ToString();
    }
}
