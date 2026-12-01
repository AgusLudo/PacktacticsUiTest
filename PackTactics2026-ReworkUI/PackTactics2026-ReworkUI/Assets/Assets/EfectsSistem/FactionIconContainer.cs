using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FactionIconContainer : MonoBehaviour
{
    public Image factionIcon;
    public Faction myFaction;
    
    public void UpdateIcon(Faction newFaction)
    {
        if (!newFaction)
        {
            this.gameObject.SetActive(false);
            return;
        }
        if (!factionIcon)
        {
            this.gameObject.SetActive(false);
            return;
        }
        this.gameObject.SetActive(true);
        myFaction = newFaction;
        factionIcon.sprite = myFaction.factionIcon;
    }

    public void Activate()
    {
        if (!factionIcon)
        {
            this.gameObject.SetActive(false);
            return;
        }
        this.gameObject.SetActive(true);

    }

    public void Disactivate()
    {
        this.gameObject.SetActive(false);
    }

}
