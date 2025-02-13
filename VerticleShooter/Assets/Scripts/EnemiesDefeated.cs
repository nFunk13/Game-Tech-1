using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SocialPlatforms.Impl;

public class EnemiesDefeated : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI enemiesDefeatedText; // Initalizing TextMeshProUGUI so that the enemies defeated can be counted

    public static int enemiesDefeated = 0; // Initalizing enemiesDefeated

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "Verticle_Shooter_Level_Scene")
        {
            enemiesDefeated = 0; // Resets the enemy counter
        }
    }

    // Update is called once per frame
    void Update()
    {
        enemiesDefeatedText.text = enemiesDefeated.ToString(); // Turns the enemies defeated integer into a string and displays it in the panel
    }
}
