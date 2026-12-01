using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BuyLevel : Tecnica
{
    public float multiplier = 5;

    public override HexTyle[] HabilidadCheck(FichaEnMapa user)
    {
        List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei.objectOverMe != null) if (nei.objectOverMe.team == TileManager.instance.currentTurn) if (CheckPrice(nei.objectOverMe)) myTrueNeigbours.Add(nei);
        }
        HexTyle[] regreso = myTrueNeigbours.ToArray();

        user.chosenSkill = this;

        return regreso;
    }

    public override bool CanUseMe(FichaEnMapa user)
    {

        return (user.myStats.puntosDeAccionActual >= Cost && RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points >= showLowestCost(user));

    }


    public override void Habilidad(FichaEnMapa user, HexTyle objetivos)
    {
        if (user.myStats.puntosDeAccionActual >= Cost)
        {
            if(TileManager.instance.levelConfirmer != null)
            {
                TileManager.instance.levelConfirmer.Charge(objetivos.objectOverMe, multiplier);
                
            }
            foreach (HexTyle i in user.myTile.neigbours)
            {
                if (i != null) i.tile.canMove.SetActive(false);
            }
            user.destinosDisponibles = new HexTyle[0];
        }

    }

    public bool CheckPrice(FichaEnMapa user)
    {
        
        return ((user.myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * user.myStats.lvl) * multiplier) <= RecursosPersistentes.instancia.diccionarioEquipos[TileManager.instance.currentTurn].points;
    }

    public override (bool, bool, bool) ReturnDisplayers()
    {
        return (true, true, false);
    }

    public override (Sprite, string) ReturnSpecialCost(FichaEnMapa usar)
    {
        return (defaulTSprite, $"{showLowestCost(usar)}");
    }

    public int showLowestCost(FichaEnMapa usar)
    {
        //user.myStats.miOrigen.estadisticaslvl0.experienciaPorNivel* user.myStats.lvl) *multiplier
        HexTyle[] asister = CheckNeightbours(usar);
        int asisterInt = 0;
        if (asister.Length > 0) asisterInt = ReturnCost(asister[0].objectOverMe);
                
        foreach (HexTyle i in asister)
        {
            if (ReturnCost(i.objectOverMe) < asisterInt) asisterInt = ReturnCost(i.objectOverMe);
        }
        return asisterInt;
    }

    public int ReturnCost(FichaEnMapa user)
    {
        return (int)(user.myStats.miOrigen.estadisticaslvl0.experienciaPorNivel * user.myStats.lvl * multiplier);
    }

    public HexTyle[] CheckNeightbours(FichaEnMapa user)
    {
        List<HexTyle> myTrueNeigbours = new List<HexTyle>();

        foreach (HexTyle nei in user.myTile.neigbours)
        {
            if (nei.objectOverMe != null) if (nei.objectOverMe.team == TileManager.instance.currentTurn) myTrueNeigbours.Add(nei);
        }
        HexTyle[] regreso = myTrueNeigbours.ToArray();

        user.chosenSkill = this;

        return regreso;
    }

    public override int IAHabilityCheck(FichaEnMapa user)
    {
        return 0;
    }

    public override void IAHability(FichaEnMapa user)
    {
        //Habilidad(user, user.myTile);
    }

    public override float ExpCounter(HexTyle[] targetPositions, FichaEnMapa user){
        return 0;
    }
}
