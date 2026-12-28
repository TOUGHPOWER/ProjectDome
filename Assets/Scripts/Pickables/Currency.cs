using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Currency : MonoBehaviour
{
    [SerializeField] PlayerInfo playerInfo;
    [SerializeField] Currencies currencyType;
    [SerializeField] Sprite currencyObjectSprite;
    [SerializeField] int minValue;
    [SerializeField] int maxValue;

    // Start is called before the first frame update
    void Start()
    {
       playerInfo = FindAnyObjectByType<PlayerInfo>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void AddCurrency(int amount) 
    {
        if (currencyType == Currencies.Energy) 
        {
            playerInfo.CurrentNumEnergy += amount;
        }
        else if (currencyType == Currencies.Crystal)
        {
            playerInfo.CurrentNumCrystals += amount;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            // +1 because Random.Range with ints never returns the max value
            AddCurrency(Random.Range(minValue, maxValue + 1));
            Destroy(gameObject);
        }
    }
}
