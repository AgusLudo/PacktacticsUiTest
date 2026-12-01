using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CasillaDeOpciones : MonoBehaviour
{
    public Tile mytileTipe;
    public Image imagen;
    public TextMeshProUGUI myText;
    public Slider rate;
    public ScrollerManager manager;

    public void Create(Tile t, ScrollerManager newManager, int amount)
    {
        mytileTipe = t;
        imagen.sprite = mytileTipe.myIcon;
        myText.text = mytileTipe.tileName;
        if(rate)rate.value = 2;
        manager = newManager;
        if (rate) rate.value = amount;
    }

    public void UpdateSlite()
    {
        int a = 2;
        for (int asistent = 0; asistent < RecursosPersistentes.instancia.generalDex.tileDex.Length; asistent++)
        {
            if (rate) a = (int)rate.value;
            if (mytileTipe == RecursosPersistentes.instancia.generalDex.tileDex[asistent]) RecursosPersistentes.instancia.playerGeneralResourses.UpdateTileCountain(asistent, a, true);
        }
    }

    public void AddMe()
    {
        if (manager)
        {
            int a = 2;
            for (int asistent = 0; asistent < RecursosPersistentes.instancia.generalDex.tileDex.Length; asistent++)
            {
                if (rate) a = (int)rate.value;
                if (mytileTipe == RecursosPersistentes.instancia.generalDex.tileDex[asistent]) RecursosPersistentes.instancia.playerGeneralResourses.UpdateTileCountain(asistent, a, true);
            }
            manager.AddTile(mytileTipe, a);
        }
    }

    public void RemoveMe()
    {
        for (int asistent = 0; asistent < RecursosPersistentes.instancia.generalDex.tileDex.Length; asistent++)
        {
            int a = 2;
            if (rate) a = (int)rate.value;
            if (mytileTipe == RecursosPersistentes.instancia.generalDex.tileDex[asistent]) RecursosPersistentes.instancia.playerGeneralResourses.UpdateTileCountain(asistent, a, false);
        }
        manager.currentList.Remove(this);
        Destroy(this.gameObject);
    }

}
