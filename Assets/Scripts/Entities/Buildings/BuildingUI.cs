using UnityEngine;
using TMPro;
using UnityEngine.UI;

// The cost text and status icon (build / repair / upgrade) above a building
public class BuildingUI : MonoBehaviour
{
    // The building this UI belongs to
    private Building parentBuilding;

    // The Reactor script, if this is the Reactor (looked up once in Start)
    private Reactor reactor;

    // Cost shown last time, so the text is only rebuilt when it changes
    private int lastShownCost = int.MinValue;

    // Text showing how much energy is still needed
    [SerializeField] TextMeshProUGUI buildingCostText;

    // Object holding the cost text (hidden when nothing is needed)
    [SerializeField] GameObject buildingCostObj;

    // Icon showing what the building needs, and the three possible sprites
    [SerializeField] Image statusIcon;
    [SerializeField] Sprite repairIcon;
    [SerializeField] Sprite upgradeIcon;
    [SerializeField] Sprite buildIcon;


    // Finds the building, its cost text and its Reactor script (if any)
    void Start()
    {
        parentBuilding = GetComponentInParent<Building>();
        buildingCostText = GetComponentInChildren<TextMeshProUGUI>();
        reactor = parentBuilding.GetComponent<Reactor>();
    }

    // Refreshes the cost and icon
    void Update()
    {
        UpdateCostText();
        UpdateStatusIcon();
    }

    // Shows the energy still needed to build, repair or upgrade
    private void UpdateCostText()
    {
        int currentRepairCost = parentBuilding.RepairCost - parentBuilding.CurrentAmountDeposited;
        int currentBuildCost = parentBuilding.BuildCost - parentBuilding.CurrentAmountDeposited;

        if (parentBuilding.BuildingType == BuildingTypes.Reactor)
        {
            // The Reactor always shows a cost: repair if damaged, otherwise the next upgrade
            buildingCostObj.SetActive(true);
            int currentUpgCost = reactor.upgradeCost - parentBuilding.CurrentAmountDeposited;
            if (parentBuilding.needsRepairs)
            {
                SetCostText(currentRepairCost);
            }
            else
            {
                SetCostText(currentUpgCost);
            }
        }
        else
        {
            if (parentBuilding.IsBuilt && parentBuilding.needsRepairs)
            {
                buildingCostObj.SetActive(true);
                SetCostText(currentRepairCost);
            }
            else if (!parentBuilding.IsBuilt)
            {
                buildingCostObj.SetActive(true);
                SetCostText(currentBuildCost);
            }
            else
            {
                // Built and full health: nothing to show
                buildingCostObj.SetActive(false);
            }
        }
    }

    // Changes the cost text only if the number is different from last time
    private void SetCostText(int cost)
    {
        if (cost == lastShownCost) return;
        lastShownCost = cost;
        buildingCostText.text = cost.ToString();
    }

    // Shows the build, repair or upgrade icon, or hides it
    private void UpdateStatusIcon()
    {
        if (!parentBuilding.IsBuilt && parentBuilding.isShielded)
        {
            statusIcon.gameObject.SetActive(true);
            statusIcon.sprite = buildIcon;
        }
        else if(parentBuilding.IsBuilt && parentBuilding.needsRepairs)
        {
            statusIcon.gameObject.SetActive(true);
            statusIcon.sprite = repairIcon;
        }
        else
        {
            statusIcon.gameObject.SetActive(false);
        }

        // A full-health Reactor shows the upgrade icon
        if (parentBuilding.BuildingType == BuildingTypes.Reactor && parentBuilding.currentHPPercentage >= 100)
        {
            statusIcon.gameObject.SetActive(true);
            statusIcon.sprite = upgradeIcon;
        }
    }
}
