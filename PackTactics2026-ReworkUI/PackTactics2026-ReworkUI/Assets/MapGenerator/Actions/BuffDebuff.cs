using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;



public class BuffDebuff : EndTurnActionTile
{
    public Vector2Int streight;
    public Vector2Int dextery;
    public Vector2Int magic;
    public Vector2Int actionPoints;

    public Faction[] Inverter;
    public Faction[] inmuneFactions;
    public Faction[] vulnerableFactions;


    override public int Ejecutar(Tile my)
    {
        //Debug.Log("executing");
        Buffer(my);
        return 0;
    }

    virtual public void Buffer(Tile my)
    {
        if (my.myHex.objectOverMe)
        {

            foreach (ChoseFactionEfect fact in factionEfectsMultiplier)
            {
                if (CheckArrayInArray(my.myHex.objectOverMe.myStats.miOrigen.estadisticaslvl0.myFactions, fact.factions))
                {
                    my.myHex.objectOverMe.GetUnlimitedBuff(new Vector2Int((int)(streight.x * fact.multiplier), streight.y), new Vector2Int((int)(dextery.x * fact.multiplier), dextery.y), new Vector2Int((int)(magic.x * fact.multiplier), magic.y), new Vector2Int((int)(actionPoints.x * fact.multiplier), actionPoints.y));
                    return;
                }
            }
            my.myHex.objectOverMe.GetUnlimitedBuff(streight, dextery, magic, actionPoints);
        }
    }

    override public Efects DevolverTexto(Tile my)
    {
        CreateDescription();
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
    }

    public LenguageTexts[] FillDefault()
    {
        LenguageTexts[] asister = new LenguageTexts[description.Length];
        for (int i = 0; i < description.Length; i++)
        {
            asister[i] = description[i];
            asister[i].description = asister[i].description.Replace("-steightX-", $"{streight.x}");
            asister[i].description = asister[i].description.Replace("-dexteryX-", $"{dextery.x}");
            asister[i].description = asister[i].description.Replace("-magicX-", $"{magic.x}");
            asister[i].description = asister[i].description.Replace("-ACX-", $"{actionPoints.x}");
            asister[i].description = asister[i].description.Replace("-steightY-", $"{streight.y}");
            asister[i].description = asister[i].description.Replace("-dexteryY-", $"{dextery.y}");
            asister[i].description = asister[i].description.Replace("-magicY-", $"{magic.y}");
            asister[i].description = asister[i].description.Replace("-ACY-", $"{actionPoints.y}");
        }
        return asister;
    }

    public override LenguageTexts[] FilterText(int place)
    {
        LenguageTexts[] asister = new LenguageTexts[description.Length];
        for (int i = 0; i < description.Length; i++)
        {
            asister[i] = description[i];
            asister[i].description = asister[i].description.Replace("-steightX-", $"{streight.x * factionEfectsMultiplier[place].multiplier}");
            asister[i].description = asister[i].description.Replace("-dexteryX-", $"{dextery.x * factionEfectsMultiplier[place].multiplier}");
            asister[i].description = asister[i].description.Replace("-magicX-", $"{magic.x * factionEfectsMultiplier[place].multiplier}");
            asister[i].description = asister[i].description.Replace("-ACX-", $"{actionPoints.x * factionEfectsMultiplier[place].multiplier}");
            asister[i].description = asister[i].description.Replace("-steightY-", $"{streight.y}");
            asister[i].description = asister[i].description.Replace("-dexteryY-", $"{dextery.y}");
            asister[i].description = asister[i].description.Replace("-magicY-", $"{magic.y}");
            asister[i].description = asister[i].description.Replace("-ACY-", $"{actionPoints.y}");
        }
        return asister;
    }

    public LenguageTexts[] CreateDescription()
    {
        LenguageTexts[] asisterForm = new LenguageTexts[2];
        string asist = "";
        asist = $"Otorga";
        if (streight.x != 0)
        {
            asist = $"{asist} (<b>Fuerza en -steightX-</b>, por <b>-steightY- turnos<b>)";
        }
        if (dextery.x != 0)
        {
            asist = $"{asist} (<b>Destreza en -dexteryX-</b>, por <b>-dexteryY- turnos<b>)";
        }
        if (magic.x != 0)
        {
            asist = $"{asist} (<b>Curaci�n en -magicX-</b>, por <b>-magicY- turnos<b>)";
        }
        if (actionPoints.x != 0)
        {
            asist = $"{asist} (<b>Puntos de acci�n m�ximos en -ACX-</b>, por <b>-ACY- turnos<b>)";
        }

        asist = $"{asist} al inicio del turno";
        asisterForm[0].lenguage = Lenguage.Espaniol;
        asisterForm[0].description = asist;

        asist = $"Give";
        if (streight.x != 0)
        {
            asist = $"{asist} (<b>streigh in -steightX-</b> for <b>-steightY- turns<b>)";
        }
        if (dextery.x != 0)
        {
            asist = $"{asist} (<b>dextery en -dexteryX-</b>, for <b>-dexteryY- turns<b>)";
        }
        if (magic.x != 0)
        {
            asist = $"{asist} (<b>MaxHP in -magicX-</b>, for <b>-magicY- turns<b>)";
        }
        if (actionPoints.x != 0)
        {
            asist = $"{asist} (<b>Max Action Points in -ACX-</b>, for <b>-ACY- turns<b>)";
        }

        asist = $"{asist} at turn begine.";

        asisterForm[1].lenguage = Lenguage.inglish;
        asisterForm[1].description = asist;

        description = asisterForm;

        return asisterForm;
    }
}
