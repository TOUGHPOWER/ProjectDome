using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/Perks/Increase Attack Range")]
public class IncAttackRange : Perk
{
    [SerializeField] private float amountToIncAttackRange;
    public override void Apply(PlayerInfo player, Building building = null)
    {
        if (player.GetComponentInChildren<PerkAttackEnabler>().energyBoltObj.activeInHierarchy)
        {
            player.GetComponentInChildren<PerkAttackEnabler>().energyBoltObj.GetComponent<EnergyBolt>().IncreaseAttackRange(amountToIncAttackRange);
        }

        if (player.GetComponentInChildren<PerkAttackEnabler>().droneObj.activeInHierarchy)
        {
            player.GetComponentInChildren<PerkAttackEnabler>().droneObj.GetComponent<Drone>().IncreaseAttackRange(amountToIncAttackRange);
        }

        if (player.GetComponentInChildren<PerkAttackEnabler>().energyOrbObj.activeInHierarchy)
        {
            player.GetComponentInChildren<PerkAttackEnabler>().energyOrbObj.transform.localScale = 
                new Vector3(player.GetComponentInChildren<PerkAttackEnabler>().energyOrbObj.transform.localScale.x + (amountToIncAttackRange*0.1f),
                player.GetComponentInChildren<PerkAttackEnabler>().energyOrbObj.transform.localScale.y + (amountToIncAttackRange * 0.1f));
        }

    }
}
