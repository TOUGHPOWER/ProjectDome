using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using NavMeshPlus;
using System.IO;
using System;

public class BaseEnemy : Entity
{
    
    [field:SerializeField] public int StartingMaxHealth { get; set; }
    [field: SerializeField] public int Damage { get; set; }

    [Header("AI")]
    

    [SerializeField] private List<EntityType> targetPreferences;

    [field: SerializeField] public NavMeshAgent Agent { private set; get; }

    [SerializeField] private GameObject currentTarget;
    

    [SerializeField] private float distanceToAttack;
    [SerializeField] float detectionRadius = 5f;

    
    [SerializeField] float secondsToUpdateTarget;

    // Reused for every path check, so no new path object is created each update
    private NavMeshPath pathToTarget;

    // Reused to read a path's corners without creating a new array each time
    private readonly Vector3[] cornersBuffer = new Vector3[32];

    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        pathToTarget = new NavMeshPath();
    }
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start(); // runs the shared Entity setup first (respawn point, animator, scene loader)
        
        Agent.updateRotation = false;
        Agent.updateUpAxis = false;
        SetupHealthValues(StartingMaxHealth);
        StartCoroutine(UpdateTarget());
    }

    // Update is called once per frame
    void Update()
    {
        //CheckDistanceToAttack();
        

    }

    private bool CheckDistanceToAttack()
    {
        if (!Agent.isStopped && Agent.remainingDistance <= distanceToAttack )
        {
            return true;
        }
        else
        {
            Agent.SetDestination(currentTarget.transform.position);
            return false;
        }

        
    }

    private void Attack()
    {
        if (CheckDistanceToAttack() == true)
        {
            Agent.isStopped = true;
            //Do attack here
        }
        
    }

    // Total length of a path, adding up the distance between its corners.
    // path.corners would create a new array on every use, so the buffer is used instead.
    private float GetPathLength(NavMeshPath path)
    {
        float length = 0f;
        int cornerCount = path.GetCornersNonAlloc(cornersBuffer);

        for (int i = 1; i < cornerCount; i++)
        {
            length += Vector3.Distance(cornersBuffer[i - 1], cornersBuffer[i]);
        }

        return length;
    }

    // Finds the closest reachable target (by path length) of the most preferred type
    // and sends the enemy there
    private void GetClosestTarget()
    {
        float shortestDistance = Mathf.Infinity;
        GameObject bestTarget = null;
        Vector3 bestPosition = Vector3.zero;

        foreach (EntityType type in targetPreferences)
        {
            // Only active targets are in this list (destroyed buildings are removed)
            foreach (Target candidate in Target.All)
            {
                if (candidate.targetType != type) continue;

                // Closest point on the NavMesh to the target
                NavMeshHit hit;
                if (!NavMesh.SamplePosition(candidate.Position, out hit, detectionRadius, NavMesh.AllAreas)) continue;

                // Skip targets the enemy can't fully reach
                if (!NavMesh.CalculatePath(transform.position, hit.position, NavMesh.AllAreas, pathToTarget)) continue;
                if (pathToTarget.status != NavMeshPathStatus.PathComplete) continue;

                float distance = GetPathLength(pathToTarget);
                if (distance < shortestDistance)
                {
                    shortestDistance = distance;
                    bestTarget = candidate.gameObject;
                    bestPosition = hit.position;
                }
            }

            // Found a target of this type: go there.
            // SetDestination is called once here, not for every better candidate.
            if (bestTarget != null)
            {
                currentTarget = bestTarget;
                Agent.SetDestination(bestPosition);
                return;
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

    
}
