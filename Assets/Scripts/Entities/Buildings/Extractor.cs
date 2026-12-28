using System.Collections;
using UnityEngine;

// Building that gives the player energy over time while it's built
public class Extractor : MonoBehaviour
{
    // The Building script on the same object
    private Building buildingSystem;

    // Energy given each time
    [SerializeField] int amountEnergyPerRegen;

    // Seconds between each energy gift
    [SerializeField] int secondsToRegen;

    // Finds the Building script (Awake, so it's ready before Build() starts production)
    void Awake()
    {
        buildingSystem = GetComponent<Building>();
    }

    // Gives energy every secondsToRegen seconds. Stops when the building is destroyed.
    public IEnumerator ProduceEnergy()
    {
        while (buildingSystem.IsBuilt)
        {
            buildingSystem.playerInfo.AddEnergy(amountEnergyPerRegen);
            yield return new WaitForSeconds(secondsToRegen);
        }
    }
}
