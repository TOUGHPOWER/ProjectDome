using System.Collections.Generic;
using UnityEngine;

// A spawn point that creates enemies
public class Spawner : MonoBehaviour
{
    // Enemy prefabs this spawner picks from at random
    [field:SerializeField] public List<GameObject> EnemiesToSpawn {get; private set; }

    // Spawns one random enemy at this spawner and returns it
    public BaseEnemy Spawn()
    {
        GameObject enemy = Instantiate(EnemiesToSpawn[Random.Range(0, EnemiesToSpawn.Count)], transform.position, Quaternion.identity);
        return enemy.GetComponent<BaseEnemy>();
    }
}
