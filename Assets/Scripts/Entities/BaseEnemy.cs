using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

// Enemy that walks on the NavMesh to the closest target it prefers
public class BaseEnemy : Entity
{
    // Health at spawn (scaled by DifficultyManager before Start runs)
    [field:SerializeField] public int StartingMaxHealth { get; set; }

    // Damage dealt to what it hits
    [field: SerializeField] public int Damage { get; set; }

    [Header("AI")]
    // Target types in order of preference (the first type with a reachable target wins)
    [SerializeField] private List<EntityType> targetPreferences;

    // Moves the enemy on the NavMesh
    [field: SerializeField] public NavMeshAgent Agent { private set; get; }

    // The target it's heading to now (shown in the Inspector for debugging)
    [SerializeField] private GameObject currentTarget;

    // How far from a target to look for the nearest NavMesh point
    [SerializeField] float detectionRadius = 5f;

    // Seconds between target checks
    [SerializeField] float secondsToUpdateTarget;

    // Reused for every path check, so no new path object is created each update
    private NavMeshPath pathToTarget;

    // Reused to read a path's corners without creating a new array each time
    private readonly Vector3[] cornersBuffer = new Vector3[32];

    // Gets the agent early, so DifficultyManager can change its speed right after spawning
    private void Awake()
    {
        Agent = GetComponent<NavMeshAgent>();
        pathToTarget = new NavMeshPath();
    }

    // Sets up the agent for 2D, sets health and starts looking for targets
    protected override void Start()
    {
        base.Start(); // runs the shared Entity setup first (respawn point, animator, scene loader)

        // 2D game: the agent shouldn't rotate the sprite or tilt it
        Agent.updateRotation = false;
        Agent.updateUpAxis = false;
        SetupHealthValues(StartingMaxHealth);
        StartCoroutine(UpdateTarget());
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

    // Looks for the best target every secondsToUpdateTarget seconds
    IEnumerator UpdateTarget()
    {
        while (true)
        {
            GetClosestTarget();
            yield return new WaitForSeconds(secondsToUpdateTarget);
        }
    }
}
