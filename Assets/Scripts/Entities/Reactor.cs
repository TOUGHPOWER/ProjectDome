using UnityEngine;

// The Reactor: upgrading it to the max level wins, losing it loses.
// (The lose scene is loaded by Entity.Die() when the Reactor's HP reaches 0.)
public class Reactor : MonoBehaviour
{
    [Header("Refs")]
    // The Building script on the same object (holds the Reactor's health)
    private Building buildingSystem;

    // The shield object around the Reactor
    [field: SerializeField] public GameObject shieldObj { get; private set; }

    // Loads the win scene
    [SerializeField] SceneLoader sceneLoader;

    [Header("Generator Upgrading")]
    // Current level and the level that wins the game
    [SerializeField] public int currentUpgradeLevel;
    [SerializeField] public int maxUpgradeLevel;

    // Energy needed for the next upgrade
    [field: SerializeField] public int upgradeCost { get; private set;}

    // The upgrade cost is multiplied by this after each upgrade
    [field: SerializeField] public float upgCostIncreaseModifier { get; private set; }

    // Max HP the Reactor gains per upgrade
    [SerializeField] private int upgGenMaxHPAmount;

    [Header("Shield Upgrading")]
    // The shield's size is multiplied by this per upgrade
    [SerializeField] private float upgradeScaleModifier;

    // Max HP the shield gains per upgrade
    [SerializeField] private int upgShieldMaxHPAmount;

    // Finds the Building script
    void Start()
    {
        buildingSystem = GetComponent<Building>();
    }

    // Levels up the Reactor: more HP, a stronger and bigger shield, and a higher next cost.
    // Reaching the max level wins the game.
    public void Upgrade()
    {
        Shield shield = shieldObj.GetComponent<Shield>();
        currentUpgradeLevel++;
        if(currentUpgradeLevel >= maxUpgradeLevel)
        {
            sceneLoader.LoadWinMenu();
            return; // game won, nothing else to upgrade
        }

        // More Reactor max HP, healed to full
        buildingSystem.IncreaseMaxHP(upgGenMaxHPAmount);

        // More shield max HP, healed to full
        shield.IncreaseMaxHP(upgShieldMaxHPAmount);

        // Bigger shield
        shield.transform.localScale = new Vector2 (shield.transform.localScale.x*upgradeScaleModifier, shield.transform.localScale.y * upgradeScaleModifier);

        // Next upgrade costs more
        upgradeCost = Mathf.RoundToInt(upgradeCost * upgCostIncreaseModifier);
    }

}
