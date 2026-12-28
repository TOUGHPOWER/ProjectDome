using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using UnityEngine.UI;

public class BuildingUI : MonoBehaviour
{
    private Building parentBuilding;

    // The Reactor script, if this is the Reactor (looked up once in Start)
    private Reactor reactor;

    // Cost shown last time, so the text is only rebuilt when it changes
    private int lastShownCost = int.MinValue;

    [SerializeField] TextMeshProUGUI buildingCostText;
    [SerializeField] GameObject buildingCostObj;
    [SerializeField] Image statusIcon;
    [SerializeField] Sprite repairIcon;
    [SerializeField] Sprite upgradeIcon;
    [SerializeField] Sprite buildIcon;


    // Start is called before the first frame update
    void Start()
    {
        parentBuilding = GetComponentInParent<Building>();
        buildingCostText = GetComponentInChildren<TextMeshProUGUI>();
        reactor = parentBuilding.GetComponent<Reactor>();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateCostText();
        UpdateStatusIcon();
    }

    private void UpdateCostText()
    {
        int currentRepairCost = parentBuilding.RepairCost - parentBuilding.CurrentAmountDeposited;
        int currentBuildCost = parentBuilding.BuildCost - parentBuilding.CurrentAmountDeposited;
        

        if (parentBuilding.BuildingType == BuildingTypes.Reactor)
        {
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

        if (parentBuilding.BuildingType == BuildingTypes.Reactor && parentBuilding.currentHPPercentage >= 100)
        {
            statusIcon.gameObject.SetActive(true);
            statusIcon.sprite = upgradeIcon;
        }
    }
}
