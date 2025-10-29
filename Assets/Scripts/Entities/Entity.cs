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
    private void Start()
    {
        entAnimator = GetComponent<Animator>();
        RespawnLocation = transform.position;
        sceneLoader = FindAnyObjectByType<SceneLoader>();

    }

    public virtual void TakeDamage(int amountToReduceHP)
    {
        entAnimator.SetTrigger("GetHit");
        CurrentHealth -= amountToReduceHP;
        if (CurrentHealth <= 0) 
        {

            EntityDie();
            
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
            EntityDie();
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
                CurrentHealth = 0;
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
                FullHPHeal();
                break;
            case EntityType.Reactor:
                SetupHealthValues(MaxHealth);
                break;

        }
    }

    public void EntityDie()
    {
        if (!(entityType == EntityType.Building || entityType == EntityType.Reactor || entityType == EntityType.Shield || entityType == EntityType.Player))
        {
            Instantiate(dieVFX, transform.position, Quaternion.identity);

            Instantiate(onDeathDropObject, transform.position, Quaternion.identity);
        }
        


        switch (entityType)
        {
            case EntityType.Enemy:
                GetComponent<BaseEnemy>().Invoke("OnDeath",0f);
                break;
            case EntityType.Player:
                sceneLoader.LoadLoseScene();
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
