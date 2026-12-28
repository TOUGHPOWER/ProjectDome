using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Animations;

public abstract class Entity: MonoBehaviour
{
    [field: SerializeField] public int CurrentHealth { get; set; }
    [field: SerializeField] public int MaxHealth { get; set; }

    [field: SerializeField] public List<ScriptableObject> CurrentPerks { get; set; }

    [field: SerializeField] public  int MaxPerkAmount { get; private set; }

    [field: SerializeField] public EntityType entityType { get; private set; }

    private Vector2 RespawnLocation;

    [SerializeField] private Animator entAnimator;
    [SerializeField] private GameObject onDeathDropObject;
    [SerializeField] private GameObject dieVFX;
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
    public virtual void IncreaseMaxHP(int amountToIncrease)
    {
        MaxHealth += amountToIncrease;
        FullHPHeal();
    }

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

    public void Respawn()
    {
        transform.position = RespawnLocation;
        FullHPHeal();
    }

    public void DisableEntity()
    {
        
        switch (entityType)
        {
            case EntityType.Building:
                gameObject.SetActive(false);
                break;
            case EntityType.Shield:
                gameObject.SetActive(false);
                break;
            case EntityType.Reactor:
                gameObject.SetActive(false);
                break;

        }
    }

    public void EnableEntity()
    {
        gameObject.SetActive(true);

        switch (entityType)
        {
            case EntityType.Building:
                SetupHealthValues(MaxHealth);
                break;
            case EntityType.Shield:
                SetupHealthValues(MaxHealth);
                break;
            case EntityType.Reactor:
                SetupHealthValues(MaxHealth);
                break;

        }
    }

    // Handles death for each entity type. Runs only once per death.
    public void Die()
    {
        // An enemy can be hit by two things in the same frame (it's only destroyed
        // at the end of the frame), so skip a second Die() to avoid double drops
        if (isDead) return;
        isDead = true;

        if (!(entityType == EntityType.Building || entityType == EntityType.Reactor || entityType == EntityType.Shield || entityType == EntityType.Player))
        {
            // Show the death effect, then remove it once its animation is done
            GameObject vfx = Instantiate(dieVFX, transform.position, Quaternion.identity);
            Destroy(vfx, DieVFXLifetime);

            Instantiate(onDeathDropObject, transform.position, Quaternion.identity);
        }
        


        switch (entityType)
        {
            case EntityType.Enemy:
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

        }
        
    }

}
