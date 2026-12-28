using System.Collections.Generic;
using UnityEngine;

// Base class for everything with health: player, enemies, buildings, Reactor and shield
public abstract class Entity: MonoBehaviour
{
    // Health right now
    [field: SerializeField] public int CurrentHealth { get; set; }

    // Highest health this entity can have
    [field: SerializeField] public int MaxHealth { get; set; }

    // Perks this entity has (perk system not wired up yet)
    [field: SerializeField] public List<ScriptableObject> CurrentPerks { get; set; }

    // How many perks this entity can have
    [field: SerializeField] public  int MaxPerkAmount { get; private set; }

    // What this entity is; decides what happens when it dies
    [field: SerializeField] public EntityType entityType { get; private set; }

    // Where the entity goes back to when it respawns (its start position)
    private Vector2 RespawnLocation;

    // Plays the "GetHit" animation when damaged
    [SerializeField] private Animator entAnimator;

    // Pickup spawned when an enemy dies (for example Energy)
    [SerializeField] private GameObject onDeathDropObject;

    // Effect spawned when an enemy dies
    [SerializeField] private GameObject dieVFX;

    // Loads the lose scene when the Reactor dies
    [SerializeField] private SceneLoader sceneLoader;

    // True once Die() has run, so it can't run twice (reset when healed to full)
    private bool isDead;
    public bool IsDead => isDead;

    // Seconds before the death effect is removed (its animation lasts about 0.7 s)
    private const float DieVFXLifetime = 1f;

    // Shared setup for every entity. Subclasses must call base.Start()
    // in their own Start(), otherwise Unity only runs the subclass version.
    protected virtual void Start()
    {
        // Keep the Animator / SceneLoader set in the Inspector, or find one if empty
        if (entAnimator == null) entAnimator = GetComponent<Animator>();
        if (sceneLoader == null) sceneLoader = FindAnyObjectByType<SceneLoader>();

        // Where the entity starts is where it respawns
        RespawnLocation = transform.position;
    }

    // Lowers health and plays the hit animation. Dies at 0 HP.
    public virtual void TakeDamage(int amountToReduceHP)
    {
        entAnimator.SetTrigger("GetHit");
        CurrentHealth -= amountToReduceHP;
        if (CurrentHealth <= 0)
        {
            Die();
        }
    }

    // Adds health without going above MaxHealth
    public virtual void Heal(int amountToIncreaseHP)
    {
        CurrentHealth = Mathf.Min(CurrentHealth + amountToIncreaseHP, MaxHealth);
    }

    // Lowers max health. Dies if it would reach 0.
    public virtual void ReduceMaxHP(int amountToReduce)
    {
        if ((MaxHealth - amountToReduce) <= 0)
        {
            Die();
        }
        else
        {
            MaxHealth -= amountToReduce;
            // Current health can't be above the new max
            CurrentHealth = Mathf.Min(CurrentHealth, MaxHealth);
        }
    }

    // Raises max health and heals to full
    public virtual void IncreaseMaxHP(int amountToIncrease)
    {
        MaxHealth += amountToIncrease;
        FullHPHeal();
    }

    // Sets max health and heals to full
    public virtual void SetupHealthValues(int entityMaxHealth)
    {
        MaxHealth = entityMaxHealth;
        FullHPHeal();
    }

    // Sets health to max. An entity at full health is alive again.
    public void FullHPHeal()
    {
        CurrentHealth = MaxHealth;
        isDead = false;
    }

    // Moves back to the start position with full health
    public void Respawn()
    {
        transform.position = RespawnLocation;
        FullHPHeal();
    }

    // Turns off buildings, the Reactor and the shield (the player and enemies stay on)
    public void DisableEntity()
    {
        if (entityType == EntityType.Player || entityType == EntityType.Enemy) return;
        gameObject.SetActive(false);
    }

    // Turns the entity on. Buildings, the Reactor and the shield also heal to full.
    public void EnableEntity()
    {
        gameObject.SetActive(true);

        if (entityType == EntityType.Player || entityType == EntityType.Enemy) return;
        SetupHealthValues(MaxHealth);
    }

    // Handles death for each entity type. Runs only once per death.
    public void Die()
    {
        // An enemy can be hit by two things in the same frame (it's only destroyed
        // at the end of the frame), so skip a second Die() to avoid double drops
        if (isDead) return;
        isDead = true;

        switch (entityType)
        {
            case EntityType.Enemy:
                // Show the death effect, then remove it once its animation is done
                GameObject vfx = Instantiate(dieVFX, transform.position, Quaternion.identity);
                Destroy(vfx, DieVFXLifetime);

                // Drop a pickup and remove the enemy
                Instantiate(onDeathDropObject, transform.position, Quaternion.identity);
                Destroy(gameObject);
                break;
            case EntityType.Player:
                Respawn();
                break;
            case EntityType.Shield:
                DisableEntity();
                break;
            case EntityType.Reactor:
                sceneLoader.LoadLoseScene();
                break;
            // Buildings: Building.Update shows the destroyed sprite
        }
    }

}
