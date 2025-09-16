using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Ranger : MonoBehaviour
{
    private BaseEnemy enemyScript;

    [field: SerializeField] public float AttackRange { get; private set; }

    [field: SerializeField] public float FireRate { get; private set; }
    private float fireCooldown = 0f;

    [SerializeField] GameObject projectilePrefab;

    [SerializeField] LayerMask targetLayer;

    [SerializeField] Animator rangerAnim;
    // Start is called before the first frame update
    void Start()
    {
        enemyScript = GetComponent<BaseEnemy>();
        rangerAnim = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        Attack();
    }

    private bool CheckDistanceToAttack()
    {
        if (enemyScript.currentTarget == null)
        {
            return false;
        }


        float distanceToTarget = Vector3.Distance(transform.position,enemyScript.currentTarget.transform.position);

        return distanceToTarget <= AttackRange;


    }

    private void Attack()
    {
        if (CheckDistanceToAttack())
        {
            enemyScript.isAttacking = true;
            enemyScript.Agent.isStopped = true;

            fireCooldown -= Time.deltaTime;

            if (fireCooldown <= 0f)
            {
                rangerAnim.SetTrigger("Fire");
                fireCooldown = FireRate; // reset cooldown
            }
        }
        else
        {
            enemyScript.isAttacking = false;
            enemyScript.Agent.isStopped = false;
        }

    }

    private void FireToTarget()
    {
        // Find nearest enemy inside range
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, AttackRange, targetLayer);

        if (hits.Length >= 0)
        {
            foreach (Collider2D hit in hits)
            {
                if (hit == enemyScript.currentTarget.GetComponent<Collider2D>())
                {
                    GameObject proj = Instantiate(projectilePrefab, transform.position, Quaternion.identity);

                    EnemyProjectile projectile = proj.GetComponent<EnemyProjectile>();
                    if (projectile != null)
                    {
                        projectile.damage = enemyScript.Damage;
                        projectile.SetTarget(enemyScript.currentTarget.transform.position); // pass last known position
                    }
                }
            }
        }

        

        
    }
    private void OnDrawGizmosSelected()
    {
        if (enemyScript != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, AttackRange);
        }
    }




}
