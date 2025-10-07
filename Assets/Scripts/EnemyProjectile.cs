using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    // How fast the projectile moves
    public float speed = 8f;

    // Damage dealt to enemy
    public int damage = 10;

    // Lifetime in seconds before auto-destroy
    public float lifetime = 5f;

    // Stored movement direction
    private Vector3 moveDirection;

    // Called by the weapon when the projectile is spawned
    public void SetTarget(Vector3 targetPosition)
    {
        // Calculate normalized direction vector from this projectile to target position
        moveDirection = (targetPosition - transform.position).normalized;

        // Rotate the projectile sprite to face the direction it will travel
        float angle = Mathf.Atan2(moveDirection.y, moveDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);

        // Ensure the projectile gets destroyed even if it doesn’t hit anything
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        // Move in stored direction every frame
        transform.position += moveDirection * speed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {

        // Try to get an EnemyHealth component from what we hit
        PlayerInfo player = other.GetComponent<PlayerInfo>();

        

        // If it’s an enemy, apply damage and destroy projectile
        if (player != null)
        {
            player.TakeDamage(damage);
            Destroy(gameObject);
        }
        else if (other.GetComponent<Building>())
        {
            Building buildingHit = other.GetComponent<Building>();
            if (buildingHit.IsBuilt)
            {
                buildingHit.TakeDamage(damage);
                Destroy(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
        else if(other.GetComponent<Shield>())
        {
            Shield shieldHit = other.GetComponent<Shield>();

            shieldHit.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}
