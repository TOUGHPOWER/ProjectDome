using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInfo : Entity
{
    
    private float currentHP => CurrentHealth;
    private float maxHP => MaxHealth;
    [field: SerializeField] public int BaseMaxHealth { get; set; }

    [field:SerializeField] public int MaxNumEnergy { get; set; }
    [field: SerializeField] public int CurrentNumEnergy { get; set; }
    [field: SerializeField] public int MaxNumCrystals { get; set; }
    [field: SerializeField] public int CurrentNumCrystals { get; set; }

    [SerializeField] float despositRate = 1f;
    [field: SerializeField] public bool isDepositing { get; set; }
    [field: SerializeField] public bool canDeposit { get; set; }


    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start(); // runs the shared Entity setup first (respawn point, animator, scene loader)
        SetupHealthValues(BaseMaxHealth);
        canDeposit = true;
    }

    // Update is called once per frame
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

    // Moves 1 energy into the building every despositRate seconds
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
                else if (targetBuilding.needsRepairs && targetBuilding.CurrentAmountDeposited >= targetBuilding.RepairCost)
                {
                    targetBuilding.FullHPHeal();
                    targetBuilding.CurrentAmountDeposited = 0;
                    targetBuilding.needsRepairs = false;
                    break;
                }
            }
            else if (!targetBuilding.IsBuilt && targetBuilding.CurrentAmountDeposited >= targetBuilding.BuildCost)
            {
                targetBuilding.Build();
                targetBuilding.CurrentAmountDeposited = 0;
                break;
            }

            yield return new WaitForSeconds(despositRate);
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

    public void AddEnergy(int amountToAdd)
    {
        CurrentNumEnergy += amountToAdd;
    }
    
}
