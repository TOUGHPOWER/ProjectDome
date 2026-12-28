using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Spawns enemies at random spawners on a timer
public class SpawnManager : MonoBehaviour
{
    // Scales each new enemy to the current difficulty
    [SerializeField] DifficultyManager difficultyManager;

    // Spawners an enemy can appear from
    [SerializeField] List<Spawner> availableSpawners;

    // While true, enemies keep spawning
    [SerializeField] bool isSpawning;

    // Seconds between spawns
    [SerializeField] float spawnRate;

    // Finds the difficulty manager and starts spawning
    void Start()
    {
        difficultyManager = GetComponent<DifficultyManager>();
        StartCoroutine(SpawnEnemies());
    }

    // Spawns one enemy at a random spawner every spawnRate seconds
    private IEnumerator SpawnEnemies()
    {
        isSpawning = true;
        while (isSpawning)
        {
            Spawner spawner = availableSpawners[Random.Range(0, availableSpawners.Count)];
            BaseEnemy newEnemy = spawner.Spawn();

            // Scale only the new enemy, once
            difficultyManager.UpdateEnemyStats(newEnemy);

            yield return new WaitForSeconds(spawnRate);
        }
    }


}
