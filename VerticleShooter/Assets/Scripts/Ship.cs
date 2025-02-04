using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ship : MonoBehaviour
{
    public GameObject explosionPrefab;
    
    
    public float Health, MaxHealth;

    [SerializeField]
    private HealthBarUI healthBar;

    int damage = 1;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(explosionPrefab, transform.position, transform.rotation);
        GameManager.singleton.UpdateHealth(damage);
    }

    // Start is called before the first frame update
    void Start()
    {
        healthBar.SetMaxHealth(MaxHealth);
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown("g"))
        {
            SetHealth(-1f);
        }
        if (Input.GetKeyDown("h"))
        {
            SetHealth(1f);
        }

    }

    public void SetHealth(float healthChange)
    {
        Health += healthChange;
        Health = Mathf.Clamp(Health, 0, MaxHealth);
        healthBar.SetHealth(Health);
    }
}
