using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]

public struct MesagesColection
{
    public string defaultText;
    public LenguageTexts[] options;
}

public class MesageBox : MonoBehaviour
{

    public GenelarTextTranslader mesageText;
    public MesagesColection[] mesageLoad;
    public float currentTime;
    public float maxTime;
    int slot = 0;

    public void LoadMesage(MesagesColection[] newMesage)
    {
        Debug.Log("testing sistem");
        mesageLoad = newMesage;
        currentTime = 0;
        slot = 0;
        Charge();
    }

    public void Update()
    {
        currentTime += Time.deltaTime;
        if(currentTime >= maxTime)
        {
            currentTime = 0;
            slot += 1;
            Charge();
        }
    }

    public void Charge()
    {
        if (mesageLoad.Length > slot)
        {
            if (mesageText)
            {
                this.gameObject.SetActive(true);
                mesageText.LoadOptions(mesageLoad[slot].options, mesageLoad[slot].defaultText);
            }
            else
            {
                this.gameObject.SetActive(false);
            }
        }
        else
        {
            this.gameObject.SetActive(false);
        }
    }
}
