using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TeslaTurret : MonoBehaviour
{
    private Building buildingSystem;

    private AudioSource audioSource;

    [SerializeField] private AudioClip teslaShotSfx;

    [field: SerializeField] public float AttackRange { get; private set; }

    [field: SerializeField] public float FireRate { get; private set; }
    private float fireCooldown = 0f;


    [field: SerializeField] public int Damage { get; private set; }

    [SerializeField] LayerMask enemyLayer;
    private LineRenderer lineRenderer;

    public bool isActive;
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        isActive = false;
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        Fire();
    }

    private void Fire()
    {
        if (isActive)
        {
            fireCooldown -= Time.deltaTime;

            if (fireCooldown <= 0f)
            {
                Collider2D target = FindTarget();

                if (target != null)
                {
                    FireToTarget(target.transform);
                    audioSource.PlayOneShot(teslaShotSfx);
                    fireCooldown = FireRate; // reset cooldown
                }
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
        // Deal damage if enemy has health script
        BaseEnemy enemy = target.GetComponent<BaseEnemy>();

        if (enemy != null)
        {
            enemy.TakeDamage(Damage);
        }

        // Show lightning line
        StartCoroutine(ShowLightning(target.position));
    }

    private IEnumerator ShowLightning(Vector3 targetPos)
    {
        lineRenderer.positionCount = 2;
        lineRenderer.SetPosition(0, new Vector3(transform.position.x, transform.position.y, 0));
        lineRenderer.SetPosition(1, new Vector3(targetPos.x, targetPos.y, 0));

        lineRenderer.enabled = true;   // turn it on
        yield return new WaitForSeconds(0.1f);
        lineRenderer.enabled = false;   // turn it of

    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, AttackRange);
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        if (lineRenderer != null && lineRenderer.positionCount >= 2)
        {
            Gizmos.DrawLine(lineRenderer.GetPosition(0), lineRenderer.GetPosition(1));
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
}
