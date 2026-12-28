using System.Collections;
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

    // True while energy is being moved into a building
    [field: SerializeField] public bool isDepositing { get; set; }

    // False after a deposit finishes or energy runs out, until the player leaves the building
    [field: SerializeField] public bool canDeposit { get; set; }


    // Sets the starting health and allows depositing
    protected override void Start()
    {
        base.Start(); // runs the shared Entity setup first (respawn point, animator, scene loader)
        SetupHealthValues(BaseMaxHealth);
        canDeposit = true;
    }

    // Energy can't go below 0, and depositing stops when it runs out
    void Update()
    {
        if (CurrentNumEnergy <= 0)
        {
            CurrentNumEnergy = 0;
            canDeposit = false;
        }
    }

    // Starts depositing into a building. The player runs the coroutine
    // (not the building), so DisableDepositing can really stop it.
    public void StartDepositing(Building targetBuilding)
    {
        StartCoroutine(Depositing(targetBuilding));
    }

    // Moves 1 energy into the building every depositRate seconds
    // until it's built, repaired or upgraded, or the player leaves
    public IEnumerator Depositing(Building targetBuilding)
    {
        isDepositing = true;

        while (canDeposit && targetBuilding.PlayerInBuilding)
        {
            // Stop if out of energy or the building doesn't need any more
            if (CurrentNumEnergy <= 0 || !targetBuilding.NeedsEnergy())
            {
                break;
            }

            CurrentNumEnergy -= 1;
            targetBuilding.CurrentAmountDeposited += 1;

            // Check if enough has been deposited
            if (targetBuilding.IsBuilt)
            {
                if (targetBuilding.BuildingType == BuildingTypes.Reactor)
                {
                    Reactor reactor = targetBuilding.GetComponent<Reactor>();

                    // Reactor repair
                    if (targetBuilding.needsRepairs &&
                        targetBuilding.CurrentAmountDeposited >= targetBuilding.RepairCost)
                    {
                        targetBuilding.FullHPHeal();
                        targetBuilding.CurrentAmountDeposited = 0;
                        // EnableEntity turns the shield on AND refills its HP
                        if (!reactor.shieldObj.activeInHierarchy)
                        {
                            reactor.shieldObj.GetComponent<Shield>().EnableEntity();
                        }
                        targetBuilding.needsRepairs = false;
                        break;
                    }
                    // Reactor upgrade
                    else if (!targetBuilding.needsRepairs && targetBuilding.CurrentAmountDeposited >= reactor.upgradeCost)
                    {
                        reactor.Upgrade();
                        targetBuilding.CurrentAmountDeposited = 0;
                        // EnableEntity turns the shield on AND refills its HP
                        if (!reactor.shieldObj.activeInHierarchy)
                        {
                            reactor.shieldObj.GetComponent<Shield>().EnableEntity();
                        }
                        break;
                    }
                }
                // Normal building repair
                else if (targetBuilding.needsRepairs && targetBuilding.CurrentAmountDeposited >= targetBuilding.RepairCost)
                {
                    targetBuilding.FullHPHeal();
                    targetBuilding.CurrentAmountDeposited = 0;
                    targetBuilding.needsRepairs = false;
                    break;
                }
            }
            // Building construction
            else if (targetBuilding.CurrentAmountDeposited >= targetBuilding.BuildCost)
            {
                targetBuilding.Build();
                targetBuilding.CurrentAmountDeposited = 0;
                break;
            }

            yield return new WaitForSeconds(depositRate);
        }

        canDeposit = false;
        isDepositing = false;
    }

    // Stops depositing when the player leaves a building,
    // and gets ready to deposit at the next one
    public void DisableDepositing()
    {
        StopAllCoroutines();  // stops Depositing (the player owns it now)
        isDepositing = false; // the stopped coroutine never reaches this line itself
        canDeposit = true;    // the next building can start depositing straight away
    }

    // Gives the player energy (used by the Extractor)
    public void AddEnergy(int amountToAdd)
    {
        CurrentNumEnergy += amountToAdd;
    }

}
