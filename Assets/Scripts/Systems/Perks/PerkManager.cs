using System.Collections.Generic;
using UnityEngine;

// Keeps track of the perks the player has (not wired into the game yet)
public class PerkManager : MonoBehaviour
{
    // Perks applied so far
    public List<Perk> activePerks = new List<Perk>();

    // Applies a perk and remembers it
    public void AddPerk(Perk newPerk, PlayerInfo player, Building building = null)
    {
        newPerk.Apply(player, building);
        activePerks.Add(newPerk);
    }
}
