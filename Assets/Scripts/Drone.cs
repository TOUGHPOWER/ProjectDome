using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Drone : MonoBehaviour
{
    private DroneSounds droneSounds;

    [field: SerializeField] public float AttackRange { get; private set; }

    [field: SerializeField] public float FireRate { get; private set; }
    private float fireCooldown = 0f;

    [SerializeField] GameObject projectilePrefab;

    [SerializeField] LayerMask enemyLayer;
    // Start is called before the first frame update
    void Start()
    {
        droneSounds = GetComponent<DroneSounds>();
    }

    // Update is called once per frame
    void Update()
    {
        Fire();
    }

    private void Fire()
    {
        fireCooldown -= Time.deltaTime;

        if (fireCooldown <= 0f)
        {
            Collider2D target = FindTarget();
            if (target != null)
            {
                FireToTarget(target.transform);
                droneSounds.PlayAttackSfx();
                fireCooldown = FireRate; // reset cooldown
            }
        }
    }

    private Collider2D FindTarget()
    {
        // Find nearest enemy inside range
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, AttackRange, enemyLayer);

        Collider2D closest = null;
        float minDist = Mathf.Infinity;

        foreach (Collider2D hit in hits)
        {
            float dist = Vector2.Distance(transform.position, hit.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = hit;
            }
        }

        return closest;
    }

    private void FireToTarget(Transform target)
    {
        GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

        HomingProjectile projectile = proj.GetComponent<HomingProjectile>();
        if (projectile != null)
        {
            projectile.SetTarget(target); // pass last known position
        }
    }

    public void IncreaseFireRate(float secondsToDecrease)
    {
        FireRate -= secondsToDecrease;
    }

    public void IncreaseAttackRange(float amountToAdd)
    {
        AttackRange += amountToAdd;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }

    
}
