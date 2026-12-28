using UnityEngine;

// Perk that raises the player's max HP (and heals to full)
[CreateAssetMenu(menuName = "ScriptableObject/Perks/IncreasedPlayerMaxHp")]
public class IncreasePlayerMaxHP : Perk
{
    // Max HP added
    public int addAmountMaxHP;

    // Raises the player's max HP
    public override void Apply(PlayerInfo player, Building building = null)
    {
        player.IncreaseMaxHP(addAmountMaxHP);
    }
}
