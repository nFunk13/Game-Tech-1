using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Explosion : MonoBehaviour
{
    public void Remove()
    {
        Destroy(gameObject); // Destroys the explosion in the game once the animation concludes
    }
}
