using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWorldUI : MonoBehaviour
{
    [SerializeField] GameObject depositText;
    // Start is called before the first frame update
    void Start()
    {
        UnShowDepositText();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void ShowDepositText()
    {
        depositText.SetActive(true);
    }

    public void UnShowDepositText()
    {
        depositText.SetActive(false);
    }
}
