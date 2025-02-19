using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class RoundCounter : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI roundNumberText;

    public static int roundNumber = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        roundNumberText.text = roundNumber.ToString();
    }
}
