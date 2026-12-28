using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Target : MonoBehaviour
{
    // What kind of thing this target is (enemies choose by type)
    public EntityType targetType;

    // Every active target in the scene. Enemies read this list
    // instead of searching the whole scene.
    public static readonly List<Target> All = new List<Target>();

    // Added to the list when the object or component turns on
    private void OnEnable()
    {
        All.Add(this);
    }

    // Removed when it turns off or is destroyed, so enemies stop choosing it
    private void OnDisable()
    {
        All.Remove(this);
    }
}
