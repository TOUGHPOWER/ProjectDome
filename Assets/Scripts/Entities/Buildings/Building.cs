using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public class Building : Entity
{
    [Header("Class Variables")]

    public PlayerInfo playerInfo;

    [SerializeField] private float lastCurrentHealth;
    [field: SerializeField] public int BuildingMaxHP { get; private set;}
    [field: SerializeField] public float currentHPPercentage { get; private set;}

    [field: SerializeField] public int BuildCost {get; private set;}
    [field: SerializeField] public int BaseRepairCost { get; private set;}
    [field: SerializeField] public int RepairCost { get; private set;}
    [field: SerializeField] public int CurrentAmountDeposited { get; set;}

    [field: SerializeField] public bool isShielded { get; set; }
    [field: SerializeField] public bool IsBuilt { get; set; }
    [field: SerializeField] public bool needsRepairs { get; set; }
    [field: SerializeField] public bool PlayerInBuilding { get; set; }

    

    [Header("Others")]
    [SerializeField] public BuildingTypes BuildingType;
    [SerializeField] private GameObject buildingSlot;
    [SerializeField] private SpriteRenderer buildingSR;
    [SerializeField] private Sprite currentBuildingSprite;
    [SerializeField] private Sprite builtSprite;
    [SerializeField] private Sprite destroyedSprite;
    [SerializeField] private Color notShieldedColor;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start(); // runs the shared Entity setup first (respawn point, animator, scene loader)
        playerInfo = FindObjectOfType<PlayerInfo>();
        buildingSR = gameObject.GetComponent<SpriteRenderer>();
        buildingSR.sprite = currentBuildingSprite;
        if (BuildingType == BuildingTypes.Reactor)
        {
            isShielded = true;
            Build();
        }

        if (!isShielded)
        {
            buildingSlot.GetComponent<SpriteRenderer>().color = notShieldedColor;
        }

        UpdateRepairCost();
    }

    // Update is called once per frame
    void Update()
    {
        if (isShielded)
        {
            if (IsBuilt )
            {
               

                if (CurrentHealth != lastCurrentHealth)
                {
                    lastCurrentHealth = CurrentHealth;

                    if (CurrentHealth <= 0)
                    {
                        IsBuilt = false;
                        //Display Destroyed Sprite
                        currentBuildingSprite = destroyedSprite;
                        buildingSR.sprite = destroyedSprite;
                        // Enemies stop choosing this building until it's rebuilt
                        GetComponent<Target>().enabled = false;
                        Debug.Log("I was destroyed");
                    }
                    else
                    {
                        // Damaged or healed: update the HP %, repair cost and needsRepairs
                        UpdateRepairCost();
                    }
                    
                }
                

            }

            
            // Start depositing only if the player is here and this building can use energy
            if (PlayerInBuilding && NeedsEnergy() && !playerInfo.isDepositing && playerInfo.canDeposit)
            {
                playerInfo.StartDepositing(this);
            }

            buildingSlot.GetComponent<SpriteRenderer>().color = Color.white;

        }
    }
    
    // Updates the HP %, whether the building needs repairs, and how much a repair costs
    private void UpdateRepairCost()
    {
        // Not built yet (no max health): nothing to calculate
        if (MaxHealth <= 0) return;

        currentHPPercentage = MathF.Round(((float) CurrentHealth / (float) MaxHealth) * 100);
        print($"Current HP %:{currentHPPercentage}");

        // Full health: nothing to repair.
        // Checks the real health, not the rounded % (99.5% would round to 100)
        if (CurrentHealth >= MaxHealth)
        {
            needsRepairs = false;
            RepairCost = 0;
            return;
        }

        needsRepairs = true;

        // Below 10% HP a repair costs double; otherwise the cost grows as HP drops
        float repairCostMultiplier;
        if (currentHPPercentage < 10)
        {
            repairCostMultiplier = 2f;
        }
        else
        {
            repairCostMultiplier = 1f + ((100f - currentHPPercentage) / 100f);
        }

        RepairCost = Mathf.RoundToInt(BaseRepairCost * repairCostMultiplier);
    }

    

    // True if this building can still use energy:
    // it isn't built yet, it's damaged, or it's the Reactor (upgrades)
    public bool NeedsEnergy()
    {
        if (!IsBuilt) return true;
        if (needsRepairs) return true;
        return BuildingType == BuildingTypes.Reactor;
    }

    public void Build()
    {
        IsBuilt = true;
        SetupHealthValues(BuildingMaxHP);
        lastCurrentHealth = CurrentHealth;
        currentBuildingSprite = builtSprite;
        buildingSR.sprite = builtSprite;
        // Reuse this building's Target, adding one only the first time it's built
        Target target = GetComponent<Target>();
        if (target == null)
        {
            target = gameObject.AddComponent<Target>();
        }

        if(BuildingType == BuildingTypes.Reactor)
        {
            target.targetType = EntityType.Reactor;
        }
        else
        {
            target.targetType = EntityType.Building;
        }

        // Enemies can choose this building again (it's turned off when destroyed)
        target.enabled = true;

        if(BuildingType == BuildingTypes.Extractor)
        {
            StartCoroutine(GetComponent<Extractor>().ProduceEnergy());
            GetComponent<Animator>().SetBool("ExtractorBuilt", true);
            //GetComponent<Animator>().runtimeAnimatorController = GetComponent<Extractor>().extractorAnim;
        }

    }

    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Shield"))
        {
            Debug.Log("Collided with Shield");
            isShielded = true;
        }
    }

}
