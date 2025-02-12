using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyTrigger : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Enemy")
        {
            collision.gameObject.GetComponent<Enemy>().Respawn();
        }
        if (collision.gameObject.tag == "Heal_Capsule" || collision.gameObject.tag == "Max_Health_Capsule" || collision.gameObject.tag == "Damage_Capsule")
        {
            Destroy(collision.gameObject);
        }
    }
}
