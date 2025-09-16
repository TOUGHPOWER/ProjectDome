using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/Perks/IncreasedPlayerMoveSpeed")]
public class IncreasePlayerMoveSpeed : Perk
{
    public float addAmountMoveModifier;

    public override void Apply(PlayerInfo player, Building building = null)
    {
        player.GetComponent<PlayerMovement>().IncreasePlayerSpeed(addAmountMoveModifier);
    }


}
