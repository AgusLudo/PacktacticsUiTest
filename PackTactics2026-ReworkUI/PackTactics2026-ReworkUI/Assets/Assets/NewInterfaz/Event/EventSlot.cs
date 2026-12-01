using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EventSlot : MonoBehaviour
{
    public GameEvents myEvent;
    public Image imagen;
    public TextMeshProUGUI myText;
    public Slider ingreso;
    public ScrollerManager manager;

    public void Create(GameEvents newEvent, ScrollerManager newManager, int amount)
    {
        myEvent = newEvent;
        imagen.sprite = myEvent.eventIcon;
        myText.text = myEvent.eventName;



        if (ingreso) { ingreso.value = amount;}
        manager = newManager;
    }

    public void UpdateSlite()
    {
        int a = 2;
        if (ingreso) a = (int)ingreso.value;
        for (int asistent = 0; asistent < RecursosPersistentes.instancia.generalDex.eventsDex.Length; asistent++)
        {
            if (myEvent == RecursosPersistentes.instancia.generalDex.eventsDex[asistent]) RecursosPersistentes.instancia.playerGeneralResourses.UpdateEventCountain(asistent, a, true);
        }
    }

    public void AddMe()
    {
        if (manager)
        {
            int a = 2;
            if (ingreso) a = (int)ingreso.value;
            manager.AddEvent(myEvent, a);
            for (int asistent = 0; asistent < RecursosPersistentes.instancia.generalDex.eventsDex.Length; asistent++)
            {
                if (myEvent == RecursosPersistentes.instancia.generalDex.eventsDex[asistent]) RecursosPersistentes.instancia.playerGeneralResourses.UpdateEventCountain(asistent, a, true);
            }
        }
    }

    public void RemoveMe()
    {
        for (int asistent = 0; asistent < RecursosPersistentes.instancia.generalDex.eventsDex.Length; asistent++)
        {
            int a = 2;
            if (ingreso) a = (int)ingreso.value;
            if (myEvent == RecursosPersistentes.instancia.generalDex.eventsDex[asistent]) RecursosPersistentes.instancia.playerGeneralResourses.UpdateEventCountain(asistent, a, false);
        }
        manager.currentListEvents.Remove(this);
        Destroy(this.gameObject);
    }

}
