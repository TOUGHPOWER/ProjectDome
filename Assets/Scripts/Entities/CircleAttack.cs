using UnityEngine;

// The player's attack orbs. Enemies read the damage when they touch one.
public class CircleAttack : MonoBehaviour
{
    // Damage dealt to an enemy on hit
    [field:SerializeField] public int damageValue { get; private set; }
}
