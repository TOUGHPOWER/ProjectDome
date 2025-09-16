using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerkAttackEnabler : MonoBehaviour
{
    [field:SerializeField] public GameObject energyBoltObj {  get; private set; }
    [field: SerializeField] public GameObject droneObj { get; private set; }
    [field: SerializeField] public GameObject energyOrbObj { get; private set; }

    // Start is called before the first frame update
    void Start()
    {
        DisablePlayerAttacks();
        EnablePlayerAttack("Drone");
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void EnablePlayerAttack(string attackObjName)
    {
        switch (attackObjName)
        {
            case "Drone":
                droneObj.SetActive(true);
                break;
            case "EnergyBolt":
                energyBoltObj.SetActive(true);
                break;
            case "EnergyOrb":
                energyOrbObj.SetActive(true);
                break;
            default:
                break;
        }
    }

    private void DisablePlayerAttacks()
    {
        droneObj.SetActive(false);
        energyBoltObj.SetActive(false);
        energyOrbObj.SetActive(false);
    }


}
