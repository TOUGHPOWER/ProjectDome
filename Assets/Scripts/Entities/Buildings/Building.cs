using System;
using UnityEngine;

// A building slot: can be built, damaged, destroyed, repaired and rebuilt with energy.
// Only works inside the Reactor's shield.
public class Building : Entity
{
    [Header("Class Variables")]

    // The player (gets energy from Extractors and deposits energy here)
    public PlayerInfo playerInfo;

    // Health last frame, to notice when it changes
    [SerializeField] private float lastCurrentHealth;

    // Max health when built
    [field: SerializeField] public int BuildingMaxHP { get; private set;}

    // Health as a percentage, 0 to 100
    [field: SerializeField] public float currentHPPercentage { get; private set;}

    // Energy needed to build
    [field: SerializeField] public int BuildCost {get; private set;}

    // Repair cost before the damage multiplier
    [field: SerializeField] public int BaseRepairCost { get; private set;}

    // Energy needed to repair right now
    [field: SerializeField] public int RepairCost { get; private set;}

    // Energy deposited so far toward the current build, repair or upgrade
    [field: SerializeField] public int CurrentAmountDeposited { get; set;}

    // True if inside the shield (only then can it be used)
    [field: SerializeField] public bool isShielded { get; set; }

    // True if built and not destroyed
    [field: SerializeField] public bool IsBuilt { get; set; }

    // True if built but damaged
    [field: SerializeField] public bool needsRepairs { get; set; }

    // True while the player is in this building's deposit area
    [field: SerializeField] public bool PlayerInBuilding { get; set; }

    [Header("Others")]
    // What kind of building this is
    [SerializeField] public BuildingTypes BuildingType;

    // The slot under the building (turns red when outside the shield)
    [SerializeField] private GameObject buildingSlot;

    // This building's SpriteRenderer
    [SerializeField] private SpriteRenderer buildingSR;

    // Sprite shown now, and the built and destroyed sprites
    [SerializeField] private Sprite currentBuildingSprite;
    [SerializeField] private Sprite builtSprite;
    [SerializeField] private Sprite destroyedSprite;

    // Slot color when outside the shield
    [SerializeField] private Color notShieldedColor;

    // The building slot's SpriteRenderer, looked up once in Start
    private SpriteRenderer buildingSlotSR;

    // The Reactor script, only set on the Reactor (looked up once in Start)
    private Reactor reactor;

    // Energy needed for the next build, repair or upgrade (0 = nothing to pay)
    public int CurrentCost
    {
        get
        {
            if (!IsBuilt) return BuildCost;
            if (needsRepairs) return RepairCost;
            return reactor != null ? reactor.upgradeCost : 0;
        }
    }

    // Finds references, builds the Reactor straight away, and colors slots outside the shield
    protected override void Start()
    {
        base.Start(); // runs the shared Entity setup first (respawn point, animator, scene loader)
        playerInfo = FindObjectOfType<PlayerInfo>();
        buildingSR = gameObject.GetComponent<SpriteRenderer>();
        buildingSR.sprite = currentBuildingSprite;
        buildingSlotSR = buildingSlot.GetComponent<SpriteRenderer>();
        reactor = GetComponent<Reactor>();
        if (BuildingType == BuildingTypes.Reactor)
        {
            isShielded = true;
            Build();
        }

        if (!isShielded)
        {
            buildingSlotSR.color = notShieldedColor;
        }

        UpdateRepairCost();
    }

    // Inside the shield: reacts to health changes and deposits while the player holds Space here
    void Update()
    {
        if (!isShielded) return;

        // Health changed since last frame
        if (IsBuilt && CurrentHealth != lastCurrentHealth)
        {
            lastCurrentHealth = CurrentHealth;

            if (CurrentHealth <= 0)
            {
                // Destroyed: show the destroyed sprite
                IsBuilt = false;
                currentBuildingSprite = destroyedSprite;
                buildingSR.sprite = destroyedSprite;
                // Enemies stop choosing this building until it's rebuilt
                GetComponent<Target>().enabled = false;
            }
            else
            {
                // Damaged or healed: update the HP %, repair cost and needsRepairs
                UpdateRepairCost();
            }
        }

        // The player is here and there is something to pay
        if (PlayerInBuilding && CurrentCost > 0)
        {
            playerInfo.DepositOfferFrame = Time.frameCount; // tells the HUD to show the hint
            if (Input.GetKey(KeyCode.Space)) playerInfo.Deposit(this);
        }

        buildingSlotSR.color = Color.white;
    }

    // Updates the HP %, whether the building needs repairs, and how much a repair costs
    private void UpdateRepairCost()
    {
        // Not built yet (no max health): nothing to calculate
        if (MaxHealth <= 0) return;

        currentHPPercentage = MathF.Round(((float) CurrentHealth / (float) MaxHealth) * 100);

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

    // Adds 1 energy and applies the build, repair or upgrade once fully paid
    public void ReceiveEnergy()
    {
        CurrentAmountDeposited++;
        if (CurrentAmountDeposited < CurrentCost) return;
        CurrentAmountDeposited = 0;

        if (!IsBuilt)
        {
            Build();
            return;
        }

        if (needsRepairs)
        {
            FullHPHeal();
            needsRepairs = false;
        }
        else
        {
            reactor.Upgrade(); // a healthy building only has a cost if it's the Reactor
        }

        // Repairing or upgrading the Reactor turns the shield back on and refills its HP
        if (reactor != null && !reactor.shieldObj.activeInHierarchy)
        {
            reactor.shieldObj.GetComponent<Shield>().EnableEntity();
        }
    }

    // Builds (or rebuilds) the building: full health, built sprite, and enemies can target it
    public void Build()
    {
        IsBuilt = true;
        SetupHealthValues(BuildingMaxHP);
        lastCurrentHealth = CurrentHealth;
        UpdateRepairCost(); // full health again, so clear any old "needs repairs"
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

        // Extractors start producing energy and play their built animation
        if(BuildingType == BuildingTypes.Extractor)
        {
            StartCoroutine(GetComponent<Extractor>().ProduceEnergy());
            GetComponent<Animator>().SetBool("ExtractorBuilt", true);
        }
    }

    // Marks the building as inside the shield when the shield touches it
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Shield"))
        {
            isShielded = true;
        }
    }

}
