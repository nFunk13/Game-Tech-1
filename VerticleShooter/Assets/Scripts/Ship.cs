using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Ship : MonoBehaviour
{
    public GameObject explosionPrefab;

    public float health, maxHealth, healAmount;

    [SerializeField] string nextScene;

    public int enemyDamage;

    [SerializeField] private HealthBarUI healthBar;

    [SerializeField] private GameManager gameManager;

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

        if (collision.gameObject.tag == "Damage_Capsule")
        {
            GameManager.playerDamage += 1;
            Debug.Log(GameManager.playerDamage);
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

    void CheckDeath()
    {
        if (health <= 0)
        {
            SceneManager.LoadScene(nextScene);
        }
    }
}
