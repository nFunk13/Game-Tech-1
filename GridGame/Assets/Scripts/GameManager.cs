using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
//using UnityEditor.Sprites;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    /* Technologies, Unity. Unity - Scripting API: SceneManagement.SceneManager.activeSceneChanged. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SceneManagement.SceneManager-activeSceneChanged.html. Accessed 23 Feb. 2025.
     * I used the Unity Manual to remind myself what the header for managing scenes are (using UnityEngine.SceneManagement) and the LoadScene function.
     * 
     * How to Use TOUCH with the NEW Input System in Unity. Directed by samyam, 2022. YouTube, https://www.youtube.com/watch?v=4MOOitENQVg. Accessed 2 March 2025.
     * I used this video to get an understanding of the new input system for unity. I implemented some of the touch menchanics they used in there demostration
     * 
     * Let’s Create: A Sliding Puzzle Game in Unity. Directed by Firnox, 2022. YouTube, https://www.youtube.com/watch?v=IgBjJ-bexeo.
     * I used this video to learn how to get the the entirety of a a game object (square for this game) using RaycastHit2D and created an list of squares that
     * is iterated through once hit and compares it to the hit square and puts that square into the OnDown function.
     * 
     * I had Caleb, a Game Design tutor, help me with the new input system. He suggested I watch a video of a sliding puzzle game to learn how to get the
     * entirety of a square when touched.
     */

    [HideInInspector] public GameObject gridHolder;
    public Square squarePrefab;
    public float startX = 0, startY = 0;
    public int rows, cols;
    readonly float SPACER = 0.1f;

    public TextMeshProUGUI nameTF;
    public TextMeshProUGUI rowTF;
    public TextMeshProUGUI columnTF;

    /*public*/ Square firstSquare;
    /*public*/ Square secondSquare;
    /*public*/ Square thirdSquare;
    /*public*/ Square fourthSquare;
    /*public*/ Square fifthSquare;
    

    [SerializeField] Color firstColor;
    [SerializeField] Color secondColor;
    [SerializeField] Color thirdColor;
    [SerializeField] Color fourthColor;
    [SerializeField] Color fifthColor;

    public AudioSource source;
    public AudioClip matchSound;
    public AudioClip noMatchSound;

    public Timer timer;

    Square square;

    public RoundCounter roundCounter;

    [SerializeField] int numberOfSquares = 0;

    private static GameManager instance;

    [SerializeField] string nextScene;
    [SerializeField] string loseScene;

    private PlayerInput playerInput;
    private InputAction touchPositionAction;
    private InputAction mousePositionAction;

    private InputAction touchPressAction;
    private InputAction mousePressAction;

    [SerializeField] GameObject matchAnimation;
    [SerializeField] GameObject noMatchAnimation;

    //An array that holds colors for squares
    public Color[] squareColorsArray;

    public Square selectedSquare;

    //A list to randomize and assign colors 
    public List<Color> squareColorsList = new List<Color>();

    // A list for the squares to be stored in
    public List<Square> squareLocation;

    float X_POS_ANIMATION = -7.5f;
    float Y_POS_ANIMATION = 3.0f;

    // Lines 85 through 89, lines 100 through 108, and lines 126 through 129 were created based on the samyam's video on the new unity touch system
    private void Awake()
    {
        playerInput = GetComponent<PlayerInput>();
        touchPressAction = playerInput.actions["TouchPress"];
        touchPositionAction = playerInput.actions["TouchPosition"];
        mousePressAction = playerInput.actions["TouchPress"];
        mousePositionAction = playerInput.actions["TouchPosition"];
    }

    void Start()
    {
        //squareLocation = new List<Square>();
        InitGridHolder();
        ColorsArrayToList();
        BuildGrid();
        instance = this; //the key to creating a singleton
    }
    
    private void OnEnable()
    {
        touchPressAction.performed += TouchPressed;
        mousePressAction.performed += TouchPressed;
    }

    //lines 109 through 123 were created with the help of the vide from Firnox and his sliding puzzle game
    private void TouchPressed(InputAction.CallbackContext context)
    {
        float value = context.ReadValue<float>(); //Changes the value when the button is pressed
        Vector2 position = touchPositionAction.ReadValue<Vector2>(); // Takes the position of what is clicked
        if (value > 0) // Checks if the screen has been clicked or pressed
        {
            Vector3 testPos = Camera.main.ScreenToWorldPoint(position); // Creates a position in the worldview based on position
            testPos.z = 1;
            RaycastHit2D hit = Physics2D.Raycast(testPos, Vector3.zero); // Sets hit to equal that of where ever the screen has been clicked or touched
            Debug.Log(Camera.main.ScreenToWorldPoint(position));
            if (hit) // Checks if a square has been hit
            {
                for (int i = 0; i < squareLocation.Count; i++)
                {
                    if (squareLocation[i].transform == hit.transform)
                    {
                        OnDown(squareLocation[i]); // Calls OnDown based on the touched square
                        break;
                    }
                }
            }
        }
    }

    private void OnDisable()
    {
        touchPressAction.performed -= TouchPressed;
    }

    void InitGridHolder()
    {
        gridHolder = new GameObject();
        gridHolder.name = "Grid_Holder";
        float changeXValue = (cols / 2) - 2.5f;
        float changeYValue = (rows / 2f) - 0.5f;
        gridHolder.transform.position = new Vector2(startX - changeXValue, startY - changeYValue);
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
        squareLocation = new List<Square>();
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
                squareLocation.Add(square);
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
            else if (SceneManager.GetActiveScene().name == "MatchingGame_4x8")
            {
                squareColorsList.Add(color);
                squareColorsList.Add(color);
            }
            else if (SceneManager.GetActiveScene().name == "MatchingGame_5x8")
            {
                squareColorsList.Add(color);
                squareColorsList.Add(color);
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
        else if (SceneManager.GetActiveScene().name == "MatchingGame_4x8")
        {
            if (instance.thirdSquare != null)
            {
                instance.FourthTurn(square);
            }
            else
            {
                instance.ThirdTurn(square);
            }
        }
        else if (SceneManager.GetActiveScene().name == "MatchingGame_5x8")
        {
            if (instance.fourthSquare != null)
            {
                instance.FifthTurn(square);
            }
            else if (instance.thirdSquare != null)
            {
                instance.FourthTurn(square);
            }
            else
            {
                instance.ThirdTurn(square);
            }
        }
    }

    private void Update()
    {
        Vector2 position = touchPositionAction.ReadValue<Vector2>();
        Debug.Log(position);
        KeepColorVisible();
        CheckTimer();
    }

    // square is not equal to an object in the new system
    void FirstTurn(Square square = null)
    {
        instance.firstSquare = square;
        firstColor = square.hiddenColor; // Error occurs here
        square.ShowColor();
    }

    // square is not equal to an object in the new system
    void SecondTurn(Square square = null)
    {
        if (instance.secondSquare == null)
        {
            instance.secondSquare = square;
            secondColor = square.hiddenColor;
            square.ShowColor();
            if (firstSquare == instance.secondSquare)
            {
                instance.secondSquare = null;
                secondColor = Color.black;
            }
            if (SceneManager.GetActiveScene().name == "MatchingGame_4x4" || SceneManager.GetActiveScene().name == "MatchingGame_4X4" || SceneManager.GetActiveScene().name == "MatchingGame_Tutorial" || SceneManager.GetActiveScene().name == "MatchingGame_Tutorial_2" && instance.secondSquare != null)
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
            thirdColor = square.hiddenColor;
            square.ShowColor();
            if (secondSquare == instance.thirdSquare)
            {
                instance.thirdSquare = null;
                thirdColor = Color.black;
            }
            if (SceneManager.GetActiveScene().name == "MatchingGame_4x6" && instance.thirdSquare != null)
            {
                StartCoroutine(instance.CheckMatchThree(firstSquare, secondSquare, thirdSquare));
            }
        }
    }

    void FourthTurn(Square square = null)
    {
        if (instance.fourthSquare == null)
        {
            instance.fourthSquare = square;
            fourthColor = square.hiddenColor;
            square.ShowColor();
            if (thirdSquare == instance.fourthSquare)
            {
                instance.fourthSquare = null;
                fourthColor = Color.black;
            }
            if (SceneManager.GetActiveScene().name == "MatchingGame_4x8" && instance.fourthSquare != null)
            {
                StartCoroutine(instance.CheckMatchFour(firstSquare, secondSquare, thirdSquare, fourthSquare));
            }
        }
    }

    void FifthTurn(Square square = null)
    {
        if (instance.fifthSquare == null)
        {
            instance.fifthSquare = square;
            fifthColor = square.hiddenColor;
            square.ShowColor();
            if (fourthSquare == instance.fifthSquare)
            {
                instance.fifthSquare = null;
                fifthColor = Color.black;
            }
            if (SceneManager.GetActiveScene().name == "MatchingGame_5x8" && instance.fifthSquare != null)
            {
                StartCoroutine(instance.CheckMatchFive(firstSquare, secondSquare, thirdSquare, fourthSquare, fifthSquare));
            }
        }
    }

    void CreateCheckMark()
    {
        Vector2 position = new Vector2(X_POS_ANIMATION, Y_POS_ANIMATION);
        Instantiate(matchAnimation, position, Quaternion.identity);
    }

    void CreateXMark()
    {
        Vector2 position = new Vector2(X_POS_ANIMATION, Y_POS_ANIMATION);
        Instantiate(noMatchAnimation, position, Quaternion.identity);
    }

    IEnumerator CheckMatchTwo(Square firstSquare, Square secondSquare)
    {
        yield return new WaitForSeconds(1);
        Debug.Log("CheckMatch");
        if (firstColor == secondColor && firstSquare != secondSquare)
        {
            CreateCheckMark();
            PlayMatchSoundEffect();
            MatchTwo();
            Debug.Log("Match");
        }
        else
        {
            CreateXMark();
            PlayNoMatchSoundEffect();
            NoMatchTwo(firstSquare, secondSquare);
            Debug.Log("NoMatch");
        }
    }

    // Ethan, a game design tutor, helped me out here figure out why the squares were getting stuck on a certain color
    // I did not place an else statement after the second if statement, which was causing the problem
    // I have consolidated the if statement to one line, which means only one else statement, so now it works
    IEnumerator CheckMatchThree(Square firstSquare, Square secondSquare, Square thirdSquare)
    {
        yield return new WaitForSeconds(1);
        Debug.Log("CheckMatch");
        if (firstColor == secondColor && firstSquare != secondSquare && secondColor == thirdColor && secondSquare != thirdSquare)
        {
            CreateCheckMark();
            PlayMatchSoundEffect();
            MatchThree();
            Debug.Log("Match");
        }
        else
        {
            CreateXMark();
            PlayNoMatchSoundEffect();
            NoMatchThree(firstSquare, secondSquare, thirdSquare);
            Debug.Log("NoMatch");
        }
    }


    // Ethan, a game design tutor, helped me out here figure out why the squares were getting stuck on a certain color
    // I did not place an else statement after the second or third if statement, which was causing the problem
    // I have consolidated the if statement to one line, which means only one else statement, so now it works
    IEnumerator CheckMatchFour(Square firstSquare, Square secondSquare, Square thirdSquare, Square fourthSquare)
    {
        yield return new WaitForSeconds(1);
        Debug.Log("CheckMatch");
        if (firstColor == secondColor && firstSquare != secondSquare && secondColor == thirdColor && secondSquare != thirdSquare && thirdColor == fourthColor && thirdSquare != fourthSquare)
        {
            CreateCheckMark();
            PlayMatchSoundEffect();
            MatchFour();
            Debug.Log("Match");
        }
        else
        {
            CreateXMark();
            PlayNoMatchSoundEffect();
            NoMatchFour(firstSquare, secondSquare, thirdSquare, fourthSquare);
            Debug.Log("NoMatch");
        }
    }

    IEnumerator CheckMatchFive(Square firstSquare, Square secondSquare, Square thirdSquare, Square fourthSquare, Square fifthSquare)
    {
        yield return new WaitForSeconds(1);
        Debug.Log("CheckMatch");
        if (firstColor == secondColor && firstSquare != secondSquare && secondColor == thirdColor && secondSquare != thirdSquare && thirdColor == fourthColor && thirdSquare != fourthSquare && fourthColor == fifthColor && fourthSquare != fifthSquare)
        {
            CreateCheckMark();
            PlayMatchSoundEffect();
            MatchFive();
            Debug.Log("Match");
        }
        else
        {
            CreateXMark();
            PlayNoMatchSoundEffect();
            NoMatchFive(firstSquare, secondSquare, thirdSquare, fourthSquare, fifthSquare);
            Debug.Log("NoMatch");
        }
    }

    void MatchTwo()
    {
        //source.clip = matchSound;
        //source.Play();
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        instance.firstSquare = null;
        instance.secondSquare = null;
        firstColor = Color.black;
        secondColor = Color.black;
        numberOfSquares -= 2;
        if (SceneManager.GetActiveScene().name == "MatchingGame_Tutorial" || SceneManager.GetActiveScene().name == "MatchingGame_Tutorial_2" && numberOfSquares == 0)
        {
            SwitchScenes();
        }
        if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 != 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            ResetBoard();
        }
        else if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 == 0 && (roundCounter.roundNumber + 1) > 2)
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
        firstColor = Color.black;
        secondColor = Color.black;
    }

    void MatchThree()
    {
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        instance.thirdSquare.SetActive(false);
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        numberOfSquares -= 3;
        if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 != 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            ResetBoard();
        }
        else if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 == 0 && (roundCounter.roundNumber + 1) > 2)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            SwitchScenes();
        }
    }

    void NoMatchThree(Square firstSquare, Square secondSquare, Square thirdSquare)
    {
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        instance.firstSquare.ResetColor();
        instance.secondSquare.ResetColor();
        instance.thirdSquare.ResetColor();
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
    }

    void MatchFour()
    {
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        fourthColor = Color.black;
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        instance.thirdSquare.SetActive(false);
        instance.fourthSquare.SetActive(false);
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        instance.fourthSquare = null;
        numberOfSquares -= 4;
        if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 != 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            ResetBoard();
        }
        else if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 == 0 && (roundCounter.roundNumber + 1) > 2)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            SwitchScenes();
        }
    }

    void NoMatchFour(Square firstSquare, Square secondSquare, Square thirdSquare, Square fourthSquare)
    {
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        fourthColor = Color.black;
        instance.firstSquare.ResetColor();
        instance.secondSquare.ResetColor();
        instance.thirdSquare.ResetColor();
        instance.fourthSquare.ResetColor();
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        instance.fourthSquare = null;
    }

    void MatchFive()
    {
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        fourthColor = Color.black;
        fifthColor = Color.black;
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        instance.thirdSquare.SetActive(false);
        instance.fourthSquare.SetActive(false);
        instance.fifthSquare.SetActive(false);
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        instance.fourthSquare = null;
        instance.fifthSquare = null;
        numberOfSquares -= 5;
        if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 != 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            ResetBoard();
        }
        else if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 == 0 && (roundCounter.roundNumber + 1) > 2)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;
            SwitchScenes();
        }
    }

    void NoMatchFive(Square firstSquare, Square secondSquare, Square thirdSquare, Square fourthSquare, Square fifthSquare)
    {
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        fourthColor = Color.black;
        fifthColor = Color.black;
        instance.firstSquare.ResetColor();
        instance.secondSquare.ResetColor();
        instance.thirdSquare.ResetColor();
        instance.fourthSquare.ResetColor();
        instance.fifthSquare.ResetColor();
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        instance.fourthSquare = null;
        instance.fifthSquare = null;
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
        if (thirdSquare != null)
        {
            thirdSquare.ShowColor();
        }
        if (fourthSquare != null)
        {
            fourthSquare.ShowColor();
        }
        if (fifthSquare != null)
        {
            fifthSquare.ShowColor();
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

    void CheckTimer()
    {
        if (timer.remainingTime <= 0)
        {
            SceneManager.LoadScene(loseScene);
        }
    }

    void PlayMatchSoundEffect()
    {
        source.clip = matchSound;
        source.Play();
    }

    void PlayNoMatchSoundEffect()
    {
        source.clip = noMatchSound;
        source.Play();
    }

}
