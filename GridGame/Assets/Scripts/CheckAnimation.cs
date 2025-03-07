using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CheckAnimation : MonoBehaviour
{
    public void Remove() // Function that removes the animation once it ends
    {
        Destroy(gameObject); // Destroys the animation once it finishes
    }
}
