using UnityEngine;

// Deposit area around a building: tells the building when the player is inside
public class CheckForPlayer : MonoBehaviour
{
    // The building this area belongs to
    [SerializeField] Building parentBuilding;

    // Finds the building on the parent object
    void Start()
    {
       parentBuilding = gameObject.GetComponentInParent<Building>();
    }

    // Player entered: the building can start taking energy
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            parentBuilding.PlayerInBuilding = true;
        }
    }

    // Player left: stop depositing into this building
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            parentBuilding.PlayerInBuilding = false;
            parentBuilding.playerInfo.DisableDepositing();
        }
    }
}
