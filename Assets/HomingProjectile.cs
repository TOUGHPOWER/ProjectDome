using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HomingProjectile : MonoBehaviour
{
    [field:SerializeField] public float Speed {get;private set;}
    [field: SerializeField] public int Damage { get; private set; }

    private Transform target;

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject); // no target, remove projectile
            return;
        }

        // Move towards target
        Vector3 direction = (target.position - transform.position).normalized;
        transform.position += direction * Speed * Time.deltaTime;

        // Optional: face the target
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.transform == target)
        {
            BaseEnemy enemy = other.GetComponent<BaseEnemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(Damage);
            }
            Destroy(gameObject); // destroy projectile on hit
        }
    }
}
