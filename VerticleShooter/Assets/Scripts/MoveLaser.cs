using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveLaser : MonoBehaviour
{
    [SerializeField] float speed = 500f;
    [SerializeField] float laserLife = 6f, lifecount = 0f;
    // Start is called before the first frame update
    void Start()
    {
        GetComponent<Rigidbody2D>().AddForce(transform.up * speed);
    }

    // Update is called once per frame
    void Update()
    {
        CheckLife();
    }

    void CheckLife()
    {
        lifecount++;
        if (lifecount == laserLife)
        {
            Destroy(gameObject);
        }
    }
}
