using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Exploder : MonoBehaviour
{
    private BaseEnemy enemyScript;

    // Start is called before the first frame update
    void Start()
    {
        enemyScript = GetComponent<BaseEnemy>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("PlayerAttack"))
        {
            enemyScript.TakeDamage(collision.gameObject.GetComponent<CircleAttack>().damageValue);
        }

    }
    // Explodes on the first thing it touches: damages it, then dies
    private void OnCollisionEnter2D(Collision2D collision)
    {
        // Already exploded this frame: don't damage a second thing
        if (enemyScript.IsDead) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<PlayerInfo>().TakeDamage(enemyScript.Damage);
            
            print($"Touched:{collision.gameObject.name}");

            enemyScript.Die();

        }
        else if (collision.gameObject.CompareTag("Reactor") || collision.gameObject.CompareTag("Building"))
        {
            Building buildingTouched = collision.gameObject.GetComponent<Building>();
            if (buildingTouched.IsBuilt)
            {
                buildingTouched.TakeDamage(enemyScript.Damage);
                enemyScript.Die();
            }

        }
        else if (collision.gameObject.CompareTag("Shield"))
        {
            collision.gameObject.GetComponent<Shield>().TakeDamage(enemyScript.Damage);
            print($"Touched:{collision.gameObject.name}");
            enemyScript.Die();
        }
        
    }
}
