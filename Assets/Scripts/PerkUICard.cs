using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PerkUICard : MonoBehaviour
{
    [SerializeField] PerkManager perkManager;
    [SerializeField] TextMeshProUGUI perkCardTitle;
    [SerializeField] Image perkCardIcon;
    [SerializeField] TextMeshProUGUI perkCardDescription;
    public Perk perkToGive {  get; private set; }

    private void Start()
    {
        DisplayNewCard();
    }


    public void DisplayNewCard()
    {
        perkToGive = perkManager.GetRandomPlayerPerk();
        if (perkManager != null)
        {
            perkCardTitle.text = perkToGive.perkName;
            perkCardIcon.sprite = perkToGive.icon;
            perkCardDescription.text = perkToGive.description;
        }

    }
    public void DeliverPerk()
    {
        perkManager.AddPlayerPerk(perkToGive);
        DisplayNewCard();
    }
}
