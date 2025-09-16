using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/Perks/IncreasePlayerAttackRate")]
public class IncPlayerAtkRate : Perk
{
    [SerializeField] private float secondsToDecrease;
    public override void Apply(PlayerInfo player, Building building = null)
    {
        if (player.GetComponentInChildren<PerkAttackEnabler>().energyBoltObj.activeInHierarchy)
        {
            player.GetComponentInChildren<PerkAttackEnabler>().energyBoltObj.GetComponent<EnergyBolt>().IncreaseFireRate(secondsToDecrease);
        }

        if (player.GetComponentInChildren<PerkAttackEnabler>().droneObj.activeInHierarchy)
        {
            player.GetComponentInChildren<PerkAttackEnabler>().droneObj.GetComponent<Drone>().IncreaseFireRate(secondsToDecrease);
        }

    }
}
