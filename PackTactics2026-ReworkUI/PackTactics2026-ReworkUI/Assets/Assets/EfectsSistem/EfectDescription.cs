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
        var options = (LenguageTexts[])efects[page].descriptions?.Clone();
        if (options != null)
        {
            for (int i = 0; i < options.Length; i++)
                options[i].description = FormatPoints(options[i].description);
        }
        TextContainer.LoadOptions(options, "");
        if (previousOption) previousOption.SetActive(page > 0);
        if (nextOption) nextOption.SetActive(page + 1 < efects.Length);
        if (effectSymbol) effectSymbol.GetComponent<UnityEngine.UI.Image>().enabled =
            efects[page].factions == null || efects[page].factions.Length == 0;
    }

    internal static string FormatPoints(string text)
    {
        if (string.IsNullOrEmpty(text)) return text;
        const string amount = @"[+-]?\d+(?:[.,]\d+)?";
        const string ap = @"(?:AP|action\s+points?|puntos?\s+de\s+acci[oó�]n)";
        const string dp = @"(?:DP|damage\s+points?|puntos?\s+de\s+da[nñ�]o)";
        // Keep the maximum qualifier when the original sentence places it before the value.
        text = System.Text.RegularExpressions.Regex.Replace(text,
            @"puntos?\s+de\s+acci[oó�]n\s+m[aá�]ximos?\s+en\s+(" + amount + ")",
            "$1 AP máximos", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        text = System.Text.RegularExpressions.Regex.Replace(text,
            @"max\s+action\s+points?\s+in\s+(" + amount + ")", "$1 max AP",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase);
        return System.Text.RegularExpressions.Regex.Replace(text,
            @"(?<!\w)(?:(?<value>" + amount + @")\s+)?(?:(?<max>max)\s+)?(?:(?<ap>" + ap + ")|" + dp + @")\b",
            match => {
                bool action = match.Groups["ap"].Success;
                string value = match.Groups["value"].Success ? match.Groups["value"].Value + " " : "";
                string qualifier = match.Groups["max"].Success ? "max " : "";
                return (action ? "<color=#39DBEC>" : "<color=#FF6666>") + "<b>" + value +
                    qualifier + (action ? "AP" : "DP") + "</b></color>";
            }, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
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
