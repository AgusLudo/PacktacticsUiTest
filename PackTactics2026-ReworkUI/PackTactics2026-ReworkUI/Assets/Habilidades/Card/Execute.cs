using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
//using static Fusion.Editor.FusionHubWindow;
using System.Drawing;
using System;

public class Execute : Card
{
    public List<HexTyle> targets;
    public int cost;

    public LenguageTexts[] alternativeMesage;

    public override void PlayAction(HexTyle hex)
    {
        foreach (HexTyle i in targets)
        {
            if(i != null)i.tile.CanMove(false, 0);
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
                
                var asister = RecursosPersistentes.instancia.diccionarioEquipos[hex.objectOverMe.team].unidades.Where(ficha => ficha != null).OrderBy(ficha => ficha.myStats.HPActual).FirstOrDefault();
                asister.TakeDamage(asister.myStats.HPMaximaActual, 0);
                if (myManager == null) myManager = FindObjectOfType<CardManager>().GetComponent<CardManager>();
                if (myManager != null)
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

    public override LenguageTexts[] GetDescription()
    {
        //string message = $"Elimina a la <b>unidad</b> con menos viva del <b>jugador que elijas</b>";
        //if (cost <= 0)
        //{
        //    message = $"{message}.";
        //}else if (cost == 1){
        //    message = $"{message} a cambio de <b><color=yellow>{cost} moneda</color></b>.";
        //}
        //else
        //{
        //    message = $"{message} a cambio de <b><color=yellow>{cost} monedas</color></b>.";
        //}

        return FilterText();
    }


    public LenguageTexts[] FilterText()
    {
        LenguageTexts[] asister = new LenguageTexts[cardDesciption.Length];
        for (int i = 0; i < cardDesciption.Length; i++)
        {
            asister[i] = cardDesciption[i];
            asister[i].description = asister[i].description.Replace("-cost-", $"{cost}");
        }
        return asister;
    }

    public bool Check()
    {
        targets = new List<HexTyle>();
        FichaEnMapa[] contados = new FichaEnMapa[0];
        foreach (int i in RecursosPersistentes.instancia.diccionarioEquipos.Keys)
        {
            if (i != TileManager.instance.currentTurn) contados = contados.Concat(RecursosPersistentes.instancia.diccionarioEquipos[i].unidades).ToArray();
            if (i != TileManager.instance.currentTurn) if (RecursosPersistentes.instancia.diccionarioEquipos[i].unidades.Where(ficha => ficha != null).Any())
                {
                    var asister = RecursosPersistentes.instancia.diccionarioEquipos[i].unidades.Where(ficha => ficha != null);
                    foreach (FichaEnMapa x in asister)
                    {
                        targets.Add(x.myTile);
                    }
                }
        }
        

        return (targets.Where(ficha => ficha != null).Any()&& RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points >= cost);
    }

    public override bool CanUse()
    {
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < cost)CoinDanger();
        return Check();
    }

    public override bool Warning()
    {
        return false;
    }

    public override LenguageTexts[] CantUseMesage()
    {
        string asist = $"No quedan <b>enemigos </b> disponibles.";
        if (RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points < cost) return cantUseMesage;
        return alternativeMesage;
    }

    //public override string WarningMesage()
    //{
    //    return $"";
    //}

    public override void IAPlayAction(HexTyle[] hexallHex, int team)
    {
        myManager.isPlayingCard = true;
        while (myManager.isPlayingCard)
        {
            HexTyle hex = targets[UnityEngine.Random.Range(0, targets.Count)];
            PlayAction(hex);
        }
    }
}
