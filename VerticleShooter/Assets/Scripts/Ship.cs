using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Ship : MonoBehaviour
{
    public GameObject explosionPrefab;

    public float health, maxHealth, healAmount;

    public int enemyDamage;

    [SerializeField] private HealthBarUI healthBar;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        enemyDamage = GameManager.enemyDamage;
        Instantiate(explosionPrefab, transform.position, transform.rotation);
        if (collision.gameObject.tag == "Enemy")
        {
            SetHealth(-enemyDamage);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Heal_Capsule")
        {
            Debug.Log("Heal Capsule Collected");
            SetHealth(healAmount);

            healthBar.Health = health;
        }

        if (collision.gameObject.tag == "Max_Health_Capsule")
        {
            maxHealth += 1;
            healthBar.MaxHealth = maxHealth;
            SetHealth(healAmount);
            healthBar.Health = health;
        }
    }

    private void Start()
    {
        healthBar.SetMaxHealth(maxHealth);
    }


    public void SetHealth(float healthChange)
    {
        health += healthChange;
        health = Mathf.Clamp(health, 0, maxHealth);
        healthBar.SetHealth(health);
    }
}
