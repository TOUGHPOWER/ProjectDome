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
    public virtual void Heal(int amountToIncreaseHP)
    {
        if ((CurrentHealth + amountToIncreaseHP) >= 100)
        {
            CurrentHealth = MaxHealth;
        }
        else
        {
            CurrentHealth += amountToIncreaseHP;
        }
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

    public void FullHPHeal()
    {
        CurrentHealth = MaxHealth;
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

    public void Die()
    {
        if (!(entityType == EntityType.Building || entityType == EntityType.Reactor || entityType == EntityType.Shield || entityType == EntityType.Player))
        {
            Instantiate(dieVFX, transform.position, Quaternion.identity);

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
