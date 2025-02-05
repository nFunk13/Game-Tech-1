using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Ship : MonoBehaviour
{
    public GameObject explosionPrefab;

    public float Health, MaxHealth;

    public Enemy enemy;
    public int enemyDamage;

    [SerializeField] private HealthBarUI healthBar;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        enemy = FindObjectOfType<Enemy>();
        enemyDamage = Enemy.DamageDelt;
        Instantiate(explosionPrefab, transform.position, transform.rotation);
        if (collision.gameObject.tag == "Enemy")
        {
            SetHealth(-enemyDamage);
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
