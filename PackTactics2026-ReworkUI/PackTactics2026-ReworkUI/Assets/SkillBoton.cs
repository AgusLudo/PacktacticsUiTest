using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;

[Serializable]
public struct Displayer
{
    public Image displayBack;
    public TextMeshProUGUI displayText;
}

public class SkillBoton : MonoBehaviour
{
    public Image thisImagen;
    public Button thisButton;
    public GenelarTextTranslader skillName;
    public Displayer showBasicCost;
    public Displayer showSpecialCost;
    public Displayer showEfectValue;
    public int slotID;
    public Color[] colors;
    public GameObject chosenFeedBack;

    public void UpdateColor(bool canUse)
    {
        if (canUse)
        {
            if (colors.Length >= 2)
            { thisButton.image.color = colors[1]; }
        }else
        {
            if (colors.Length >= 1)
                { thisButton.image.color = colors[0]; }
        }
        
    }

    public void Displayer(FichaEnMapa usar)
    {
        (bool basicCostBool, bool specialCostBool, bool showtBool) = usar.myStats.misHabilidades[slotID].ReturnDisplayers();
        if (basicCostBool)
        {
            if (showBasicCost.displayBack != null && showBasicCost.displayText != null)
            {
                (showBasicCost.displayBack.sprite, showBasicCost.displayText.text) = usar.myStats.misHabilidades[slotID].ReturnBasiCost(usar);
                showBasicCost.displayBack.gameObject.SetActive(true);
                showBasicCost.displayText.gameObject.SetActive(true);
            }
            else
            {
                if (showBasicCost.displayBack != null) showBasicCost.displayBack.gameObject.SetActive(false);
                if (showBasicCost.displayText != null) showBasicCost.displayText.gameObject.SetActive(false);
            }
        }
        else
        {
            if (showBasicCost.displayBack != null) showBasicCost.displayBack.gameObject.SetActive(false);
            if (showBasicCost.displayText != null) showBasicCost.displayText.gameObject.SetActive(false);
        }

        if (specialCostBool)
        {
            if (showSpecialCost.displayBack != null && showSpecialCost.displayText != null)
            {
                (showSpecialCost.displayBack.sprite, showSpecialCost.displayText.text) = usar.myStats.misHabilidades[slotID].ReturnSpecialCost(usar);
                showSpecialCost.displayBack.gameObject.SetActive(true);
                showSpecialCost.displayText.gameObject.SetActive(true);
            }
            else
            {
                if (showSpecialCost.displayBack != null) showSpecialCost.displayBack.gameObject.SetActive(false);
                if (showSpecialCost.displayText != null) showSpecialCost.displayText.gameObject.SetActive(false);
            }
        }
        else
        {
            if (showSpecialCost.displayBack != null) showSpecialCost.displayBack.gameObject.SetActive(false);
            if (showSpecialCost.displayText != null) showSpecialCost.displayText.gameObject.SetActive(false);
        }

        if (showtBool)
        {
            if (showEfectValue.displayBack != null && showEfectValue.displayText != null)
            {
                (showEfectValue.displayBack.sprite, showEfectValue.displayText.text, showEfectValue.displayBack.color) = usar.myStats.misHabilidades[slotID].ReturnshowEfectValue(usar);
                showEfectValue.displayBack.gameObject.SetActive(true);
                showEfectValue.displayText.gameObject.SetActive(true);
            }
            else
            {
                if (showEfectValue.displayBack != null) showEfectValue.displayBack.gameObject.SetActive(false);
                if (showEfectValue.displayText != null) showEfectValue.displayText.gameObject.SetActive(false);
            }
        }
        else
        {
            if (showEfectValue.displayBack != null) showEfectValue.displayBack.gameObject.SetActive(false);
            if (showEfectValue.displayText != null) showEfectValue.displayText.gameObject.SetActive(false);
        }

        if (skillName != null)
        {
            skillName.LoadOptions(usar.myStats.misHabilidades[slotID].DevolverNombre(usar), "");
        }

        if (thisButton != null)
        {
            thisButton.image.sprite = usar.myStats.misHabilidades[slotID].ReturnButtonSprite();
        }

        if (thisImagen != null)
        {
            thisImagen.sprite = usar.myStats.misHabilidades[slotID].DevolverImagen();
        }

    }

    public void SelectSkill(bool chosed)
    {
        if (chosenFeedBack) chosenFeedBack.SetActive(chosed);
    }
}
