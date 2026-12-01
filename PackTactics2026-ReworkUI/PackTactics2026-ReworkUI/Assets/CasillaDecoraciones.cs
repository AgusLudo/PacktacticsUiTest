using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CasillaDecoraciones : MonoBehaviour
{
    public MakeNatureObstacles myObstacle;
    public Image imagen;
    public TextMeshProUGUI myText;
    public Slider ingreso;
    public ScrollerManager manager;

    public void Create(MakeNatureObstacles t, ScrollerManager newManager, int amount)
    {
        myObstacle = t;
        imagen.sprite = myObstacle.token.estadisticaslvl0.icono;
        myText.text = myObstacle.token.estadisticaslvl0.razaCriatura;
        
        

        if (ingreso) { ingreso.value = amount; Actualizar(); } 
        manager = newManager;
    }
    public void UpdateSlite()
    {
        int a = 2;

        for (int asistent = 0; asistent < RecursosPersistentes.instancia.generalDex.decorationsDex.Length; asistent++)
        {

            if (ingreso) a = (int)ingreso.value;
            if (myObstacle.token == RecursosPersistentes.instancia.generalDex.decorationsDex[asistent].token) RecursosPersistentes.instancia.playerGeneralResourses.UpdateDecorationCountain(asistent, a, true);
        }
    }

    public void AddMe()
    {
        if (manager)
        {
            int a = 2;
            
            for (int asistent = 0; asistent < RecursosPersistentes.instancia.generalDex.decorationsDex.Length; asistent++)
            {
                
                if (ingreso) a = (int)ingreso.value;
                if (myObstacle.token == RecursosPersistentes.instancia.generalDex.decorationsDex[asistent].token) RecursosPersistentes.instancia.playerGeneralResourses.UpdateDecorationCountain(asistent, a, true);
            }
            manager.AddObstacle(myObstacle, a);
        }
    }

    public void RemoveMe()
    {
        int a = 2;
        for (int asistent = 0; asistent < RecursosPersistentes.instancia.generalDex.decorationsDex.Length; asistent++)
        {

            if (ingreso) a = (int)ingreso.value;
            if (myObstacle.token == RecursosPersistentes.instancia.generalDex.decorationsDex[asistent].token) RecursosPersistentes.instancia.playerGeneralResourses.UpdateDecorationCountain(asistent, a, false);
        }
        manager.currentListObstacle.Remove(this);
        Destroy(this.gameObject);
    }


    public void Actualizar()
    {
        myObstacle.maxObstacles = (int)ingreso.value;
    }
}
