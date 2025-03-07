using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
//using UnityEditor.Sprites;
using Unity.Collections.LowLevel.Unsafe;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using Unity.VisualScripting;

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

    [HideInInspector] public GameObject gridHolder; // Creates a GameObject that holds the squares
    public Square squarePrefab; // Creates a Square object that holds the square prefab
    public float startX = 0, startY = 0; // Creating the start position for the grid holder
    public int rows, cols; // initalizing rows and columns as floats
    readonly float SPACER = 0.1f; // setting a spacer between each square to 0.1

    // creating text meshes for the name row and column for the UI
    public TextMeshProUGUI nameTF;
    public TextMeshProUGUI rowTF;
    public TextMeshProUGUI columnTF;

    //Creating a square objects for the different squares that is used to check what square has been clicked
    Square firstSquare;
    Square secondSquare;
    Square thirdSquare;
    Square fourthSquare;
    Square fifthSquare;
    
    // Creating color variables that store the hidden color of the selected square
    [SerializeField] Color firstColor;
    [SerializeField] Color secondColor;
    [SerializeField] Color thirdColor;
    [SerializeField] Color fourthColor;
    [SerializeField] Color fifthColor;

    // Creating Audio Source and clips that stores sound effects to be played
    public AudioSource source;
    public AudioClip matchSound;
    public AudioClip noMatchSound;

    public Timer timer; // Creating a Timer variable that allows access to the Timer script

    Square square; // Creating a Square variable that allows access to the Square script

    public RoundCounter roundCounter; // Creating a RoundCounter variable that allows access to the RoundCounter script

    [SerializeField] int numberOfSquares = 0; // A int variable that will count the number of squares created

    private static GameManager instance; // creating an instance of GameManager

    // Creating fields that lead to the next scene or the lose scene
    [SerializeField] string nextScene;
    [SerializeField] string loseScene;

    // Creating variables for the new input system
    private PlayerInput playerInput;
    private InputAction touchPositionAction;
    private InputAction mousePositionAction;

    private InputAction touchPressAction;
    private InputAction mousePressAction;

    // Creating a field for the match and no match animations
    [SerializeField] GameObject matchAnimation;
    [SerializeField] GameObject noMatchAnimation;

    //An array that holds colors for squares
    public Color[] squareColorsArray;

    public Square selectedSquare;

    //A list to randomize and assign colors 
    public List<Color> squareColorsList = new List<Color>();

    // A list for the squares to be stored in
    public List<Square> squareLocation;

    // constant variables that sets the x and y position for the animations
    float X_POS_ANIMATION = -7.5f;
    float Y_POS_ANIMATION = 3.0f;

    // Awake, OnEnable, TouchPressed, and OnDisabled were created based on the samyam's video on the new unity touch system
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
        InitGridHolder(); // Calls InitGridHolder function
        ColorsArrayToList(); // Calls ColorsArrayToList function
        BuildGrid(); // Calls BuildGrid function
        instance = this; //the key to creating a singleton
    }
    
    private void OnEnable()
    {
        touchPressAction.performed += TouchPressed; // Adding touchPressed to touchPressAction when the action is performed
        mousePressAction.performed += TouchPressed; // Adding touchPressed to MousePressAction when the action is performed
    }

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
        touchPressAction.performed -= TouchPressed; // Removing TouchPressed from touchPressedAction once the action finishes
        mousePressAction.performed -= TouchPressed; // Removing TouchPressed from mousehPressedAction once the action finishes
    }

    void InitGridHolder()
    {
        gridHolder = new GameObject(); // Creates a new game object
        gridHolder.name = "Grid_Holder"; // setst he name of the new game object to Grid_Holder
        float changeXValue = (cols / 2) - 2.5f; // Changes the x value from the starting x position
        float changeYValue = (rows / 2f) - 0.5f; // Changes the y value from the starting y position
        gridHolder.transform.position = new Vector2(startX - changeXValue, startY - changeYValue); // Centers the grid on the screen depending on the number of rows and columns
    }

    public static void UpdateUI(Square square = null)
    {
        if (square == null)
        {
            instance.nameTF.text = "---"; // Changes the name text to --- if no square is selected
            instance.rowTF.text = "---"; // Changes the row text to --- if no square is selected
            instance.columnTF.text = "---"; // Changes the row text to --- if no square is selected
            return;
        }

        instance.nameTF.text = square.name; // sets the name of the square to the name of the square
        instance.rowTF.text = square.gridPosition.x.ToString(); // sets the name of the row to the x position of the square
        instance.columnTF.text = square.gridPosition.y.ToString(); // sets the name of the row to the y position of the square
    }

    void BuildGrid()
    {
        squareLocation = new List<Square>(); // Creates a new list to store the squares in
        for (int i = 0; i < rows; i++)
        {
            for (int j = 0; j < cols; j++)
            {
                Square square = Instantiate(squarePrefab, gridHolder.transform); // creates a square based on the squarePrefab in the grid
                Vector2 newPos = new Vector2(j + (SPACER * j), i + (SPACER * i)); // Spaces out the squares from eachother
                square.transform.localPosition = newPos; // move the square to the new position
                square.name = "Square_" + i + "_" + j; // creates the squares name to Square_[row value]_[column value]
                square.gridPosition = new Vector2Int(i, j); // creates a new vector2 for the grid position
                square.hiddenColor = GetRandomColor(); // sets the square's hidden color to a random hidden color from the color list
                numberOfSquares++; // increases the numberOfSquares by 1
                squareLocation.Add(square); // adds the square to the squareLocatoin list
            }
        }
    }

    // Define colors in the squareColorsArray in the Unity Editor under GameManager
    void ColorsArrayToList()
    {
        foreach (Color color in squareColorsArray)
        {
            squareColorsList.Add(color); // Adds each color once to the list
            squareColorsList.Add(color); // Adds each color once to the list
            if (SceneManager.GetActiveScene().name == "MatchingGame_4x6") // Checks the active scene to see if another set of colors needs to be added
            {
                squareColorsList.Add(color); // Adds each color once to the list
            }
            else if (SceneManager.GetActiveScene().name == "MatchingGame_4x8") // Checks the active scene to see if two sets of colors needs to be added
            {
                squareColorsList.Add(color); // Adds each color once to the list
                squareColorsList.Add(color); // Adds each color once to the list
            }
            else if (SceneManager.GetActiveScene().name == "MatchingGame_5x8") // Checks the active scene to see if three sets of colors needs to be added
            {
                squareColorsList.Add(color); // Adds each color once to the list
                squareColorsList.Add(color); // Adds each color once to the list
                squareColorsList.Add(color); // Adds each color once to the list
            }
        }
    }

    public Color GetRandomColor()
    {
        int rNum = Random.Range(0, squareColorsList.Count); // Gets a random number based on the number of squares in the list
        Color color = squareColorsList[rNum]; // gets the color of the square based on the selected number
        squareColorsList.RemoveAt(rNum); // removes the squares color from the squares color list
        return color; // returns the color
    }

    public static void OnDown(Square square = null)
    {
        if (instance.firstSquare == null) // checks if the first square is null
        {
            instance.FirstTurn(square); // calls the first turn function based on square
        }
        else if (instance.secondSquare == null) // checks if the second square is null
        {
            instance.SecondTurn(square); // calls the second turn function based on square
        }
        else if (instance.thirdSquare == null && SceneManager.GetActiveScene().name == "MatchingGame_4x6") // Checks if the third square is null and if the active scene is correct
        {
            instance.ThirdTurn(square); // calls the third turn function based on square
        }
        else if (SceneManager.GetActiveScene().name == "MatchingGame_4x8") // Checks if the active scene is correct
        {
            if (instance.thirdSquare != null) // checks if the third square has been filled
            {
                instance.FourthTurn(square); // calls the fourth turn function based on square
            }
            else // otherwise, third turn is called
            {
                instance.ThirdTurn(square); // calls the third turn function based on square
            }
        }
        else if (SceneManager.GetActiveScene().name == "MatchingGame_5x8") // Checks if the active scene is correct
        {
            if (instance.fourthSquare != null) // checks if the fourth square has been filled
            {
                instance.FifthTurn(square); // calls the fifth turn function based on square
            }
            else if (instance.thirdSquare != null) // checks if the third square has been filled
            {
                instance.FourthTurn(square);// calls the fourth turn function based on square
            }
            else // Otherwise, the thrid turn is called
            {
                instance.ThirdTurn(square); // calls the third turn function based on square
            }
        }
    }

    private void Update()
    {
        Vector2 position = touchPositionAction.ReadValue<Vector2>(); // updates the position value based on the where the screen is clicked/touched
        Debug.Log(position); // Debugs the position of the touch
        KeepColorVisible(); // Keeps the color visible of the color
        CheckTimer(); // calls the CheckTimer function
    }

    // square is not equal to an object in the new system
    void FirstTurn(Square square = null)
    {
        instance.firstSquare = square; // firstSquare is set to the selected square
        firstColor = square.hiddenColor; // firstColor is set to the square's hidden color
        square.ShowColor(); // The hidden color is revealed
    }

    // square is not equal to an object in the new system
    void SecondTurn(Square square = null)
    {
        if (instance.secondSquare == null) // Checks if second square has nothing stored in it
        {
            instance.secondSquare = square; // secondSquare is set to the selected square
            secondColor = square.hiddenColor; // secondColor is set to the square's hidden color
            square.ShowColor(); // shows the hidden color
            if (firstSquare == instance.secondSquare) // checks if the first and second square are the same
            {
                // resets the secondSquare value and the color of secondColor
                instance.secondSquare = null;
                secondColor = Color.black;
            }
            // Checks if the scene is correct and that the second square is has a square stored in it
            if (SceneManager.GetActiveScene().name == "MatchingGame_4x4" || SceneManager.GetActiveScene().name == "MatchingGame_4X4" || SceneManager.GetActiveScene().name == "MatchingGame_Tutorial" || SceneManager.GetActiveScene().name == "MatchingGame_Tutorial_2" && instance.secondSquare != null)
            {
                StartCoroutine(instance.CheckMatchTwo(firstSquare, secondSquare)); // Calls CheckMatchTwo function
            }
        }
    }

    void ThirdTurn(Square square = null)
    {
        if (instance.thirdSquare == null) // Checks if the third square has nothing stored in it
        {
            instance.thirdSquare = square; // thridSquare is set to the selected square
            thirdColor = square.hiddenColor; // thirdColor is set to the square's hidden color
            square.ShowColor(); // shows the hidden color
            if (secondSquare == instance.thirdSquare) // Checks if the secondSquare equals the thirdSquare
            {
                // resets the thirdSquare value and the hidden color
                instance.thirdSquare = null;
                thirdColor = Color.black;
            }
            // Checks if the scene is correct and that thirdSquare has a square stored in it
            if (SceneManager.GetActiveScene().name == "MatchingGame_4x6" && instance.thirdSquare != null)
            {
                StartCoroutine(instance.CheckMatchThree(firstSquare, secondSquare, thirdSquare)); // Calls CheckMatchThree function
            }
        }
    }

    void FourthTurn(Square square = null)
    {
        if (instance.fourthSquare == null) // Checks if the fourth square hasn othing stored in it
        {
            instance.fourthSquare = square; // fourthSquare is set to the selected square
            fourthColor = square.hiddenColor; // fourthSquare is set to the squares hidden color
            square.ShowColor(); // shows the hidden color
            if (thirdSquare == instance.fourthSquare) // checks if the third square is equal to the fourth square
            {
                // resets the fourthSquare and fourthColor
                instance.fourthSquare = null;
                fourthColor = Color.black;
            }
            // Checks if the scene is correct scene and that fourthSquare has a square stored in it
            if (SceneManager.GetActiveScene().name == "MatchingGame_4x8" && instance.fourthSquare != null)
            {
                StartCoroutine(instance.CheckMatchFour(firstSquare, secondSquare, thirdSquare, fourthSquare)); // calls the CheckMatchFour Function
            }
        }
    }

    void FifthTurn(Square square = null)
    {
        if (instance.fifthSquare == null) // Checks if the fifth square has nothing stored in it
        {
            instance.fifthSquare = square; // fifthSquare is set to the selected square
            fifthColor = square.hiddenColor; // fourthSquare is set to the squares hidden color
            square.ShowColor(); // shows the hidden color
            if (fourthSquare == instance.fifthSquare) // checks if the fourth square is the same as the fifth square
            {
                //resets fifthSquare and fifthColor
                instance.fifthSquare = null;
                fifthColor = Color.black;
            }
            // Checks if the scenes is the correct scene and that fifth color has a square in it
            if (SceneManager.GetActiveScene().name == "MatchingGame_5x8" && instance.fifthSquare != null)
            {
                StartCoroutine(instance.CheckMatchFive(firstSquare, secondSquare, thirdSquare, fourthSquare, fifthSquare)); // Calls the CheckMatchFive function
            }
        }
    }

    void CreateCheckMark()
    {
        Vector2 position = new Vector2(X_POS_ANIMATION, Y_POS_ANIMATION); // sets the position of the check mark animation
        Instantiate(matchAnimation, position, Quaternion.identity); // creates the checkmark animation
        MatchTwo(); // Calls match 2
    }

    void CreateXMark()
    {
        Vector2 position = new Vector2(X_POS_ANIMATION, Y_POS_ANIMATION); // sets the position of the x mark animation
        Instantiate(noMatchAnimation, position, Quaternion.identity); // creates the x mark animation
        PlayNoMatchSoundEffect(); // Calls PlayNoMatchSoundEffect function
    }

    IEnumerator CheckMatchTwo(Square firstSquare, Square secondSquare)
    {
        yield return new WaitForSeconds(1);
        Debug.Log("CheckMatch");
        // Checks if first color equals second color and  the squares are not the same square
        if (firstColor == secondColor && firstSquare != secondSquare)
        {
            CreateCheckMark(); // Calls CreateCheckMark function
            PlayMatchSoundEffect(); // Calls PlayMatchSoundEffect
            Debug.Log("Match");
        }
        else
        {
            CreateXMark(); // Calls CreateXMark function
            NoMatchTwo(firstSquare, secondSquare); // Calls NoMatchTwo function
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
        // Checks if all the colors are the same and the squares selected are all different squares
        if (firstColor == secondColor && firstSquare != secondSquare && secondColor == thirdColor && secondSquare != thirdSquare)
        {
            CreateCheckMark(); // Calls CreateCheckMark function
            MatchThree();  // Call MatchThree function
            Debug.Log("Match");
        }
        else
        {
            CreateXMark(); // Calls CreateXMark function
            NoMatchThree(firstSquare, secondSquare, thirdSquare); // Calls NoMatchThree function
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
        // Checks if all hidden colors are the same and if all the selected squares are different squares
        if (firstColor == secondColor && firstSquare != secondSquare && secondColor == thirdColor && secondSquare != thirdSquare && thirdColor == fourthColor && thirdSquare != fourthSquare)
        {
            CreateCheckMark(); // Calls CreateCheckMark function
            MatchFour(); // Calls MatchFour function
            Debug.Log("Match");
        }
        else
        {
            CreateXMark(); // Calls CreateXMark function
            NoMatchFour(firstSquare, secondSquare, thirdSquare, fourthSquare); // Calls NoMatchFour function
            Debug.Log("NoMatch");
        }
    }

    IEnumerator CheckMatchFive(Square firstSquare, Square secondSquare, Square thirdSquare, Square fourthSquare, Square fifthSquare)
    {
        yield return new WaitForSeconds(1);
        Debug.Log("CheckMatch");
        // Checks if all the hidden colors are the same and if all the selected squares are different squares
        if (firstColor == secondColor && firstSquare != secondSquare && secondColor == thirdColor && secondSquare != thirdSquare && thirdColor == fourthColor && thirdSquare != fourthSquare && fourthColor == fifthColor && fourthSquare != fifthSquare)
        {
            CreateCheckMark(); // Calls the CreateCheckMark function
            MatchFive(); // Calls MatchFive function
            Debug.Log("Match");
        }
        else
        {
            CreateXMark(); // Calls CreateXMark function
            NoMatchFive(firstSquare, secondSquare, thirdSquare, fourthSquare, fifthSquare); // Calls NoMatchFive function
            Debug.Log("NoMatch");
        }
    }

    void MatchTwo()
    {
        // sets the squares to be inactive
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        // sets the instances of the squares to be null
        instance.firstSquare = null;
        instance.secondSquare = null;
        // sets the two checked colors to be black
        firstColor = Color.black;
        secondColor = Color.black;
        numberOfSquares -= 2; // Decreases numberOfSquares by 2
        // Checks if the active scene is the right one and if the numberOfSquares equals zero
        if (SceneManager.GetActiveScene().name == "MatchingGame_Tutorial" || SceneManager.GetActiveScene().name == "MatchingGame_Tutorial_2" && numberOfSquares == 0)
        {
            SwitchScenes(); // Calls SwitchScenes
        }
        if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 != 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1; // Increases round counter
            ResetBoard(); // Calls ResetBoard function
        }
        else if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 == 0 && (roundCounter.roundNumber + 1) > 2)
        {
            //roundCounter.roundNumber = roundCounter.roundNumber + 1;
            SwitchScenes(); // Calls SwitchScene function
        }
    }

    void NoMatchTwo(Square firstSquare, Square secondSquare)
    {
        // Resets the color of the first two squares
        instance.firstSquare.ResetColor();
        instance.secondSquare.ResetColor();
        // Sets the instances of the first two squares to null
        instance.firstSquare = null;
        instance.secondSquare = null;
        // resets the first and second color to black
        firstColor = Color.black;
        secondColor = Color.black;
    }

    void MatchThree()
    {
        // sets the color that is check to be black
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        // Sets the instance squares to be inactive
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        instance.thirdSquare.SetActive(false);
        // Sets the instance squares to be null
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        numberOfSquares -= 3; // Decreases numberOfSquares by 3
        if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 != 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;  // Increases round counter
            ResetBoard(); // Calls ResetBoard function
        }
        else if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 == 0 && (roundCounter.roundNumber + 1) > 2)
        {
            //roundCounter.roundNumber = roundCounter.roundNumber + 1;
            SwitchScenes(); // Calls SwitchScene function
        }
    }

    void NoMatchThree(Square firstSquare, Square secondSquare, Square thirdSquare)
    {
        // sets the color that is check to be black
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        // Resets the instance squares's color to the original color
        instance.firstSquare.ResetColor();
        instance.secondSquare.ResetColor();
        instance.thirdSquare.ResetColor();
        // Sets the instance squares to be null
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
    }

    void MatchFour()
    {
        // sets the color that is check to be black
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        fourthColor = Color.black;
        // Sets the instance squares to be inactive
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        instance.thirdSquare.SetActive(false);
        instance.fourthSquare.SetActive(false);
        // Sets the instance squares to be null
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        instance.fourthSquare = null;
        numberOfSquares -= 4; // Decreases numberOfSquares by 3
        if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 != 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;  // Increases round counter
            ResetBoard(); // Calls ResetBoard function
        }
        else if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 == 0 && (roundCounter.roundNumber + 1) > 2)
        {
            //roundCounter.roundNumber = roundCounter.roundNumber + 1;
            SwitchScenes(); // Calls SwitchScene function
        }
    }

    void NoMatchFour(Square firstSquare, Square secondSquare, Square thirdSquare, Square fourthSquare)
    {
        // sets the color that is check to be black
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        fourthColor = Color.black;
        // Resets the instance squares's color to the original color
        instance.firstSquare.ResetColor();
        instance.secondSquare.ResetColor();
        instance.thirdSquare.ResetColor();
        instance.fourthSquare.ResetColor();
        // Sets the instance squares to be null
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        instance.fourthSquare = null;
    }

    void MatchFive()
    {
        // sets the color that is check to be black
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        fourthColor = Color.black;
        fifthColor = Color.black;
        // Sets the instance squares to be inactive
        instance.firstSquare.SetActive(false);
        instance.secondSquare.SetActive(false);
        instance.thirdSquare.SetActive(false);
        instance.fourthSquare.SetActive(false);
        instance.fifthSquare.SetActive(false);
        // Sets the instance squares to be null
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        instance.fourthSquare = null;
        instance.fifthSquare = null;
        numberOfSquares -= 5; // Decreases numberOfSquares by 3
        if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 != 0)
        {
            roundCounter.roundNumber = roundCounter.roundNumber + 1;  // Increases round counter
            ResetBoard(); // Calls ResetBoard function
        }
        else if (numberOfSquares == 0 && (roundCounter.roundNumber + 1) % 3 == 0 && (roundCounter.roundNumber + 1) > 2)
        {
            //roundCounter.roundNumber = roundCounter.roundNumber + 1;
            SwitchScenes(); // Calls SwitchScene function
        }
    }

    void NoMatchFive(Square firstSquare, Square secondSquare, Square thirdSquare, Square fourthSquare, Square fifthSquare)
    {
        // sets the color that is check to be black
        firstColor = Color.black;
        secondColor = Color.black;
        thirdColor = Color.black;
        fourthColor = Color.black;
        fifthColor = Color.black;
        // Resets the instance squares's color to the original color
        instance.firstSquare.ResetColor();
        instance.secondSquare.ResetColor();
        instance.thirdSquare.ResetColor();
        instance.fourthSquare.ResetColor();
        instance.fifthSquare.ResetColor();
        // Sets the instance squares to be null
        instance.firstSquare = null;
        instance.secondSquare = null;
        instance.thirdSquare = null;
        instance.fourthSquare = null;
        instance.fifthSquare = null;
    }

    void ResetBoard()
    {
        if (numberOfSquares == 0) // Checks if the number of squares is zero
        {
            ResetTimer(); // Calls ResetTimer function
            Destroy(gridHolder); // Destroys gridHolder
            InitGridHolder(); // Calls InitGridHolder
            ColorsArrayToList(); // Calls ColorsArrayToList
            BuildGrid(); // Calls BuildGrid
        }
    }

    void ResetTimer()
    {
        if (roundCounter.roundNumber % 3 == 0)
        {
            timer.remainingTime = timer.timeLimitOne; // Sets the time limit to the first time limit
        }
        else if (roundCounter.roundNumber % 3 == 1)
        {
            timer.remainingTime = timer.timeLimitTwo; // Sets the time limit to the second time limit
        }
        else if (roundCounter.roundNumber % 3 == 2) 
        {
            timer.remainingTime = timer.timeLimitThree; // Sets the time limit to the third time limit
        }
    }

    void KeepColorVisible()
    {
        if (firstSquare != null) // Checks if the firstSquare is holding a square
        {
            firstSquare.ShowColor(); // Shows the hidden color of the firstSquare
        }
        if (secondSquare != null) // Checks if the secondSquare is holding a square
        {
            secondSquare.ShowColor(); // Shows the hidden color of the secondSquare
        }
        if (thirdSquare != null) // Checks if the thirdSquare is holding a square
        {
            thirdSquare.ShowColor(); // Shows the hidden color of the thirdSquare
        }
        if (fourthSquare != null) // Checks if the fourthSquare is holding a square
        {
            fourthSquare.ShowColor(); // Shows the hidden color of the fourthSquare
        }
        if (fifthSquare != null) // Checks if the fifthSquare is holding a square
        {
            fifthSquare.ShowColor(); // Shows the hidden color of the fifthSquare
        }
    }

    /* Technologies, Unity. Unity - Scripting API: SceneManagement.SceneManager.activeSceneChanged. https://docs.unity3d.com/6000.0/Documentation/ScriptReference/SceneManagement.SceneManager-activeSceneChanged.html. Accessed 23 Feb. 2025.
     * This is where I used the Unity Manual for loading the next scene
     */
    void SwitchScenes()
    {
        Destroy(gridHolder); // Destroys gridHolder
        Debug.Log("Next Scene");
        SceneManager.LoadScene(nextScene); // Switches to the next scene
    }

    void CheckTimer()
    {
        if (timer.remainingTime <= 0) // Checks if the timer is less than or equal to zero
        {
            SceneManager.LoadScene(loseScene); // Changes to the lose scene
        }
    }

    void PlayMatchSoundEffect()
    {
        source.clip = matchSound; // changes source clip to the match sound effect
        source.Play(); // plays the match sound effect
    }

    void PlayNoMatchSoundEffect()
    {
        source.clip = noMatchSound; // Switches source clip to the noMatch sound effect
        source.Play(); // Plays the no match sound effect
    }

}
