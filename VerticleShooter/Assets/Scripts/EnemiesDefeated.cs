using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;
using UnityEngine.SocialPlatforms.Impl;

public class EnemiesDefeated : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI enemiesDefeatedText;
    public static int enemiesDefeated = 0;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        enemiesDefeatedText.text = enemiesDefeated.ToString();
    }
}
