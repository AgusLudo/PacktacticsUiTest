using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EventMesage : MonoBehaviour
{
    public GenelarTextTranslader eventName;
    public GenelarTextTranslader eventDescription;
    public Image[] eventImage;

    public void LoadMesage(GameEvents newEvent)
    {
        if (newEvent)
        {
            this.gameObject.SetActive(true);
            if (!newEvent.eventIcon)
            {
                foreach (Image i in eventImage)
                {
                    if (i) i.gameObject.SetActive(false);
                }
            }
            else
            {
                foreach (Image i in eventImage)
                {
                    if (i) i.gameObject.SetActive(true);
                    i.sprite = newEvent.eventIcon;
                }
            }
            if (eventName) eventName.LoadOptions(newEvent.RetunrnName(), newEvent.eventName);
            if (eventDescription) eventDescription.LoadOptions(newEvent.ReturnDescription(), newEvent.eventDescription);
        }
        else
        {
            this.gameObject.SetActive(false);
        }
    }
}
