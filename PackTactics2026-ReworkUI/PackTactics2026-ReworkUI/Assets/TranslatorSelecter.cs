using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class TranslatorSelecter : MonoBehaviour
{
    // Start is called before the first frame update

    public TMP_Dropdown selecter;

    public void Start()
    {
        if (!selecter) return;
        if (!RecursosPersistentes.instancia) return;
        selecter.value = (int)RecursosPersistentes.instancia.myLenguage;
        Debug.Log("i change lenguage");
        
    }

    public void ChangeLenguage()
    {
        if (!selecter) return;
        if (Lenguage.IsDefined(typeof(Lenguage), selecter.value))
        {
            RecursosPersistentes.instancia.myLenguage = (Lenguage)selecter.value; // Cambia el valor del enum
            RecursosPersistentes.instancia.playerGeneralResourses.UpdateLenguage(RecursosPersistentes.instancia.myLenguage);
            ChangeActiveLenguages();
        }
    }

    public void ChangeActiveLenguages()
    {
        GenelarTextTranslader[] g = FindObjectsOfType<GenelarTextTranslader>();
        foreach (GenelarTextTranslader x in g)
        {
            if (x) x.UpdateText();
        }
    }

}
