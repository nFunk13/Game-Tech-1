using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FireLaser : MonoBehaviour
{
    [SerializeField] GameObject laserPrefab; // Initalizing a variable for the laser prefab
    Transform laserSpawn; // allowing the script to access where the laser spawns


    // Start is called before the first frame update
    void Start()
    {
        laserSpawn = transform.Find("LaserSpawn"); // Finds where the laser spawns
    }

    // Update is called once per frame
    void Update()
    {
        CheckInput(); // Calls the CheckInput function
    }

    void CheckInput()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Fire(); // If space bar is pressed, call the Fire() function
        }
    }

    void Fire()
    {
        // Creates a laser from the laserPrefab where the laserSpawn is loacted
        GameObject laser = Instantiate(laserPrefab, laserSpawn.position, laserSpawn.rotation) as GameObject;
    }
}
