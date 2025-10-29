using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PerkManager : MonoBehaviour
{
    private PlayerInfo playerInfo;
    private PerkUI perkUI;

    [field:SerializeField] public List<Perk> playerPerkPool {  get; private set; }

    [field: SerializeField] public List<Perk> buildingPerkPool { get; private set; }

    [field: SerializeField] public List<Perk> activePlayerPerks { get; private set; }

    [field: SerializeField] public List<Perk> activeBuildingPerks { get; private set; }




    private void Start()
    {
        playerInfo = FindObjectOfType<PlayerInfo>();
        perkUI = FindObjectOfType<PerkUI>();
    }


    private void Update()
    {

    }

    public void AddPlayerPerk(Perk newPerk)
    {
        newPerk.Apply(playerInfo);
        activePlayerPerks.Add(newPerk);

        if (perkUI.ReactorPerkUIObj.activeInHierarchy)
        {
            perkUI.UnshowPerkUI();
        }

        if (newPerk.perkName == "Unlock Energy Bolt" || newPerk.perkName == "Unlock Energy Orbs" || newPerk.perkName == "Lens 2.0")
        {
            playerPerkPool.Remove(newPerk);
        }
    }

    public void AddBuildingPerk(Perk newPerk)
    {
        newPerk.Apply(playerInfo);
        activeBuildingPerks.Add(newPerk);
    }

    public Perk GetRandomPlayerPerk()
    {
        return playerPerkPool[Random.Range(0, playerPerkPool.Count)]; 
    }


}
