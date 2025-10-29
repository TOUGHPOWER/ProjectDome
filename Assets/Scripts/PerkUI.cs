using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerkUI : MonoBehaviour
{
    [field:SerializeField] public GameObject ReactorPerkUIObj {  get; private set; }

    [field: SerializeField] public GameObject PlayerPerkUIObj { get; private set; }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    /// <summary>
    /// Show the perk menu of the respective entity selected in the parameter
    /// </summary>
    /// <param name="nameOfEntity">Name of the entity ("Player" or "Reactor") that will receive perks</param>
    public void ShowPerks(string nameOfEntity)
    {
        Time.timeScale = 0f;

        if (nameOfEntity.ToLower() == "player")
        {
            PlayerPerkUIObj.SetActive(true);
            PlayerPerkUIObj.GetComponent<Animator>().SetBool("ShowPerks", true);
        }
        else if (nameOfEntity.ToLower() == "reactor")
        {
            ReactorPerkUIObj.SetActive(true);
            ReactorPerkUIObj.GetComponent<Animator>().SetBool("ShowPerks", true);
        }
        
        
    }



    public void UnshowPerkUI()
    {
        Time.timeScale = 1f;
        ReactorPerkUIObj.GetComponent<Animator>().SetBool("ShowPerks", false);
        
    }

    public void DisablePerkUI()
    {
        ReactorPerkUIObj.SetActive(false);
    }


}
