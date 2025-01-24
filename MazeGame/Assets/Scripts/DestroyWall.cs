using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyWall : MonoBehaviour
{
    void OnTriggerEnter2D(Collider2D collider)
    {
        WallDestruction();
    }

    public void WallDestruction()
    {
        Destroy(gameObject);
    }
}
