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
    Square thirdSquare;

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
        else if (instance.secondSquare == null)
        {
            instance.SecondTurn(square);
        }
        else if (instance.thirdSquare == null && SceneManager.GetActiveScene().name == "MatchingGame_4x6")
        {
            instance.ThirdTurn(square);
        }
    }

    // There is probably a much better way to get the firstSquare's hidden color to remain visible
    // Ask tutor about this
    private void Update()
    {
       KeepColorVisible();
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
            if (SceneManager.GetActiveScene().name == "MatchingGame_4x4")
            {
                StartCoroutine(instance.CheckMatchTwo(firstSquare, secondSquare));
            }
        }
    }

    void ThirdTurn(Square square = null)
    {
        if (instance.thirdSquare == null)
        {
            instance.thirdSquare = square;
            square.ShowColor();
            if (SceneManager.GetActiveScene().name == "MatchingGame_4x6")
            {
                StartCoroutine(instance.CheckMatchThree(firstSquare, secondSquare, thirdSquare));
            }
        }
    }

    IEnumerator CheckMatchTwo(Square firstSquare, Square secondSquare)
    {
        yield return new WaitForSeconds(1);
        Debug.Log("CheckMatch");
        if (firstSquare.hiddenColor == secondSquare.hiddenColor && firstSquare != secondSquare)
        {
            MatchTwo();
            Debug.Log("Match");
        }
        else
        {
            NoMatchTwo(firstSquare, secondSquare);
            Debug.Log("NoMatch");
        }
    }

    IEnumerator CheckMatchThree(Square firstSquare, Square secondSquare, Square thirdSquare)
    {
        yield return new WaitForSeconds(1);
        Debug.Log("CheckMatch");
        if (firstSquare.hiddenColor == secondSquare.hiddenColor && firstSquare != secondSquare)
        {
            if (secondSquare.hiddenColor == thirdSquare.hiddenColor && secondSquare != thirdSquare)
            {
                MatchThree();
                Debug.Log("Match");
            }
        }
        else
        {
            NoMatchThree(firstSquare, secondSquare, thirdSquare);
            Debug.Log("NoMatch");
        }
    }

    void MatchTwo()
    {
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        instance.firstSquare = null;
        instance.secondSquare = null;
        numberOfSquares -= 2;
        if (numberOfSquares == 0 && roundCounter.roundNumber % 3 != 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            ResetBoard();
        }
        else if (numberOfSquares == 0 && roundCounter.roundNumber % 3 == 0 && roundCounter.roundNumber > 2)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            SwitchScenes();
        }
    }

    void NoMatchTwo(Square firstSquare, Square secondSquare)
    {
        instance.firstSquare.ResetColor();
        instance.secondSquare.ResetColor();
        instance.firstSquare = null;
        instance.secondSquare = null;
    }

    void MatchThree()
    {
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        instance.thirdSquare.ResetColor();
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        numberOfSquares += 2;
        if (numberOfSquares == 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            ResetBoard();
        }
        else if (numberOfSquares == 0 && roundCounter.roundNumber % 3 == 0 && roundCounter.roundNumber > 2)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            SwitchScenes();
        }
    }

    void NoMatchThree(Square firstSquare, Square secondSquare, Square thirdSquare)
    {

        instance.firstSquare.ResetColor();
        instance.secondSquare.ResetColor();
        instance.thirdSquare.ResetColor();
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
    }

    void ResetBoard()
    {
        if (numberOfSquares == 0)
        {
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

    void KeepColorVisible()
    {
        if (firstSquare != null)
        {
            firstSquare.ShowColor();
        }
        if (secondSquare != null)
        {
            secondSquare.ShowColor();
        }
    }

    /* Technologies, Unity. Unity - Scripting API: SceneManagement.SceneManager.activeSceneChanged. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SceneManagement.SceneManager-activeSceneChanged.html. Accessed 23 Feb. 2025.
     * This is where I used the Unity Manual for loading the next scene
     */
    void SwitchScenes()
    {

        Destroy(gridHolder);
        Debug.Log("Next Scene");
        SceneManager.LoadScene(nextScene);
    }

}
