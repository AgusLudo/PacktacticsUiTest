using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GenelarTextTranslader : MonoBehaviour
{
    public string defaultText;
    public LenguageTexts[] options;
    public TextMeshProUGUI targetText;

    void Start()
    {
        UpdateText();
    }

    private void OnEnable()
    {
        UpdateText();
    }
    
    public void UpdateText()
    {
        if (!RecursosPersistentes.instancia) return;
        if (!targetText) return;
        PackTypography.ApplyFont(targetText);
        if(options != null)foreach (LenguageTexts l in options)
        {
            if (l.lenguage == RecursosPersistentes.instancia.myLenguage)
            {
                targetText.text = l.description;
                return;
            }
        }
        targetText.text = defaultText;
    }

    public void LoadOptions(LenguageTexts[] newOptions, string newDefault)
    {
        options = newOptions;
        defaultText = newDefault;
        UpdateText();
    }

    public void ChangeColor(Color newColor)
    {
        if(targetText) targetText.color = newColor;
    }

}
