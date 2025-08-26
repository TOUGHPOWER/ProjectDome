using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PerkUI : MonoBehaviour
{
    [field:SerializeField] public GameObject perkUIObj {  get; private set; }
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ShowPerks()
    {
        Time.timeScale = 0f;
        perkUIObj.SetActive(true);
        perkUIObj.GetComponent<Animator>().SetBool("ShowPerks",true);
        
    }



    public void UnshowPerkUI()
    {
        Time.timeScale = 1f;
        perkUIObj.GetComponent<Animator>().SetBool("ShowPerks", false);
        
    }

    public void DisablePerkUI()
    {
        perkUIObj.SetActive(false);
    }
}
