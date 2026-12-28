using UnityEngine;
using UnityEngine.Serialization;

// The player's health, currencies and energy depositing
public class PlayerInfo : Entity
{
    // Player health at the start of the game
    [field: SerializeField] public int BaseMaxHealth { get; set; }

    // Energy cap (not used yet) and energy the player has now
    [field:SerializeField] public int MaxNumEnergy { get; set; }
    [field: SerializeField] public int CurrentNumEnergy { get; set; }

    // Crystal cap (not used yet) and crystals the player has now
    [field: SerializeField] public int MaxNumCrystals { get; set; }
    [field: SerializeField] public int CurrentNumCrystals { get; set; }

    // Seconds between each energy point deposited into a building.
    // (Renamed from "despositRate"; FormerlySerializedAs keeps the Inspector value.)
    [FormerlySerializedAs("despositRate")]
    [SerializeField] float depositRate = 1f;

    // Game time when the next energy point can be deposited
    private float nextDepositTime;

    // Last frame a building could take energy from the player (the HUD uses it for the hint)
    public int DepositOfferFrame { get; set; }


    // Sets the starting health
    protected override void Start()
    {
        base.Start(); // runs the shared Entity setup first (respawn point, animator, scene loader)
        SetupHealthValues(BaseMaxHealth);
    }

    // Moves 1 energy into the building, at most once every depositRate seconds.
    // The building calls this every frame while the player holds Space on it.
    public void Deposit(Building target)
    {
        if (Time.timeScale == 0f || Time.time < nextDepositTime) return; // paused or too soon
        if (CurrentNumEnergy <= 0 || target.CurrentCost <= 0) return;   // nothing to give or to pay

        nextDepositTime = Time.time + depositRate;
        CurrentNumEnergy--;
        target.ReceiveEnergy();
    }

    // Gives the player energy (used by the Extractor)
    public void AddEnergy(int amountToAdd)
    {
        CurrentNumEnergy += amountToAdd;
    }

}
