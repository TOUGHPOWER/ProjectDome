using UnityEngine;
using UnityEngine.UI;

// Health bar slider for the player, the Reactor or the shield
public class HealthBar : MonoBehaviour
{
    // Which entity this bar shows (Player, Reactor or Shield)
    [SerializeField] private EntityType entity;

    // The entity found for that type
    private Entity trackedEntity;

    // The slider on this object
    private Slider healthBar;

    // Finds the slider and the entity to show
    void Start()
    {
        healthBar = GetComponent<Slider>();
        trackedEntity = FindTrackedEntity();
    }

    // Shows the entity's health
    void Update()
    {
        if (trackedEntity == null) return;
        healthBar.maxValue = trackedEntity.MaxHealth;
        healthBar.value = trackedEntity.CurrentHealth;
    }

    // Returns the entity matching the chosen type
    private Entity FindTrackedEntity()
    {
        if (entity == EntityType.Player)
        {
            return FindObjectOfType<PlayerInfo>();
        }
        if (entity == EntityType.Reactor)
        {
            return FindObjectOfType<Reactor>().GetComponent<Building>();
        }
        if (entity == EntityType.Shield)
        {
            return FindObjectOfType<Shield>();
        }
        return null;
    }
}
