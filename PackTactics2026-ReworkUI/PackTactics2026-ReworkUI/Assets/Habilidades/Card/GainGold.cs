using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GainGold : Card
{

    public int amount;

    public override void PlayAction(HexTyle hex)
    {
        if (Warning())
        {

        TileManager.instance.UpdatePoints(TileManager.instance.currentTurn, RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points + amount - RecursosPersistentes.instancia.maxPoints);
        }
        else
        {
            TileManager.instance.UpdatePoints(TileManager.instance.currentTurn, amount);
        }
        if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
        if (myManager != null)
        {
            myManager.isPlayingCard = false;
            myManager.RemoveCard(this, TileManager.instance.currentTurn);
        }

        TileManager.instance.canInteract = true;
    }

    public override LenguageTexts[] GetDescription()
    {
        //string message = $"Otorga";
        //if (amount > 1)
        //{
        //    message = $"{message} <b>{amount} monedas</b>.";
        //}
        //else
        //{
        //    message = $"{message} <b>{amount} moneda</b>.";
        //}
        return FilterText();
    }

    public virtual LenguageTexts[] FilterText()
    {
        LenguageTexts[] asister = new LenguageTexts[cardDesciption.Length];
        for (int i = 0; i < cardDesciption.Length; i++)
        {
            asister[i] = cardDesciption[i];
            asister[i].description = asister[i].description.Replace("-amount-", $"{amount}");
        }
        return asister;
    }

    public override bool CanUse()
    {
        return RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < RecursosPersistentes.instancia.maxPoints;
    }

    public override bool Warning()
    {
        return (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points + amount) > RecursosPersistentes.instancia.maxPoints;
    }

    public override void IAPlayAction(HexTyle[] hexallHex, int team)
    {
        if (Warning())
        {

            TileManager.instance.UpdatePoints(TileManager.instance.currentTurn, RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points + amount - RecursosPersistentes.instancia.maxPoints);
        }
        else
        {
            TileManager.instance.UpdatePoints(TileManager.instance.currentTurn, amount);
        }
        if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
        if (myManager != null)
        {
            myManager.isPlayingCard = false;
            myManager.RemoveCard(this, TileManager.instance.currentTurn);
        }
    }

    //public override string CantUseMesage()
    //{
    //    return $"Posees el máximo de monedas.";
    //}

    //public override string WarningMesage()
    //{
    //    return $"Excederás el límite de monedas, las sobrantes se descartaran.";
    //}
}
