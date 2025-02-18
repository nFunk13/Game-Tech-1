using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class GameManager : MonoBehaviour
{

    [HideInInspector] public GameObject gridHolder;
    public Square squarePrefab;
    public float startX = 0, startY = 0;
    public int rows, cols;
    readonly float SPACER = 0.1f;

    public TextMeshProUGUI nameTF;
    public TextMeshProUGUI rowTF;
    public TextMeshProUGUI columnTF;

    private static GameManager instance;

    public GameObject player;

    // Start is called before the first frame update
    void Start()
    {
        InitGridHolder();
        BuildGrid();
        instance = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void InitGridHolder()
    {
        gridHolder = new GameObject();
        gridHolder.name = "Grid_Holder";
        gridHolder.transform.position = new Vector2(startX, startY);
    }

    public static void UpdateUI(Square square = null)
    {
        if (square == null)
        {
            instance.nameTF.text = "---";
            instance.rowTF.text = "---";
            instance.columnTF.text = "---";
            return;
        }

        instance.nameTF.text = square.name;
        instance.rowTF.text = square.gridPosition.x.ToString();
        instance.columnTF.text = square.gridPosition.y.ToString();
    }

    void BuildGrid()
    {
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Square square = Instantiate(squarePrefab, gridHolder.transform);
                Vector2 newPosition = new Vector2(j + (j * SPACER), i + (SPACER * i));
                square.transform.localPosition = newPosition;
                square.name = "Square_" + i + "_" + j;
                square.gridPosition = new Vector2Int(i, j);
            }
        }
    }

    public static void OnDown(Square square = null)
    {
        //instance.player.GetComponent<Player>().MovePlayer(square);
        instance.player.GetComponent<Player>().LerpPlayer(square);
    }
}
