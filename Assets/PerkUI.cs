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
        
        perkUIObj.SetActive(true);
        perkUIObj.GetComponent<Animator>().SetBool("ShowPerks",true);
        Time.timeScale = 0f;
    }



    public void UnshowPerkUI()
    {
        perkUIObj.GetComponent<Animator>().SetBool("ShowPerks", false);
        Time.timeScale = 1f;
    }

    public void DisablePerkUI()
    {
        perkUIObj.SetActive(false);
    }
}
