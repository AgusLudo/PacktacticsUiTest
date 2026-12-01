using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;
using Unity.VisualScripting;
//using static UnityEditor.Experimental.AssetDatabaseExperimental.AssetDatabaseCounters;

public class QuestDataDisplay : MonoBehaviour
{
    public Button myButon;
    public GenelarTextTranslader display;
    public Image alarmSignal;

    public void ButonAction()
    {
        if (!display) { gameObject.SetActive(false); return; }
        gameObject.SetActive(!gameObject.activeSelf);
    }

    public void LoadMesage(StarsChalenge chalenge)
    {
        Debug.Log("alert1");
        if (!chalenge.Conditions.Any() || !display)
        {
            gameObject.SetActive(false);
            if (myButon) { myButon.gameObject.SetActive(false); }
            if (alarmSignal) { alarmSignal.gameObject.SetActive(false); }
            return;
        }
        string generalDescription = "";
        LenguageTexts[] newDescriptionTranslated = new LenguageTexts[0];
        Debug.Log("alert2");

        string asist = "";
        LenguageTexts[] asisterArray= new LenguageTexts[0];
        int count = 0;
        foreach (AndCondition a in chalenge.Conditions)
        {
            
            (asisterArray, asist) = a.ReturnConditionDescrition();
            generalDescription = $"{generalDescription} \n{asist}";

            foreach (LenguageTexts L in asisterArray)
            {
                count = 0;
                for (int i = 0; i < newDescriptionTranslated.Length; i++)
                {
                    if (newDescriptionTranslated[i].lenguage == L.lenguage)
                    {
                        newDescriptionTranslated[i].description = $"{newDescriptionTranslated[i].description} \n{L.description}";
                        count++;
                    }
                }
                if(count <= 0)
                {
                    LenguageTexts[] cloner = new LenguageTexts[newDescriptionTranslated.Length +1];
                    for (int i = 0;i < newDescriptionTranslated.Length; i++)
                    {
                        cloner[i] = newDescriptionTranslated[i];
                    }
                    cloner[newDescriptionTranslated.Length] = L;
                    count = 0;
                    newDescriptionTranslated = cloner;
                }
            }
        }
        display.LoadOptions(newDescriptionTranslated, generalDescription);

        
        if (myButon)  myButon.gameObject.SetActive(true);
        if (alarmSignal) alarmSignal.gameObject.SetActive(true);
    }
}
