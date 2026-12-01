using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class DamageOverMe : EndTurnActionTile
{
    public int damage;
    public GameObject particles;
    public string soundName;

    public Faction[] inmuneFactions;
    public Faction[] vulnerableFactions;
    public int criticValue;
    override public int Ejecutar(Tile my)
    {
        Damage(my);
        return 0;
    }

    virtual public void Damage(Tile my)
    {
        if (my.myHex.objectOverMe)
        {
            foreach (ChoseFactionEfect fact in factionEfectsMultiplier)
            {
                if (CheckArrayInArray(my.myHex.objectOverMe.myStats.miOrigen.estadisticaslvl0.myFactions, fact.factions))
                {
                    if(fact.multiplier * damage <= 0)
                    {
                        my.myHex.objectOverMe.GetHeal((int)(fact.multiplier * damage));
                    }
                    else
                    {
                        FindObjectOfType<AudioManager>().Play(soundName);
                        Instantiate(particles, my.myHex.objectOverMe.transform.position, my.myHex.objectOverMe.transform.rotation);
                        my.myHex.objectOverMe.TakeDamage((int)(fact.multiplier * damage), 0);
                    }
                    return;
                }
            }
            if (damage <= 0)
            {
                my.myHex.objectOverMe.GetHeal((int)(damage));
            }
            else
            {
                FindObjectOfType<AudioManager>().Play(soundName);
                Instantiate(particles, my.myHex.objectOverMe.transform.position, my.myHex.objectOverMe.transform.rotation);
                my.myHex.objectOverMe.TakeDamage((int)(damage), 0);
            }
            
        }
    }

    override public Efects DevolverTexto(Tile my)
    {
        Efects asister = new Efects();
        asister.myEfects = new OptionFactionEfects[factionEfectsMultiplier.Length+1];
        for (int i = 0; i < factionEfectsMultiplier.Length; i++)
        {
            asister.myEfects[i].factions = factionEfectsMultiplier[i].factions;
            asister.myEfects[i].descriptions = FilterText(i);
        }
        asister.myEfects[factionEfectsMultiplier.Length].factions = new Faction[0];
        asister.myEfects[factionEfectsMultiplier.Length].descriptions = FillDefault();
        return asister;
        //return $"Causa <b>{my.pointsGiven} puntos de daño</b> a la unidad sobre el espacio al <b>inicio del turno del propietario</b>.";
    }

    public LenguageTexts[] FillDefault()
    {
        LenguageTexts[] asister = new LenguageTexts[description.Length];
        for (int i = 0; i < description.Length; i++)
        {
            asister[i] = description[i];
            asister[i].description = asister[i].description.Replace("-damage-", $"{damage}");

        }
        return asister;
    }

    

    public override LenguageTexts[] FilterText(int place)
    {
        LenguageTexts[] asister = new LenguageTexts[description.Length];
        for (int i = 0; i < description.Length; i++)
        {
            asister[i] = description[i];
            asister[i].description = asister[i].description.Replace("-damage-", $"{damage * factionEfectsMultiplier[place].multiplier}");
            
        }
        return asister;
    }
}
