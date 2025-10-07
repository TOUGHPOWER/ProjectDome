using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Currency : MonoBehaviour
{
    [SerializeField] PlayerInfo playerInfo;
    private PlayerSounds pickableSounds;
    [SerializeField] Currencies currencyType;
    [SerializeField] Sprite currencyObjectSprite;
    [SerializeField] int minValue;
    [SerializeField] int maxValue;

    // Start is called before the first frame update
    void Start()
    {
       playerInfo = FindAnyObjectByType<PlayerInfo>();
       pickableSounds = playerInfo.GetComponent<PlayerSounds>();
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
            playerInfo.CurrentNumScrap += amount;
        }

        pickableSounds.PlayPickUpSfx();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.tag == "Player")
        {
            AddCurrency(Random.Range(minValue,maxValue));
            Destroy(gameObject);
        }
    }
}
