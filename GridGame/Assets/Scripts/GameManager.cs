using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEditor.Sprites;
using Unity.Collections.LowLevel.Unsafe;
using UnityEditor.SceneManagement;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    /* Technologies, Unity. Unity - Scripting API: SceneManagement.SceneManager.activeSceneChanged. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SceneManagement.SceneManager-activeSceneChanged.html. Accessed 23 Feb. 2025.
     * I used the Unity Manual to remind myself what the header for managing scenes are (using UnityEngine.SceneManagement)
     * and the LoadScene function.
     */

    [HideInInspector] public GameObject gridHolder;
    public Square squarePrefab;
    public float startX = 0, startY = 0;
    public int rows, cols;
    readonly float SPACER = 0.1f;

    public TextMeshProUGUI nameTF;
    public TextMeshProUGUI rowTF;
    public TextMeshProUGUI columnTF;

    Square firstSquare;
    Square secondSquare;

    public Timer timer;

    public RoundCounter roundCounter;

    [SerializeField] int numberOfSquares = 0;

    private static GameManager instance;

    [SerializeField] string nextScene;

    //An array that holds colors for squares
    public Color[] squareColorsArray;

    //A list to randomize and assign colors 
    public List<Color> squareColorsList = new List<Color>();

    //public GameObject player;

    // Start is called before the first frame update
    void Start()
    {
        InitGridHolder();
        ColorsArrayToList();
        BuildGrid();
        instance = this; //the key to creating a singleton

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
                Vector2 newPos = new Vector2(j + (SPACER * j), i + (SPACER * i));
                square.transform.localPosition = newPos;
                square.name = "Square_" + i + "_" + j;
                square.gridPosition = new Vector2Int(i, j);
                square.hiddenColor = GetRandomColor();
                numberOfSquares++;
            }
        }
    }

    // Define colors in the squareColorsArray in the Unity Editor under GameManager
    void ColorsArrayToList()
    {
        foreach (Color color in squareColorsArray)
        {
            squareColorsList.Add(color);
            squareColorsList.Add(color);
            if (SceneManager.GetActiveScene().name == "MatchingGame_4x6")
            {
                squareColorsList.Add(color);
            }
        }
    }

    public Color GetRandomColor()
    {
        int rNum = Random.Range(0, squareColorsList.Count);
        Color color = squareColorsList[rNum];
        squareColorsList.RemoveAt(rNum);
        return color;
    }

    public static void OnDown(Square square = null)
    {
        if (instance.firstSquare == null)
        {
            instance.FirstTurn(square);
        }
        else
        {
            instance.SecondTurn(square);
        }
    }

    // There is probably a much better way to get the firstSquare's hidden color to remain visible
    // Ask tutor about this
    private void Update()
    {
        KeepFirstSquareColor();
    }

    void FirstTurn(Square square = null)
    {
        instance.firstSquare = square;
        square.ShowColor();
    }

    void SecondTurn(Square square = null)
    {
        if (instance.secondSquare == null)
        {
            instance.secondSquare = square;
            square.ShowColor();
            StartCoroutine(instance.CheckMatch(firstSquare, secondSquare));
        }
    }

    IEnumerator CheckMatch(Square firstSquare, Square secondSquare)
    {
        yield return new WaitForSeconds(1);
        Debug.Log("CheckMatch");
        if (firstSquare.hiddenColor == secondSquare.hiddenColor && firstSquare != secondSquare)
        {
            Match();
            Debug.Log("Match");
        }
        else
        {
            NoMatch(firstSquare, secondSquare);
            Debug.Log("NoMatch");
        }
        ResetBoard();
    }

    void Match()
    {
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        instance.firstSquare = null;
        instance.secondSquare = null;
        numberOfSquares -= 2;
        switchScenes();
    }

    void NoMatch(Square firstSquare, Square secondSquare)
    {
        instance.firstSquare.ResetColor();
        instance.secondSquare.ResetColor();
        instance.firstSquare = null;
        instance.secondSquare = null;
    }

    void ResetBoard()
    {
        if (numberOfSquares == 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            ResetTimer();
            Destroy(gridHolder);
            InitGridHolder();
            ColorsArrayToList();
            BuildGrid();
        }
    }

    void ResetTimer()
    {
        if (roundCounter.roundNumber % 3 == 0)
        {
            timer.remainingTime = timer.timeLimitOne;
        }
        else if (roundCounter.roundNumber % 3 == 1)
        {
            timer.remainingTime = timer.timeLimitTwo;
        }
        else if (roundCounter.roundNumber % 3 == 2)
        {
            timer.remainingTime = timer.timeLimitThree;
        }
    }

    void KeepFirstSquareColor()
    {
        if (firstSquare != null)
        {
            firstSquare.ShowColor();
        }
    }

    /* Technologies, Unity. Unity - Scripting API: SceneManagement.SceneManager.activeSceneChanged. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SceneManagement.SceneManager-activeSceneChanged.html. Accessed 23 Feb. 2025.
     * This is where I used the Unity Manual for loading the next scene
     */
    void switchScenes()
    {
        if (roundCounter.roundNumber % 3 == 0 /*&& roundCounter.roundNumber > 2*/) //test
        {
            Destroy(gridHolder);
            Debug.Log("Next Scene");
            SceneManager.LoadScene(nextScene);
        }
    }

}
