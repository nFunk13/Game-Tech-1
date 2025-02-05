using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Ship : MonoBehaviour
{
    public GameObject explosionPrefab;

    public float Health, MaxHealth;

    [SerializeField] private HealthBarUI healthBar;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(explosionPrefab, transform.position, transform.rotation);
        if (collision.gameObject.tag == "Enemy")
        {
            SetHealth(gameObject.GetComponent<Enemy>().);
        }
    }

    private void Start()
    {
        healthBar.SetMaxHealth(MaxHealth);
    }

    void Update()
    {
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
