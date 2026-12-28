using UnityEngine;

// Enemy that explodes on contact: damages what it touches, then dies
public class Exploder : MonoBehaviour
{
    // This enemy's health, damage and death logic
    private BaseEnemy enemyScript;

    // Finds the enemy script on the same object
    void Start()
    {
        enemyScript = GetComponent<BaseEnemy>();
    }

    // Takes damage when hit by the player's attack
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
            enemyScript.Die();
        }
        else if (collision.gameObject.CompareTag("Reactor") || collision.gameObject.CompareTag("Building"))
        {
            // Only built buildings can be damaged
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
            enemyScript.Die();
        }
    }
}
