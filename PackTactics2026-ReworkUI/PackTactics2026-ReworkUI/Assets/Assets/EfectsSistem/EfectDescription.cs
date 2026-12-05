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
        var translations = (LenguageTexts[])efects[page].descriptions?.Clone();
        if (translations != null)
        {
            for (int i = 0; i < translations.Length; i++)
                translations[i].description = FormatTerrainText(translations[i].description);
        }
        TextContainer.LoadOptions(translations, "");
        if (previousOption) previousOption.SetActive(page > 0);
        if (nextOption) nextOption.SetActive(page + 1 < efects.Length);
        if (effectSymbol) effectSymbol.GetComponent<UnityEngine.UI.Image>().enabled =
            efects[page].factions == null || efects[page].factions.Length == 0;
    }

    private static string FormatTerrainText(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        const string ap = "<color=#52DBFF><u>AP</u></color>";
        string plain = System.Text.RegularExpressions.Regex.Replace(text, "</?b>", "").Trim();
        var match = System.Text.RegularExpressions.Regex.Match(plain,
            @"^Otorga\s*\(Puntos de acci.n m.ximos en ([-+]?\d+),\s*por (\d+) turnos?\) al inicio del turno\.?$",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        if (match.Success)
        {
            string amount = match.Groups[1].Value;
            if (!amount.StartsWith("-") && !amount.StartsWith("+")) amount = "+" + amount;
            string duration = match.Groups[2].Value;
            return "Al inicio del turno\n" + amount + " " + ap + " máximos\nDurante " +
                duration + (duration == "1" ? " turno" : " turnos");
        }
        return System.Text.RegularExpressions.Regex.Replace(text, @"puntos de acci.n|action points|\bAP\b", ap,
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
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
