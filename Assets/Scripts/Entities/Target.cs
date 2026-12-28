using System.Collections.Generic;
using UnityEngine;

// Marks an object that enemies can choose to attack
public class Target : MonoBehaviour
{
    // What kind of thing this target is (enemies choose by type)
    public EntityType targetType;

    // Every active target in the scene. Enemies read this list
    // instead of searching the whole scene.
    public static readonly List<Target> All = new List<Target>();

    // This target's Rigidbody2D, if it has one (looked up once)
    private Rigidbody2D rb;

    // Where enemies should head: the Rigidbody2D position if there is one, otherwise the transform
    public Vector3 Position
    {
        get
        {
            if (rb != null) return rb.position;
            return transform.position;
        }
    }

    // Added to the list when the object or component turns on
    private void OnEnable()
    {
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        All.Add(this);
    }

    // Removed when it turns off or is destroyed, so enemies stop choosing it
    private void OnDisable()
    {
        All.Remove(this);
    }
}
