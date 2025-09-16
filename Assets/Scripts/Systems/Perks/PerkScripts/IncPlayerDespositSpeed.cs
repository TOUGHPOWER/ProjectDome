using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/Perks/IncreasedPlayerDespositSpeed")]
public class IncPlayerDespositSpeed : Perk
{
    public float secondsToRemove;
   
    public override void Apply(PlayerInfo player, Building building = null)
    {
        player.DespositRate -= secondsToRemove;
    }
}
