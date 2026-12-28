using UnityEngine;

// A pickup (Energy or Crystal) that gives the player a random amount when touched
public class Currency : MonoBehaviour
{
    // The player, shared by every pickup so it is only searched for once
    private static PlayerInfo playerInfo;

    // What this pickup gives
    [SerializeField] Currencies currencyType;

    // Sprite of the pickup (not used by code yet)
    [SerializeField] Sprite currencyObjectSprite;

    // Smallest and largest amount it can give
    [SerializeField] int minValue;
    [SerializeField] int maxValue;

    // Finds the player once
    void Start()
    {
       // Search only if not found yet (or the scene was reloaded and the old player is gone)
       if (playerInfo == null) playerInfo = FindAnyObjectByType<PlayerInfo>();
    }

    // Adds the amount to the right currency
    private void AddCurrency(int amount)
    {
        if (currencyType == Currencies.Energy)
        {
            playerInfo.CurrentNumEnergy += amount;
        }
        else if (currencyType == Currencies.Crystal)
        {
            playerInfo.CurrentNumCrystals += amount;
        }
    }

    // Picked up when the player touches it
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // +1 because Random.Range with ints never returns the max value
            AddCurrency(Random.Range(minValue, maxValue + 1));
            Destroy(gameObject);
        }
    }
}
