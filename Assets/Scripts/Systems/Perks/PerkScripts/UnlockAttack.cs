using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "ScriptableObject/Perks/Unlock")]
public class UnlockAttack : Perk
{
    [SerializeField] private string attackNameToUnlock;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public override void Apply(PlayerInfo player, Building building = null)
    {
        player.gameObject.GetComponentInChildren<PerkAttackEnabler>().EnablePlayerAttack(attackNameToUnlock);
    }
}
