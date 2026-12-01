using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ShowFactionMenue : MonoBehaviour
{
    public Kingdoms savedKingdom;
    public Image sprite;
    public FillSlidersBeginingTeam manageSliders;
    public Sprite defaultSprite;
    public void LoadFaction(Kingdoms newKingdom, FillSlidersBeginingTeam newmanager)
    {
        if (newmanager) manageSliders = newmanager;
        if (newKingdom)
        {

            savedKingdom = newKingdom;
            sprite.sprite = newKingdom.factionIcon;

        }
        this.gameObject.SetActive(savedKingdom);


    }

    public void choseFaction()
    {
        if (manageSliders) manageSliders.ChoseFactionForSlot(savedKingdom);
    }
}
