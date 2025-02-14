using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Square : MonoBehaviour
{

    public Vector2Int gridPosition;

    private void OnMouseOver()
    {
        GameManager.UpdateUI(this);
    }

    void OnMouseExit()
    {
        GameManager.UpdateUI();
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
