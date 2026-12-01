using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using Unity.VisualScripting;

[System.Serializable]
public struct ChoseFactionEfect
{
    public float multiplier;
    public Faction[] factions;
}

public class EndTurnActionTile : MonoBehaviour
{
    public ChoseFactionEfect[] factionEfectsMultiplier;

    public LenguageTexts[] description;

    virtual public int Ejecutar(Tile my)
    {
        return GivePoints(my);
    }

    virtual public int GivePoints(Tile my)
    {
        if (my.myHex.ownewr != 0)
        {
            BloqueDiccionario nuevo = RecursosPersistentes.instancia.diccionarioEquipos[my.myHex.ownewr];
            nuevo.points += my.pointsGiven;
            if (nuevo.points >= RecursosPersistentes.instancia.maxPoints) nuevo.points = RecursosPersistentes.instancia.maxPoints;
            RecursosPersistentes.instancia.diccionarioEquipos[my.myHex.ownewr] = nuevo;
            if (my.myHex.sceneManager != null)
            {
                //GameObject esta = Instantiate(my.particulaTriel.gameObject, transform.position, transform.rotation);
                //esta.GetComponent<SpecialParticleSpawnSistem>().Seteado(this.transform, my.myHex.sceneManager.puntajeEquipos[my.myHex.ownewr].relative.transform);
            }



            StartCoroutine(my.Shine(0.8f));
        }

        return my.pointsGiven;
    }

    virtual public Efects DevolverTexto(Tile my)
    {
        Efects asister = new Efects();
        asister.myEfects = new OptionFactionEfects[factionEfectsMultiplier.Length];
        for (int i = 0; i < factionEfectsMultiplier.Length; i++)
        {
            asister.myEfects[i].factions = factionEfectsMultiplier[i].factions;
            asister.myEfects[i].descriptions = FilterText(my);
        }
        return asister;
    }

    public virtual LenguageTexts[] FilterText(Tile my)
    {
        LenguageTexts[] asister = new LenguageTexts[description.Length];
        for (int i = 0; i < description.Length; i++)
        {
            asister[i] = description[i];
            asister[i].description = description[i].description.Replace("-money-", $"{my.pointsGiven}");
        }
        return asister;
    }

    public virtual LenguageTexts[] FilterText(int place)
    {
        LenguageTexts[] asister = new LenguageTexts[description.Length];
        for (int i = 0; i < description.Length; i++)
        {
            asister[i] = description[i];
            //asister[i].description = description[i].description.Replace("-money-", $"{my.pointsGiven}");
        }
        return asister;
    }

    public bool CheckArrayInArray(Faction[] tested, Faction[]origin)
    {
        foreach (Faction f in origin)
        {
            if (Array.IndexOf(tested, f) != -1) return true;
        }
        return false;
    }
}
