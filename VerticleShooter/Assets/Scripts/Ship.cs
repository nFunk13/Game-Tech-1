using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ship : MonoBehaviour
{
    [SerializeField]
    private HealthBarUI healthBar;
    public GameObject explosionPrefab;

    int damage = 1;

    void Start()
    {
        healthBar.setMaxHealth(MaxHealth());
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(explosionPrefab, transform.position, transform.rotation);
        GameManager.singleton.UpdateHealth(damage);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
