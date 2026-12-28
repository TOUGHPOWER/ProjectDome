using UnityEngine;

// The Reactor's shield. Buildings inside it can be built.
public class Shield : Entity
{
    [Header("Class Variables")]
    // Shield health at the start of the game
    [SerializeField] int startingMaxHP;

    // Sets the starting health
    protected override void Start()
    {
        base.Start(); // runs the shared Entity setup first (respawn point, animator, scene loader)
        SetupHealthValues(startingMaxHP);
    }
}
