using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInfo : Entity
{
    
    private float currentHP => CurrentHealth;
    private float maxHP => MaxHealth;

    private int lastPerkNumber;
    private int currentPerkNumber;

    [field: SerializeField] public int BaseMaxHealth { get; set; }

    [field:SerializeField] public int MaxNumEnergy { get; set; }
    [field: SerializeField] public int CurrentNumEnergy { get; set; }
    [field: SerializeField] public int MaxNumCrystals { get; set; }
    [field: SerializeField] public int CurrentNumCrystals { get; set; }

    [SerializeField] float despositRate = 1f;
    [field: SerializeField] public bool isDepositing { get; set; }
    [field: SerializeField] public bool canDeposit { get; set; }


    // Start is called before the first frame update
    void Start()
    {
        SetupHealthValues(BaseMaxHealth);
        canDeposit = true;

        currentPerkNumber = CurrentPerks.Count;
        lastPerkNumber = currentPerkNumber;
    }

    // Update is called once per frame
    void Update()
    {
        if (CurrentNumEnergy <= 0)
        {
            CurrentNumEnergy = 0;

            canDeposit = false;
        }

        if (lastPerkNumber != currentPerkNumber && currentPerkNumber > 0)
        {
            foreach (Perk perkCard in CurrentPerks)
            {
                if (!perkCard.hasBeenApplied)
                {
                    perkCard.Apply(this);
                }
            }
        }


    }

    public IEnumerator Depositing(Building targetBuilding)
    {
        isDepositing = true;

        while (canDeposit && targetBuilding.PlayerInBuilding)
        {
            if (CurrentNumEnergy <= 0)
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
                        if (!reactor.shieldObj.activeInHierarchy)
                        {
                            reactor.shieldObj.SetActive(true);
                        }
                        targetBuilding.needsRepairs = false;
                        break;
                    }
                    else if (!targetBuilding.needsRepairs && targetBuilding.CurrentAmountDeposited >= reactor.upgradeCost)
                    {
                        reactor.Upgrade();
                        targetBuilding.CurrentAmountDeposited = 0;
                        if (!reactor.shieldObj.activeInHierarchy)
                        {
                            reactor.shieldObj.SetActive(true);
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

    public void DisableDepositing(Building thebuilding)
    {
        print("hello");
        canDeposit = false;
        print("Stop Deposit");
        StopAllCoroutines();
        
    }

    public void AddEnergy(int amountToAdd)
    {
        CurrentNumEnergy += amountToAdd;
    }
    
}
