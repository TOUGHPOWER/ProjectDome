using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shield : Entity
{
    [Header("Class Variables")]
    [SerializeField] int startingMaxHP;
    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start(); // runs the shared Entity setup first (respawn point, animator, scene loader)
        SetupHealthValues(startingMaxHP);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    
}
