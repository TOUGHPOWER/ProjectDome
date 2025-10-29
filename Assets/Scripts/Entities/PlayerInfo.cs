using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerInfo : Entity
{
    
    private float currentHP => CurrentHealth;
    private float maxHP => MaxHealth;

    [field: SerializeField] public float baseCameraOrthoSize;
    
    [field: SerializeField] public int BaseMaxHealth { get; set; }
    [field: SerializeField] public int CurrentXpAmount { get; set; }
    [field:SerializeField] public int MaxNumEnergy { get; set; }
    [field: SerializeField] public int CurrentNumEnergy { get; set; }
    [field: SerializeField] public int MaxNumScrap { get; set; }
    [field: SerializeField] public int CurrentNumScrap { get; set; }

    [field: SerializeField] public float DespositRate { get; set; }

    [field: SerializeField] public float HpRegenRate { get; set; }

    [field: SerializeField] public int HpRegenAmount { get; set; }
    [field: SerializeField] public bool isDepositing { get; set; }
    [field: SerializeField] public bool canDeposit { get; set; }

    public PlayerWorldUI playerWorldUI;


    private void Awake()
    {
        
    }

    // Start is called before the first frame update
    void Start()
    {
        SetupHealthValues(BaseMaxHealth);
        canDeposit = true;
        StartCoroutine(HpRegen());

        GetComponentInChildren<CinemachineVirtualCamera>().m_Lens.OrthographicSize = baseCameraOrthoSize;
        playerWorldUI = GetComponentInChildren<PlayerWorldUI>();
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

    public IEnumerator Depositing(Building targetBuilding)
    {
        isDepositing = true;
        StopCoroutine(HpRegen());
        print("Stop Healing");

        
        while (Input.GetButton("Jump") && targetBuilding.PlayerInBuilding)
        {
            if (CurrentNumEnergy <= 0)
            {
                break;
            }

            if (Input.GetButtonUp("Jump"))
            {
                playerWorldUI.UnShowDepositText();
                break;
            }




            // Check if enough has been deposited
            if (targetBuilding.IsBuilt)
            {
                if (targetBuilding.BuildingType == BuildingTypes.Reactor)
                {
                    DepositEnergy(targetBuilding);
                    Reactor reactor = targetBuilding.GetComponent<Reactor>();
                    if (targetBuilding.needsRepairs &&
                        targetBuilding.CurrentAmountDeposited >= targetBuilding.RepairCost)
                    {
                        targetBuilding.GetComponent<BuildingSounds>().PlayRepairSfx();
                        targetBuilding.FullHPHeal();
                        targetBuilding.GetComponentInChildren<Shield>().EnableEntity();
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
                else if (targetBuilding.needsRepairs)
                {
                    DepositEnergy(targetBuilding);
                    if (targetBuilding.CurrentAmountDeposited >= targetBuilding.RepairCost)
                    {
                        targetBuilding.GetComponent<BuildingSounds>().PlayRepairSfx();
                        targetBuilding.FullHPHeal();
                        targetBuilding.CurrentAmountDeposited = 0;
                        targetBuilding.needsRepairs = false;
                        break;
                    }


                }
            }
            else if (!targetBuilding.IsBuilt)
            {
                DepositEnergy(targetBuilding);
                if (targetBuilding.CurrentAmountDeposited >= targetBuilding.BuildCost)
                {
                    targetBuilding.Build();
                    targetBuilding.CurrentAmountDeposited = 0;
                    break;
                }

            }

            yield return new WaitForSeconds(DespositRate);
        }

        canDeposit = false;
        isDepositing = false;
    }

    private IEnumerator HpRegen()
    {
        while (true)
        {
            if (isDepositing)
            {
                break;
            }
            else if (currentHP < maxHP)
            {
                print("Healing");
                Heal(HpRegenAmount);
                RemoveEnergy(HpRegenAmount);
            }
            
            
            yield return new WaitForSeconds(HpRegenRate);
        }
    }

    public void DisableDepositing(Building thebuilding)
    {
        print("hello");
        canDeposit = false;
        print("Stop Deposit");
        StopCoroutine(Depositing(thebuilding));
        StartCoroutine(HpRegen());
        playerWorldUI.UnShowDepositText();
        
    }

    public void AddEnergy(int amountToAdd)
    {
        CurrentNumEnergy += amountToAdd;

    }

    public void RemoveEnergy(int amountToSubtract)
    {
        CurrentNumEnergy -= amountToSubtract;

    }

    public void AddScrap(int amountToAdd)
    {
        CurrentNumScrap += amountToAdd;
    }

    private void DepositEnergy(Building targetBuilding)
    {
        CurrentNumEnergy -= 1;
        targetBuilding.CurrentAmountDeposited += 1;
        gameObject.GetComponent<PlayerSounds>().PlayDepositSfx();
    }

}
