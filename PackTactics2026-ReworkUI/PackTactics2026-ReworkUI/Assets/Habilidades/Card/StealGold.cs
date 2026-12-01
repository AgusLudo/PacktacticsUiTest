using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class StealGold : GainGold
{
    public int cost;

    public List<HexTyle> targets;

    public override void PlayAction(HexTyle hex)
    {
        foreach (HexTyle i in targets)
        {
            if (i != null) i.tile.CanMove(false, 0);
        }
        Check();
        float cont = 0;
        foreach (HexTyle i in targets)
        {
            if (i != null) i.tile.CanMove(true, cont * .03f);
            cont += 1;
        }
        if (System.Array.IndexOf(targets.ToArray(), hex) != -1)
        {
            if (hex.objectOverMe != null)
            {
                TileManager.instance.UpdatePoints(TileManager.instance.currentTurn, -cost);
                int asister = amount;
                if (RecursosPersistentes.instancia.diccionarioEquipos[hex.objectOverMe.team].points < asister)
                {
                    asister = RecursosPersistentes.instancia.diccionarioEquipos[hex.objectOverMe.team].points;
                }
                TileManager.instance.UpdatePoints(hex.objectOverMe.team, -asister);
                if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points + asister > RecursosPersistentes.instancia.maxPoints)
                {
                    asister = RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points + amount - RecursosPersistentes.instancia.maxPoints;
                }
                TileManager.instance.UpdatePoints(TileManager.instance.currentTurn, asister);
                
                if (!myManager) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
                if (myManager)
                {
                    myManager.isPlayingCard = false;
                    myManager.RemoveCard(this, TileManager.instance.currentTurn);
                }
                foreach (HexTyle i in targets)
                {
                    if (i != null) i.tile.CanMove(false, 0);
                }

                TileManager.instance.canInteract = true;
            }
        }

    }


    public override bool Warning()
    {
        
        
        return ((RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points + amount - cost) > RecursosPersistentes.instancia.maxPoints);
    }

    //public override string CantUseMesage()
    //{

    //    foreach (int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
    //    {
    //        if (TileManager.instance.currentTurn != i) if (RecursosPersistentes.instancia.diccionarioEquipos[i].points > 0) return $"Posees el m�ximo de monedas.";
    //    }
        
    //    return $"Los enemigos no poseen monedas.";
    //}

    //public override string WarningMesage()
    //{
    //    return $"Exceder�s el l�mite de monedas, las sobrantes se descartaran.";
    //}

    public override bool CanUse()
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < cost)CoinDanger();
        if (!Check()) return false;
        foreach (int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
        {
            if (TileManager.instance.currentTurn != i) if (RecursosPersistentes.instancia.diccionarioEquipos[i].points > 0) return true;
        }
        return false;
    }

    //public override string GetDescription()
    //{
    //    string message = $"Roba";
    //    if (amount > 1)
    //    {
    //        message = $"{message} <b>{amount} monedas</b>";
    //    }
    //    else
    //    {
    //        message = $"{message} <b>{amount} moneda</b>";
    //    }
    //    return $"{message} a un jugador.";
    //}

    public override LenguageTexts[] GetDescription()
    {
        return FilterText();
    }

    //"Consume <b><color=yellow>-cost- moneda</color></b> para <b>robar -amount- monedas a otro jugador</b>."

    //"Spend <b><color=yellow>-cost- coin</color></b> to steal <b><color=yellow> -amount- coins</color> from another player</b>."


    public override LenguageTexts[] FilterText()
    {
        LenguageTexts[] asister = new LenguageTexts[cardDesciption.Length];
        for (int i = 0; i < cardDesciption.Length; i++)
        {
            asister[i] = cardDesciption[i];
            asister[i].description = asister[i].description.Replace("-cost-", $"{cost}");
            asister[i].description = asister[i].description.Replace("-amount-", $"{amount}");
        }
        return asister;
    }

    public bool Check()
    {
        targets = new List<HexTyle>();
        FichaEnMapa[] contados = new FichaEnMapa[0];
        foreach (int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
        {
            if (i != TileManager.instance.currentTurn && RecursosPersistentes.instancia.diccionarioEquipos[i].points >0) contados = contados.Concat(RecursosPersistentes.instancia.diccionarioEquipos[i].unidades).ToArray();
            if (i != TileManager.instance.currentTurn) if (RecursosPersistentes.instancia.diccionarioEquipos[i].unidades.Where(ficha => ficha).Any())
                {
                    var asister = RecursosPersistentes.instancia.diccionarioEquipos[i].unidades.Where(ficha => ficha);
                    foreach (FichaEnMapa x in asister)
                    {
                        targets.Add(x.myTile);
                    }
                }
        }


        return (targets.Where(ficha => ficha != null).Any() && RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points >= cost);
    }

    public override void IAPlayAction(HexTyle[] hexallHex, int team)
    {
        myManager.isPlayingCard = true;
        while (myManager.isPlayingCard)
        {
            HexTyle hex = targets[Random.Range(0, targets.Count)];
            PlayAction(hex);
        }
    }
}
