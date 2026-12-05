using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

[System.Serializable]
public struct OptionFactionEfects
{
    public Faction[] factions;
    public LenguageTexts[] descriptions;
}
[System.Serializable]
public struct Efects
{
    public OptionFactionEfects[] myEfects;
}

public class EfectDescription : MonoBehaviour
{
    public FactionPullContainer iconsShower;
    public GenelarTextTranslader TextContainer;
    public OptionFactionEfects[] efects;
    public int page;
    [SerializeField] private GameObject previousOption;
    [SerializeField] private GameObject nextOption;
    [SerializeField] private GameObject effectSymbol;

    public void LoadEfects(OptionFactionEfects[] newEfects)
    {
        if (newEfects == null)
        {
            this.gameObject.SetActive(false);
            return;
        };
        if(newEfects.Length <= 0)
        {
            this.gameObject.SetActive(false);
            return;
        }
        efects = newEfects;
        page = 0;
        if(!iconsShower || !TextContainer)
        {
            this.gameObject.SetActive(false);
            return;
        }
        ChargeData();
        Activate();
    }

    public void changePage(int move)
    {
        if (efects.Length < 1) return;
        page += move;
        ClampPage();
        ChargeData();


    }

    public void ChargeData()
    {
        if (efects.Length < 1) return;
        ClampPage();
        iconsShower.LoadPull(efects[page].factions);
        TextContainer.LoadOptions(efects[page].descriptions, "");
        if (previousOption) previousOption.SetActive(page > 0);
        if (nextOption) nextOption.SetActive(page + 1 < efects.Length);
        if (effectSymbol) effectSymbol.GetComponent<UnityEngine.UI.Image>().enabled =
            efects[page].factions == null || efects[page].factions.Length == 0;
    }

    public void ClampPage()
    {
        if (page < 0) page = 0;
        if (page >= efects.Length) page = efects.Length - 1;
    }

    public void DisableGroup()
    {
        this.gameObject.SetActive(false);
    }

    public void Activate()
    {
        this.gameObject.SetActive(true);
    }
}
