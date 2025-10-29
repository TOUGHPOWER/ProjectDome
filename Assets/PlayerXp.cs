using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerXp : MonoBehaviour
{
    private PerkUI perkUI;

    [field: SerializeField] public int CurrentPlayerXp { get; private set; }

    [field: SerializeField] public int MaxPlayerXp { get; private set; }

    [field: SerializeField] public int StartingXpToUpgr { get; private set; }

    [field: SerializeField] public int CurrentXpToUpgr { get; private set; }

    [field: SerializeField] public float IncXpToUpgPercent { get; private set; }

    [field: SerializeField] public int CurrentLevel { get; private set; }

    [field: SerializeField] public int MaxLevel { get; private set; }


    // Start is called before the first frame update
    void Start()
    {
        CurrentXpToUpgr = StartingXpToUpgr;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    /// <summary>
    /// Adds an XP amount to the Current Player XP
    /// </summary>
    /// <param name="amountToAdd"></param>
    public void AddPlayerXp(int amountToAdd)
    {
        if (CurrentPlayerXp + amountToAdd < MaxPlayerXp)
        {
            CurrentPlayerXp += amountToAdd;

            if (CurrentPlayerXp >= CurrentXpToUpgr)
            {
                UpgradeLevel();
            }
        }
        else
        {
            CurrentPlayerXp = MaxPlayerXp;
        }

    }

    /// <summary>
    /// Increases Player Level and next XP cost to upgrade
    /// </summary>
    private void UpgradeLevel()
    {
        if (CurrentLevel < MaxLevel)
        {
            if (CurrentPlayerXp >= CurrentXpToUpgr)
            {
                CurrentLevel++;
                CurrentXpToUpgr += CurrentXpToUpgr + Mathf.RoundToInt(CurrentXpToUpgr * IncXpToUpgPercent);
                //Show Perk Screen
                perkUI.ShowPerks("player");
            }

        }
    }
}
