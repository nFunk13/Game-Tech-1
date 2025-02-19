using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RoundCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI roundNumberText;

    public static int roundNumber = 0;

    // Update is called once per frame
    void Update()
    {
        roundNumberText.text = roundNumber.ToString();
    }
}
