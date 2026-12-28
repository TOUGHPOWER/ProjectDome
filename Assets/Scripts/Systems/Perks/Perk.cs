using UnityEngine;

// Base for all perks. Each perk asset changes the player (or a building) when applied.
public abstract class Perk : ScriptableObject
{
    // Name, description and icon shown to the player
    public string perkName;
    public string description;
    public Sprite icon;

    // Applies the perk's effect
    public abstract void Apply(PlayerInfo player, Building building = null);
}
