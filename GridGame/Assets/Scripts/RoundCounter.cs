using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RoundCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI roundNumberText; // Creating text for the round number

    public int roundNumber = 0; // Creating a float that stores the round number

    // Update is called once per frame
    void Update()
    {
        roundNumberText.text = (roundNumber + 1).ToString(); // sets roundNumberText to the roundNumber + 1
    }
}
