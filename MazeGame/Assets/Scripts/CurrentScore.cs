using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/*
 * [Quick Tutorial] How to Access Variables from Another Script - Unity. Directed by 1Min Unity Tutorials, 2020. YouTube, https://www.youtube.com/watch?v=JJUnufMLUp0. Accessed 28 Jan. 2025
 * I used this video to figure out how to transfer data between scenes
 * 
 * How to Transfer Data Between Scenes in Unity (Simple). Directed by Max O’Didily, 2023. YouTube, https://www.youtube.com/watch?v=QG5i6DL7-to. Accessed 28 Jan. 2025.
 * I also used this source to learn how to transfer data when the scenes switch.
 */
public class CurrentScore : MonoBehaviour
{
    // public variable that stores the players current score
    // to be transfered between scenes
    public static int totalScore = 0;
}
