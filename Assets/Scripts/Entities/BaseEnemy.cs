using NavMeshPlus;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Events;

public class BaseEnemy : Entity
{
    
    [field:SerializeField] public int StartingMaxHealth { get; set; }
    [field: SerializeField] public int Damage { get; set; }

    [field: SerializeField] public int getKilledPlayerXpReward { get; set; }

    public UnityEvent OnDeath;


    [Header("AI")]
    

    [SerializeField] private List<EntityType> targetPreferences;

    [field: SerializeField] public NavMeshAgent Agent { get;  private set;}

    [field:SerializeField] public GameObject currentTarget { get; private set; }

    [field: SerializeField] public bool isAttacking { get; set; }

    [SerializeField] float detectionRadius = 5f;



    [SerializeField] float secondsToUpdateTarget;

    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
    }
    // Start is called before the first frame update
    void Start()
    {
        
        Agent.updateRotation = false;
        Agent.updateUpAxis = false;
        SetupHealthValues(StartingMaxHealth);
        StartCoroutine(UpdateTarget());
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void StopEnemy()
    {
        if (isAttacking)
        {
            Agent.isStopped = true;
        }
        else
        {
            Agent.isStopped = false;
        }
    }


    private float GetPathLength(NavMeshPath path)
    {
        float length = 0f;

        for (int i = 1; i < path.corners.Length; i++)
        {
            length += Vector3.Distance(path.corners[i - 1], path.corners[i]);
        }

        return length;
    }

    private void GetClosestTarget()
    {
        if (!isAttacking)
        {
            float shortestDistance = Mathf.Infinity;
            NavMeshPath pathToTarget = new NavMeshPath();
            GameObject bestTarget = null;

            foreach (EntityType type in targetPreferences)
            {
                Target[] targets = GameObject.FindObjectsOfType<Target>();
                foreach (Target candidate in targets)
                {
                    if (candidate.targetType != type) continue;

                    Vector3 targetPosition;
                    Rigidbody2D rb = candidate.GetComponent<Rigidbody2D>();
                    targetPosition = rb != null ? rb.position : candidate.transform.position;

                    NavMeshHit hit;
                    if (!NavMesh.SamplePosition(targetPosition, out hit, detectionRadius, NavMesh.AllAreas)) continue;

                    Vector3 sampledPosition = hit.position;
                    if (!NavMesh.CalculatePath(Agent.transform.position, sampledPosition, NavMesh.AllAreas, pathToTarget)) continue;
                    if (pathToTarget.status != NavMeshPathStatus.PathComplete) continue;

                    float distance = GetPathLength(pathToTarget);
                    if (distance < shortestDistance)
                    {
                        shortestDistance = distance;
                        bestTarget = candidate.gameObject;
                        Agent.SetDestination(sampledPosition);
                    }
                }

                if (bestTarget != null)
                {
                    currentTarget = bestTarget;
                    return; // stop after finding the best valid target of highest priority
                }
            }
        }
        

    }

    IEnumerator UpdateTarget()
    {
        while (true)
        {
            GetClosestTarget();
            yield return new WaitForSeconds(secondsToUpdateTarget);
        }
    }

    public void Die()
    {
        FindObjectOfType<PlayerXp>().AddPlayerXp(getKilledPlayerXpReward);
        Destroy(this.gameObject);
    }

   

}
